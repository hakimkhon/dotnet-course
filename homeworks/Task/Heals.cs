namespace Homeworks.Heals;

using System.IO;
using System.Text;
using System.Threading;

static class Heals
{
    public static void Run()
    {
        string relativPath = @"E:\DotNet\dotnet-course\homeworks";
        string file = "note.txt";
        string folder = "data";
        string filePath = Path.Combine(relativPath, folder);

        Directory.CreateDirectory(filePath);

        while (true)
        {
            MyFunc();
            Thread.Sleep(5000);
        }

        void MyFunc()
        {
            DateTime now = DateTime.Now;

            // Date parts
            int year = now.Year;
            int month = now.Month;
            int day = now.Day;

            // Time parts
            int hour = now.Hour;
            int minute = now.Minute;
            int second = now.Second;
            Console.WriteLine(
                $"Date: {day}.{month}.{year} Time: {hour}:{minute}:{second} : Server ishlamoqda"
            );
        }
    }
}
