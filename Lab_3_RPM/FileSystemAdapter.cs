namespace FileManagerLab;

public class FileSystemAdapter : IFileSystem
{
    private readonly Folder _root;

    public FileSystemAdapter(Folder root)
    {
        _root = root;
    }

    public List<string> ListItems(string path)
    {
        var item = ResolvePath(path);

        if (item is Folder folder)
            return folder.Children.Select(x => x.Name).ToList();

        if (item is FileItem file)
            return new List<string> { file.Name };

        throw new ArgumentException("Path not found");
    }

    public byte[] ReadFile(string path)
    {
        var item = ResolvePath(path);
        if (item is FileItem file)
            return file.Read();

        throw new InvalidOperationException("Cannot read folder");
    }

    public void WriteFile(string path, byte[] data)
    {
        var item = ResolvePath(path);

        if (item is FileItem file)
        {
            file.Write(data);
            return;
        }

        var clean = path.Trim('/');
        var parts = clean.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            throw new InvalidOperationException("Cannot write to root");

        var fileName = parts.Last();
        var parentPath = string.Join('/', parts.Take(parts.Length - 1));
        var parentItem = string.IsNullOrEmpty(parentPath) ? _root : ResolvePath('/' + parentPath);

        if (parentItem is Folder parentFolder)
        {
            var created = new FileItem(fileName);
            created.Write(data);
            parentFolder.Add(created);
            return;
        }

        throw new InvalidOperationException("Cannot write to folder or missing file");
    }

    public void DeleteItem(string path)
    {
        var clean = path.Trim('/');
        var parts = clean.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            throw new ArgumentException("Cannot delete root");

        var itemName = parts.Last();
        var parentPath = string.Join('/', parts.Take(parts.Length - 1));

        var parentItem = string.IsNullOrEmpty(parentPath)
            ? _root
            : ResolvePath('/' + parentPath);

        if (parentItem is not Folder folder)
            throw new InvalidOperationException("Parent is not folder");

        var toRemove = folder.Children.FirstOrDefault(x => x.Name == itemName);
        if (toRemove == null)
            throw new ArgumentException("Item not found");

        folder.Remove(toRemove);
    }

    public void CreateFolder(string path)
    {
        var clean = path.Trim('/');
        if (string.IsNullOrEmpty(clean))
            return;

        var parts = clean.Split('/', StringSplitOptions.RemoveEmptyEntries);
        Folder current = _root;

        foreach (var part in parts)
        {
            var next = current.Children.FirstOrDefault(x => x.Name == part);
            if (next == null)
            {
                var created = new Folder(part);
                current.Add(created);
                current = created;
            }
            else if (next is Folder folder)
            {
                current = folder;
            }
            else
            {
                throw new InvalidOperationException("File exists where folder expected");
            }
        }
    }

    private FileSystemItem? ResolvePath(string path)
    {
        if (string.IsNullOrEmpty(path) || path == "/")
            return _root;

        var clean = path.Trim('/');
        var parts = clean.Split('/', StringSplitOptions.RemoveEmptyEntries);

        FileSystemItem current = _root;
        foreach (var part in parts)
        {
            if (current is not Folder folder)
                return null;

            var next = folder.Children.FirstOrDefault(x => x.Name == part);
            if (next == null)
                return null;

            current = next;
        }

        return current;
    }
}
