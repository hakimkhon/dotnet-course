namespace HomeTasks.JsonLoggers.Heartbeats;

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using HomeTasks.JsonLoggers.Models;

public class HeartbeatService : IHeartbeatService
{
    private readonly string _directoryPath;

    public HeartbeatService()
    {
        string absolutePath = @"D:\DotNet\dotnet-course\HomeTasks\JsonLoggers";
        string folder = "data";

        _directoryPath = Path.Combine(absolutePath, folder);

        Directory.CreateDirectory(_directoryPath);
    }

    public void WriteToConsole(Heartbeat heartbeat) => Console.WriteLine(
        $"Date: {heartbeat.Date} Time: {heartbeat.Time} Message: {heartbeat.Message}");

    public void WriteToFile(Heartbeat heartbeat)
    {
        string fileName = heartbeat.Date;

        string filePath = Path.Combine(
            _directoryPath, $"{fileName}.json"
        );

        List<Heartbeat> heartbeats = [];

        if (File.Exists(filePath))
        {
            string content = File.ReadAllText(filePath);

            heartbeats = JsonSerializer
                .Deserialize<List<Heartbeat>>(content) ?? [];
        }

        heartbeats.Add(heartbeat);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string jsonString = JsonSerializer.Serialize(
            heartbeats, options
        );

        File.WriteAllText(filePath, jsonString);
    }
}