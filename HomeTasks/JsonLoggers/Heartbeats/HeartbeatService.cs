namespace HomeTasks.TextFileWriter.Heartbeats;

using System;
using System.IO;
using System.Globalization;

public class HeartbeatService : IHeartbeatService
{
    private readonly string _directoryPath;

    public HeartbeatService()
    {
        string absolutePath = @"D:\DotNet\dotnet-course\HomeTasks\TextFileWriter";
        string folder = "data";

        _directoryPath = Path.Combine(absolutePath, folder);

        Directory.CreateDirectory(_directoryPath);
    }

    public string CreateMessage(DateTime dateTime)
    {
        string date = dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        string time = dateTime.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

        string message = $"Date: {date} Time: {time} Messega: Server ishlamoqda";

        return message;
    }

    public void WriteToConsole(string message)
    {
        Console.WriteLine(message);
    }

    public void WriteToFile(string message, DateTime dateTime)
    {
        string fileName = dateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        string filePath = Path.Combine(_directoryPath, $"{fileName}.txt");

        File.AppendAllText(filePath, message + Environment.NewLine);
    }
}