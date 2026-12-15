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
        string folderPath = Path.Combine(Environment.CurrentDirectory, "Data");
        DirectoryInfo dirInfo = Directory.CreateDirectory(folderPath);
        Console.WriteLine($"{dirInfo.FullName} manzilda papka yaratildi");

        string filePath = Path.Combine(folderPath, "notes.txt");

        // 1-qatorni faylga yozish
        string newTextOne = "Hello World!";
        File.WriteAllText(filePath, newTextOne);

        // 2-qatorni yangi qatordan qo'shish (newTextOne ni qayta qo'shish shart emas, chunki u faylda bor)
        string newTextTwo = Environment.NewLine + "2-qator";
        File.AppendAllText(filePath, newTextTwo);

        // Natijani o'qish va ekranga chiqarish
        string result = File.ReadAllText(filePath);
        Console.WriteLine(result);
    }

    public static void Task03()
    {
        string folderPath = @"E:\DotNet\dotnet-course\intermediate\18-files-and-json\Data";
        // string filePath = Path.Combine(folderPath, "notes.txt");
        string[] files = Directory.GetFiles(folderPath);

        foreach (string file in files)
        {
            Console.WriteLine(Path.GetFileName(file));
        }
    }
}
