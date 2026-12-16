using System;
using System.IO;
using System.Text;
public class FileCopy
{
    private readonly string _sourcePath = Path.Combine("data", "notes.txt");
    private readonly string _copyPath = Path.Combine("data", "copy.txt");

    public void Run()
    {
        Directory.CreateDirectory("data");
        CreateSource();
        Copy();
        Verify();
    }
    public void CreateSource()
    {
        byte[] bytes = Encoding.UTF8.GetBytes("Birinchi fayl. Nusxalashni sinayman.");

        using FileStream fs = new FileStream(_sourcePath, FileMode.Create, FileAccess.Write);
        fs.Write(bytes, 0, bytes.Length);
    }
    private void Copy()
    {
        using FileStream source = new FileStream(_sourcePath, FileMode.Open, FileAccess.Read);
        using FileStream copy = new FileStream(_copyPath, FileMode.Create, FileAccess.Write);

        byte[] buffer = new byte[4];
        int bytesRead;

         while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
        {
            copy.Write(buffer, 0, bytesRead);
        }

    }
     private void Verify()
    {
        Console.WriteLine(File.ReadAllText(_copyPath));
        Console.WriteLine($"source: {new FileInfo(_sourcePath).Length} bayt");
        Console.WriteLine($"copy:   {new FileInfo(_copyPath).Length} bayt");
    }
}