namespace FileManagerLab;

public class FileItem : FileSystemItem
{
    private byte[] _data;

    public FileItem(string name, long size = 0) : base(name)
    {
        _data = new byte[(int)size];
    }

    public byte[] Read() => _data;

    public void Write(byte[] data)
    {
        _data = data;
    }

    public override long GetSize() => _data.Length;
}
