namespace FileManagerLab;

public static class Program
{
    public static void Main()
    {
        var root = new Folder("root");
        var documents = new Folder("Documents");
        var pictures = new Folder("Pictures");

        var resume = new FileItem("resume.docx", 1024);
        var photo = new FileItem("photo.jpg", 2048);
        var work = new Folder("Work");
        var report = new FileItem("report.pdf", 4096);

        work.Add(report);
        documents.Add(resume);
        documents.Add(work);
        pictures.Add(photo);

        root.Add(documents);
        root.Add(pictures);

        Console.WriteLine($"Total size: {root.GetSize()} bytes");

        var sourceFs = new FileSystemAdapter(root);
        var data = sourceFs.ReadFile("/Documents/resume.docx");
        Console.WriteLine($"Initial resume size: {data.Length} bytes");

        sourceFs.WriteFile("/Documents/resume.docx", new byte[3000]);
        Console.WriteLine($"Updated resume size: {sourceFs.ReadFile("/Documents/resume.docx").Length} bytes");

        var backupRoot = new Folder("backup_root");
        var targetFs = new FileSystemAdapter(backupRoot);

        var facade = new SyncFacade(sourceFs, targetFs);
        facade.SyncFolder("/", "/");

        Console.WriteLine("Backup root:");
        foreach (var name in targetFs.ListItems("/"))
            Console.WriteLine($"- {name}");

        facade.Backup("/Documents", "/DocsBackup");
        Console.WriteLine("Backup completed.");
    }
}
