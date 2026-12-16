using System;
using System.IO;

public class LogFiles
{
    private readonly string _logPath = Path.Combine("data", "log.txt");
    private readonly string _errorPath = Path.Combine("data", "errors.txt");

    public void Run()
    {
        Directory.CreateDirectory("data");
        CreateLog();
        int count = ExtractErrors();
        Console.WriteLine($"Xatolar soni: {count}");
    }

    private void CreateLog()
    {
        using StreamWriter writer = new StreamWriter(_logPath);
        writer.WriteLine("INFO | Dastur ishga tushdi");
        writer.WriteLine("ERROR | Fayl topilmadi");
        writer.WriteLine("INFO | Foydalanuvchi qayta urinmoqda");
        writer.WriteLine("WARNING | Ikkinchi urinish");
        writer.WriteLine("ERROR | Faylni o‘qib bo‘lmadi");
    }

    private int ExtractErrors()
    {
        using StreamReader reader = new StreamReader(_logPath);
        using StreamWriter writer = new StreamWriter(_errorPath);

        int count = 0;
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (line.Contains("ERROR"))
            {
                writer.WriteLine(line);
                count++;
            }
        }

        return count;
    }
}