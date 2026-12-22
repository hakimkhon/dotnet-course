namespace Homeworks.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        IHeals service = new HealsService();

        Heals heals = new Heals(service);

        heals.Run();
    }
}
