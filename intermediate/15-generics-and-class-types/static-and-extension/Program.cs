using Statics.Models;
internal class Program
{
    private static void Main(string[] args)
    {
        // Task 01
        double fahrenheit1 = TemperatureConverter.CelsiusToFahrenheit(0);
        double fahrenheit2 = TemperatureConverter.CelsiusToFahrenheit(100);
        Console.WriteLine($"CelsiusToFahrenheit(0): {fahrenheit1}");
        Console.WriteLine($"CelsiusToFahrenheit(100): {fahrenheit2}");

        double celsius = TemperatureConverter.FahrenheitToCelsius(32);
        Console.WriteLine($"FahrenheitToCelsius(32): {celsius}");

        double kelvin = TemperatureConverter.CelsiusToKelvin(25);
        Console.WriteLine($"CelsiusToKelvin(25): {kelvin}");

        // Task 02
        string a = "C#  Course";
        Console.WriteLine("C#  Course".RemoveSpaces());
        Console.WriteLine($"{StringExtensions.IsBlank("")}");
        Console.WriteLine($"{StringExtensions.RemoveSpaces("C#  Course")}");
    }
}