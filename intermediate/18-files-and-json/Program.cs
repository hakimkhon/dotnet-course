using System.IO;
using Files.Tasks;

internal class Program
{
    private static void Main(string[] args)
    {
        // Tasks.Task01();
        // Tasks.Task02();
        // Tasks.Task03();

        Student student = new Student
        {
            Id = 1,
            Name = "Ali",
            Age = 20,
        };
        Console.WriteLine(student.Name);
    }
}
