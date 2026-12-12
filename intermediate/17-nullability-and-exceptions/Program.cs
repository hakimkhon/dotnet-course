using Nullability.Tasks;

internal class Program
{
    private static void Main(string[] args)
    {
        // Task 01
        string? nickname = null;
        Console.WriteLine(nickname == null ? "Mehmon" : nickname);

        //  Task 02
        Student? student = null;
        Student student = new Student();
        student.Name = "Alisher";
        Console.WriteLine(student?.Name ?? "Talaba topilmadi");

        // Task 03
        Console.Write("Matn kiriting: ");
        string input = Console.ReadLine();
        Console.WriteLine(int.TryParse(input, out int number) ? $"Son: {input}" : "Son emas");

        // Task 04
        int? age = 45;
        Console.WriteLine(age.HasValue ? age : "18");

        // Task 05
        try
        {
            int number = int.Parse("sds");
            Console.WriteLine(number);
        }
        catch (System.FormatException)
        {
            Console.WriteLine("Noto‘g‘ri son formati");
        }

        // Task 06
        int Divide(int a, int b) => a / b;
        try
        {
            Console.WriteLine(Divide(10, 0));
        }
        catch (System.DivideByZeroException)
        {
            Console.WriteLine("Nolga bo‘lib bo‘lmaydi");
        }

        // Task 07
        Console.Write("Ikkita son kiriting: son1/son2 hisoblash ucun \nson1: ");

        try
        {
            int son1 = int.Parse(Console.ReadLine());
            Console.Write("son2: ");
            int son2 = int.Parse(Console.ReadLine());
            Console.WriteLine($"son1/son2 = {Divide(son1, son2)}");
        }
        catch (System.DivideByZeroException)
        {
            Console.WriteLine("Nolga bo‘lib bo‘lmaydi");
        }
        catch (System.FormatException)
        {
            Console.WriteLine("Noto‘g‘ri son formati");
        }
        catch (System.Exception)
        {
            Console.WriteLine("Kutilmagan xatolik");
        }
    }
}
