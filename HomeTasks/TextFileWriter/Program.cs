using HomeTasks.TextFileWriter.Heartbeats;

internal class Program
{
    private static void Main(string[] args)
    {
        IHeartbeatService iHeartbeatService = new HeartbeatService();

        HeartbeatRunner heartbeatRunner = new HeartbeatRunner(iHeartbeatService);

        heartbeatRunner.Run();
    }
}

