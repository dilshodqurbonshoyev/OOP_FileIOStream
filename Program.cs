using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== 1-mashq ===");
        new FileText().Run();

        Console.WriteLine("\n=== 2-mashq ===");
        new FileCopy().Run();

        Console.WriteLine("\n=== 3-mashq ===");
        new LogFiles().Run();

        Console.WriteLine("\n=== 4-mashq ===");
        new MemoryStream().Run();
    }
}

