namespace FileManagerLab;

public abstract class FileSystemItem
{
    public string Name { get; set; }

    protected FileSystemItem(string name)
    {
        Name = name;
    }

    public abstract long GetSize();

    public virtual void Add(FileSystemItem item)
    {
        throw new NotSupportedException("Cannot add items to this type");
    }

    public virtual void Remove(FileSystemItem item)
    {
        throw new NotSupportedException("Cannot remove items from this type");
    }

    public virtual FileSystemItem? GetChild(int index)
    {
        throw new NotSupportedException("This item has no children");
    }
}
