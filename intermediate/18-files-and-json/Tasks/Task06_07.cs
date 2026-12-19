namespace Files.Tasks;
using System.Text.Json;

static class Task06_07
{
    public static void Task06()
    {
        // data/students.json faylini o‘qishni alohida sinab ko‘ring:
        // Fayl mavjud bo‘lmagan holatda foydalanuvchiga aniq xabar chiqaring.
        // 2 Sinov fayliga noto‘g‘ri JSON yozib, uni deserialization qilishga urining. JsonExceptionni ushlab, format buzilgani haqida xabar bering.
        string absolutePath = @"E:\DotNet\dotnet-course\intermediate\18-files-and-json\Test";
        string filePath = "student.json";
        string targetPath = Path.Combine(absolutePath, filePath);

        if (File.Exists(targetPath))
        {
            Console.WriteLine("Fayl mavjud");
            try
            {
                string json = File.ReadAllText(targetPath);

                Student? student = JsonSerializer.Deserialize<Student>(json);

                if (student != null)
                {
                    Console.WriteLine($"ID: {student.Id}");
                    Console.WriteLine($"Ism: {student.Name}");
                    Console.WriteLine($"Yosh: {student.Age}");
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("JSON formati noto'g'ri!");
            }
            catch (IOException)
            {
                Console.WriteLine("Faylni o'qishda xatolik!");
            }
        }
        else
        {
            Console.WriteLine("Fayl topilmadi");
        }
    }
}
