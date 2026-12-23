namespace HomeTasks.TextFileWriter.Heartbeats;

public interface IHeartbeatService
{
    string CreateMessage(DateTime dateTime);

    void WriteToConsole(string message);

    void WriteToFile(string message, DateTime dateTime);
}