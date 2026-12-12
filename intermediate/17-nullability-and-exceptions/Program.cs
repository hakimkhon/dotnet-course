using Nullability.Tasks;

internal class Program
{
    private static void Main(string[] args)
    {
        // Task 01
        string? nickname = null;
        // Console.WriteLine(nickname == null ? "Mehmon" : nickname);

        //  Task 02
        // Student? student = null;
        Student student = new Student();
        student.Name = "Alisher";
        // Console.WriteLine(student?.Name ?? "Talaba topilmadi");

        // Task 03
        // Console.Write("Matn kiriting: ");
        // string input = Console.ReadLine();
        // Console.WriteLine(int.TryParse(input, out int number) ? $"Son: {input}" : "Son emas");

        // Task 04
        int? age = 45;
        Console.WriteLine(age.HasValue ? age : "18");

        
    }
}