namespace Files.Tasks;

using System.Text.Json;

static class HomeWorks
{
    static string absolutePath = @"D:\DotNet\dotnet-course\intermediate\18-files-and-json\Data";
    static string filePath = "student.json";
    static string targetPath = Path.Combine(absolutePath, filePath);
    public static void Task04()
    {
        // 1 Id = 1, Name = "Ali" va Age = 20 bo‘lgan object yarating.
        var student = new Student
        {
            Id = 1,
            Name = "Ali",
            Age = 20,
        };
        // 2 JsonSerializer.Serialize va WriteIndented yordamida objectni formatlangan JSONga serialization qiling.
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(student, options);

        // 3 JSONni data/student.json fayliga saqlang.
        File.WriteAllText(targetPath, jsonString);

        // 4 JsonSerializer.Deserialize<Student> bilan objectga deserialization qiling.

        // // NewTonSoftLson newTonSoftLson;

        string content = File.ReadAllText(targetPath);
        Student studentJson = JsonSerializer.Deserialize<Student>(content);

        Console.WriteLine($"{studentJson.Id}. {studentJson.Name} {studentJson.Age} yosh");

    }

    public static void Task05()
    {
        // 1 kamida uchta talaba objectidan iborat List<Student> yarating
        List<Student> listStudents = new List<Student>
        {
            new Student { Id = 2, Name = "Vali", Age = 22 },
            new Student { Id = 3, Name = "Jon", Age = 29 },
            new Student { Id = 4, Name = "Umida", Age = 18 }
        };

        // 2 Ro‘yxatni formatlangan JSON ko‘rinishida data/students.json fayliga yozing.
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(listStudents, options);
        File.WriteAllText(targetPath, jsonString);

        // 3 Faylni qayta o‘qib, List<Student> sifatida deserialization qiling.

        List<Student> students = JsonSerializer.Deserialize<List<Student>>(jsonString);
        if (students.Count != 0)
        {
            foreach (var student in students)
                Console.WriteLine($"{student.Id}. {student.Name} {student.Age} yosh");
        }
        else
        {
            Console.WriteLine("Studentlar to'plami bo'sh");
        }
    }

    public static void Task005()
    {
        List<Student> listStudents = new List<Student>();

        // 1. Task04 da saqlangan eski bitta talabani (Ali) fayldan o'qib olamiz
        if (File.Exists(targetPath))
        {
            string oldContent = File.ReadAllText(targetPath);
            if (!string.IsNullOrWhiteSpace(oldContent))
            {
                // Task04 da bitta obyekt saqlangani uchun Student sifatida o'qiymiz
                Student? oldStudent = JsonSerializer.Deserialize<Student>(oldContent);
                if (oldStudent != null)
                {
                    listStudents.Add(oldStudent);
                }
            }
        }

        // 2. Davomidan yangi uchta talaba qo'shamiz
        listStudents.AddRange(new List<Student>
        {
            new Student { Id = 2, Name = "Vali", Age = 22 },
            new Student { Id = 3, Name = "Jon", Age = 29 },
            new Student { Id = 4, Name = "Umida", Age = 18 }
        });

        // 3. Jami 4 ta talabani formatlangan JSON ko'rinishida faylga yozamiz
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(listStudents, options);
        File.WriteAllText(targetPath, jsonString);

        // 4. Faylni qayta o'qib, List<Student> sifatida deserialization qilamiz
        string newContent = File.ReadAllText(targetPath);
        List<Student>? students = JsonSerializer.Deserialize<List<Student>>(newContent);

        if (students != null && students.Count != 0)
        {
            foreach (var student in students)
                Console.WriteLine($"{student.Id}. {student.Name} {student.Age} yosh");
        }
        else
        {
            Console.WriteLine("Studentlar to'plami bo'sh");
        }
    }

    public static void Task06() {  }

}

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
}







