namespace Streams.Tasks;

public static class Tasks
{
    static string absolutePath = @"D:\DotNet\dotnet-course\20-file-io-and-streams";
    static string folderPath = "data";
    static string relativePath = "notes.txt";
    static string sourcePath = "source.bin";

    public static void Task01()
    {
        // 1. "data" papkasini yaratish

        Directory.CreateDirectory(folderPath);

        string filePath = Path.Combine(folderPath, relativePath);

        // 2. StreamWriter yordamida faylga uchta qator yozish
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.WriteLine("Ism: Hakimxon");
            writer.WriteLine("Bugun o'rgangan mavzu: C# da Streamlar");
            writer.WriteLine("File va FileInfoni qaysi vaziyatda tanlaysiz?");
        }

        // 3. StreamReader va ReadLine() yordamida faylni qatorlab o'qish
        Console.WriteLine("Fayl mazmuni:");
        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }
    }

    // public static void Task02()
    // {
    //     string sampleText = "Salom, Dunyo";
    //     // 1. Matnni UTF-8 baytlar massiviga (byte[]) aylantirish
    //     byte[] dataBytes = Encoding.UTF8.GetBytes(sampleText);

    //     // 2. FileStream orqali faylni yaratish va baytlarni yozish
    //     using (FileStream fs = new FileStream(sourcePath, FileMode.Create, FileAccess.Write))
    //     {
    //         fs.Write(dataBytes, 0, dataBytes.Length);
    //     }

    //     Console.WriteLine("source.bin fayli muvaffaqiyatli yaratildi.");
    // }
}
