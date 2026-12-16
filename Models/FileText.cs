using System;
using System.IO;


public class FileText
{
    private readonly string _path = Path.Combine("data", "notes.txt");

    public void Run()
    {
        Directory.CreateDirectory("data");
        Write();
        Read();
    }

    private void Write()
    {
        using StreamWriter writer = new StreamWriter(_path);
        writer.WriteLine("Ismim: Lazydeveloper");
        writer.WriteLine("Bugungi mavzu: fayllar bilan ishlash");
        writer.WriteLine("Savolim: StreamWriter va FileStream farqi nimada?");
    }

    private void Read()
    {
        using StreamReader reader = new StreamReader(_path);
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            Console.WriteLine(line);
        }
    }
}