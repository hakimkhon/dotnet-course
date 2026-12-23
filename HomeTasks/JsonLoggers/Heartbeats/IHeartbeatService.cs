namespace HomeTasks.JsonLoggers.Heartbeats;

using HomeTasks.JsonLoggers.Models;

public interface IHeartbeatService
{
    void WriteToConsole(Heartbeat heartbeat);

    void WriteToFile(Heartbeat heartbeat);
}