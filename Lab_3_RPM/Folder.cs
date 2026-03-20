namespace FileManagerLab;

public class Folder : FileSystemItem
{
    public List<FileSystemItem> Children { get; } = new();

    public Folder(string name) : base(name)
    {
    }

    public override void Add(FileSystemItem item)
    {
        Children.Add(item);
    }

    public override void Remove(FileSystemItem item)
    {
        Children.Remove(item);
    }

    public override FileSystemItem? GetChild(int index)
    {
        if (index < 0 || index >= Children.Count)
            return null;

        return Children[index];
    }

    public override long GetSize()
    {
        long sum = 0;
        foreach (var child in Children)
            sum += child.GetSize();

        return sum;
    }
}
