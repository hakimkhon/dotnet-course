namespace HomeTasks.TextFileWriter.Heartbeats;

using System;
using System.Threading;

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

        string message = _heartbeatService.CreateMessage(now);

        _heartbeatService.WriteToConsole(message);

        _heartbeatService.WriteToFile(message, now);
    }
}