using HomeTasks.JsonLoggers.Heartbeats;

internal class Program
{
    private static void Main(string[] args)
    {
        IHeartbeatService heartbeatService = new HeartbeatService();

        HeartbeatRunner heartbeatRunner = new HeartbeatRunner(heartbeatService);

        heartbeatRunner.Run();
    }
}

