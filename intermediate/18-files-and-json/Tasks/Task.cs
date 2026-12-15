namespace Files.Tasks;

static class Tasks
{
    public static void Task01()
    {
        string relativePath = Path.Combine("Data", "tasks.json");
        string absolutePath = Path.GetFullPath(relativePath);
        string fileName = Path.GetFileName(relativePath);
        string extension = Path.GetExtension(relativePath);

        string joriyJild = Environment.CurrentDirectory;
        Console.WriteLine("Joriy jild: " + joriyJild);
        Console.WriteLine("To'liq manzil: " + absolutePath);
        Console.WriteLine("Fayl nomi: " + fileName);
        Console.WriteLine("Fayl kengaytmasi: " + extension);
    }

    public static void Task02()
    {
        
    }
}