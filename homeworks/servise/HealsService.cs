namespace Homeworks.Services;

using System;
using System.IO;
using System.Globalization;

public class HealsService : IHeals
{
    private readonly string _directoryPath;

    public HealsService()
    {
        string absolutePath = @"E:\DotNet\dotnet-course\homeworks";
        string folder = "data";

        _directoryPath = Path.Combine(absolutePath, folder);

        Directory.CreateDirectory(_directoryPath);
    }

    public string CreateMessage(DateTime dateTime)
    {
        string date = dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        string time = dateTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

        string message = $"Date: {date} Time: {time} : Server ishlamoqda";

        return message;
    }

    public void WriteToConsole(string message)
    {
        Console.WriteLine(message);
    }

    public void WriteToFile(string message, DateTime dateTime)
    {
        // string test = dateTime.AddDays(-1);
        string fileName = dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        string filePath = Path.Combine(_directoryPath, $"{fileName}.txt");

        File.AppendAllText(filePath, message + Environment.NewLine);
    }
}