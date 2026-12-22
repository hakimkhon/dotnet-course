namespace Homeworks.Services;

using System;
using System.Threading;

public class Heals
{
    private readonly IHeals _healsService;

    public Heals(IHeals healsService) => _healsService = healsService;  

    public void Run()
    {
        while (true)
        {
            SendHeartbeat();
            Thread.Sleep(60000);
        }
    }

    private void SendHeartbeat()
    {
        DateTime today = DateTime.Now;

        string message = _healsService.CreateMessage(today);

        _healsService.WriteToConsole(message);

        _healsService.WriteToFile(message, today);
    }
}
