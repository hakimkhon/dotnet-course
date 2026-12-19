namespace Asyncs.HomeWorks;

using System;
using System.IO;
using System.Threading.Tasks;

public static class Medium
{
    static string absolutePath = @"E:\DotNet\dotnet-course\intermediate\21-async-fundamentals";

    static string folderPath = "data";
    static string relativePath = "message.txt";

    public static async Task Task04()
    {
        // 1. Papka va fayl manzilini tayyorlash
        string dataFolder = Path.Combine(absolutePath, folderPath);

        Directory.CreateDirectory(dataFolder);

        string filePath = Path.Combine(dataFolder, relativePath);

        Console.Write("Matn kiriting: ");
        string? text = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("Matn kiritilmadi.");
            return;
        }

        // 2. Sinxron yozish
        WriteText(filePath, text);

        // 3. Sinxron o'qish
        string syncResult = ReadText(filePath);

        Console.WriteLine("\nSinxron natija:");
        Console.WriteLine(syncResult);
        Console.WriteLine($"Matnlar bir xil: {text == syncResult}");

        // 4. Asinxron yozish
        await WriteTextAsync(filePath, text);

        // 5. Asinxron o'qish
        string asyncResult = await ReadTextAsync(filePath);

        Console.WriteLine("\nAsinxron natija:");
        Console.WriteLine(asyncResult);
        Console.WriteLine($"Matnlar bir xil: {text == asyncResult}");
    }

    // Sinxron yozish
    public static void WriteText(string filePath, string text)
    {
        File.WriteAllText(filePath, text);
    }

    // Sinxron o'qish
    public static string ReadText(string filePath)
    {
        return File.ReadAllText(filePath);
    }

    // Asinxron yozish
    public static async Task WriteTextAsync(string filePath, string text)
    {
        await File.WriteAllTextAsync(filePath, text);
    }

    // Asinxron o'qish
    public static async Task<string> ReadTextAsync(string filePath)
    {
        return await File.ReadAllTextAsync(filePath);
    }
}
