namespace HomeTasks.JsonLoggers.Heartbeats;

using System;
using System.Threading;
using System.Globalization;
using HomeTasks.JsonLoggers.Models;

public class HeartbeatRunner
{
    private readonly IHeartbeatService _heartbeatService;

    public HeartbeatRunner(IHeartbeatService heartbeatService)
        => _heartbeatService = heartbeatService;

    public void Run()
    {
        while (true)
        {
            SendHeartbeat();
            Thread.Sleep(5000);
        }
    }

    private void SendHeartbeat()
    {
        DateTime now = DateTime.Now;
        Heartbeat heartbeat = new Heartbeat()
        {
            Date = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Time = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            Message = "Server ishlamoqda"
        };

        _heartbeatService.WriteToConsole(heartbeat);

        _heartbeatService.WriteToFile(heartbeat);
    }
}