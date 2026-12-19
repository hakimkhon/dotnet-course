namespace Files.Tasks;

using System.Text.Json;

static class HomeWorks
{
    static string absolutePath = @"E:\DotNet\dotnet-course\intermediate\18-files-and-json\Data";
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
        var options = new JsonSerializerOptions { WriteIndented = true };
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
            new Student
            {
                Id = 2,
                Name = "Vali",
                Age = 22,
            },
            new Student
            {
                Id = 3,
                Name = "Jon",
                Age = 29,
            },
            new Student
            {
                Id = 4,
                Name = "Umida",
                Age = 18,
            },
        };

        // 2 Ro‘yxatni formatlangan JSON ko‘rinishida data/students.json fayliga yozing.
        var options = new JsonSerializerOptions { WriteIndented = true };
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

    
}

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
