namespace FileManagerLab;

public class SyncFacade
{
    private readonly IFileSystem _sourceFS;
    private readonly IFileSystem _targetFS;

    public SyncFacade(IFileSystem sourceFS, IFileSystem targetFS)
    {
        _sourceFS = sourceFS;
        _targetFS = targetFS;
    }

    public void SyncFolder(string sourcePath, string targetPath)
    {
        var items = _sourceFS.ListItems(sourcePath);

        foreach (var itemName in items)
        {
            var sourceChild = Combine(sourcePath, itemName);
            var targetChild = Combine(targetPath, itemName);

            try
            {
                var data = _sourceFS.ReadFile(sourceChild);
                _targetFS.WriteFile(targetChild, data);
            }
            catch (InvalidOperationException)
            {
                EnsureFolderExists(targetChild);
                SyncFolder(sourceChild, targetChild);
            }
        }
    }

    public void Backup(string sourcePath, string backupPath)
    {
        SyncFolder(sourcePath, backupPath);
    }

    private void EnsureFolderExists(string path)
    {
        if (_targetFS is FileSystemAdapter adapter)
        {
            adapter.CreateFolder(path);
            return;
        }

        throw new InvalidOperationException("Target filesystem does not support folder creation");
    }

    private static string Combine(string basePath, string name)
    {
        if (string.IsNullOrEmpty(basePath) || basePath == "/")
            return "/" + name;

        return basePath.TrimEnd('/') + "/" + name;
    }
}
