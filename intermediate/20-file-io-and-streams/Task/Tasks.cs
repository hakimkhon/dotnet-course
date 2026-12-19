using System.IO;
using System.Text;

namespace Streams.Tasks;

public static class Tasks
{
    static string absolutePath = @"E:\DotNet\dotnet-course\intermediate\20-file-io-and-streams";
    static string folderPath = "data";
    static string relativePath = "notes.txt";
    static string sourcePath = "source.bin";
    static string dataFolder = Path.Combine(absolutePath, folderPath);

    public static void Task01()
    {
        // 1. "data" papkasini yaratish

        Directory.CreateDirectory(dataFolder);

        string filePath = Path.Combine(dataFolder, relativePath);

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

    public static void Task02()
    {
        string sampleText = "Salom, Dunyo";
        string filePath = Path.Combine(dataFolder, sourcePath);

        // 1. Matnni UTF-8 baytlar massiviga (byte[]) aylantirish
        byte[] dataBytes = Encoding.UTF8.GetBytes(sampleText);

        // 2. FileStream orqali faylni yaratish va baytlarni yozish
        using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        {
            fs.Write(dataBytes, 0, dataBytes.Length);
        }

        Console.WriteLine("source.bin fayli muvaffaqiyatli yaratildi.");

        // 3 nusha olish
        string copyPath = Path.Combine(dataFolder, "copy.bin");

        using (FileStream source = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        using (FileStream copy = new FileStream(copyPath, FileMode.Create, FileAccess.Write))
        {
            source.CopyTo(copy);
        }
        using (FileStream fs = new FileStream(copyPath, FileMode.Open, FileAccess.Read))
        {
            byte[] buffer = new byte[1024];

            int bytesRead = fs.Read(buffer, 0, buffer.Length);

            string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine("copy.bin mazmuni:");
            Console.WriteLine(text);
        }
    }
}
