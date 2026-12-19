using System.IO;
using System.Text;

namespace Streams.Tasks;

static class Medium
{
    static string absolutePath =
        @"E:\DotNet\dotnet-course\intermediate\20-file-io-and-streams\data";
    static string fileName = "app.log";
    static string errorTxt = "errors.txt";

    public static void Task03()
    {
        string filePath = Path.Combine(absolutePath, fileName);
        string errorPath = Path.Combine(absolutePath, errorTxt);
        string app = """
            INFO | Dastur ishga tushdi
            ERROR | Fayl topilmadi
            INFO | Foydalanuvchi qayta urinmoqda
            WARNING | Ikkinchi urinish
            ERROR | Faylni o‘qib bo‘lmadi
            """;

        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.Write(app);
        }

        // 3. StreamReader va ReadLine() yordamida faylni qatorlab o'qish
        // Console.WriteLine("Fayl mazmuni:");
        //error.txt uchun
        using (StreamReader reader = new StreamReader(filePath))
        using (StreamWriter writerError = new StreamWriter(errorPath))
        {
            int errorCount = 0;
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("ERROR"))
                {
                    writerError.WriteLine(line);
                    errorCount++;
                }
            }

            Console.WriteLine($"Xato qatorlari soni: {errorCount}");
        }
    }
}
