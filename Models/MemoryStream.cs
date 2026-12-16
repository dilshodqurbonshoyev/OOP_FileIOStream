using System;
using System.IO;

public class MemoryStream
{
    public void Run()
    {
        using System.IO.MemoryStream memory = new System.IO.MemoryStream();

        using (StreamWriter writer = new StreamWriter(memory, leaveOpen: true))
        {
            writer.WriteLine("Birinchi qator");
            writer.WriteLine("Ikkinchi qator");
            writer.WriteLine("Uchinchi qator: o‘zbekcha matn");
        } 

        Console.WriteLine($"Baytlar soni: {memory.Length}");

        memory.Position = 0;

        using StreamReader reader = new StreamReader(memory);
        Console.Write(reader.ReadToEnd());
    }
}