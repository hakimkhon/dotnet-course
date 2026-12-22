namespace Homeworks.Services;

public interface IHeals
{
    string CreateMessage(DateTime dateTime);

    void WriteToConsole(string message);

    void WriteToFile(string message, DateTime dateTime);
}