namespace Asyncs.HomeWorks;

using System;
using System.Threading;

public static class Easy
{
    public static void Task01()
    {
        static void MyFunc(int start, int finish, string threadName)
        {
            for (int i = start; i <= finish; i++)
            {
                Console.WriteLine($"{threadName}: {i}");
            }
        }
        Thread firstThread = new(() => MyFunc(1, 5, "Birinchi thread"));
        Thread secondThread = new(() => MyFunc(6, 10, "Ikkinchi thread"));

        firstThread.Start();
        secondThread.Start();

        firstThread.Join();
        secondThread.Join();

        Console.WriteLine("Barcha ishlar tugadi");
    }

    public static void Task02()
    {
        WaitForTeaAsync();
        Console.WriteLine("Choy ichamiz");

        void WaitForTeaAsync()
        {
            Console.WriteLine("Choy tayyorlanmoqda");
            Thread.Sleep(2000);
            Console.WriteLine("Choy tayyor");
        }
    }

    public static async Task Task03()
    {
        Console.Write("1 - 100_000 orasida butun son kiriting\nSon: ");

        string? text = Console.ReadLine();

        // Kiritilgan qiymatni tekshirish
        if (!int.TryParse(text, out int number))
        {
            Console.WriteLine("Noto'g'ri format! Butun son kiriting.");
            return;
        }

        // Son oralig'ini tekshirish
        if (number < 1 || number > 100_000)
        {
            Console.WriteLine("Son 1 dan 100_000 gacha bo'lishi kerak.");
            return;
        }

        // Hisoblashni Task.Run orqali bajarish
        long summa = await Task.Run(() => CalculateSum(number));

        Console.WriteLine($"Yig'indi: {summa}");
    }

    public static long CalculateSum(int number)
    {
        long summa = 0;

        for (int i = 1; i <= number; i++)
        {
            summa += i;
        }

        return summa;
    }
}
