using Generics.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        // Task 01
        var son = new ValueHolder<int>(25);
        var matn = new ValueHolder<string>("C#");
        var onlikSon = new ValueHolder<decimal>(149.99M);

        // son.Show();
        // matn.Show();
        // onlikSon.Show();

        // Task 02
        var obekt1 = new NamedValue<int, string>(100, "Laptop");
        var obekt2 = new NamedValue<string, decimal>("Currency", 12450.50M);

        // obekt1.Describe();
        // obekt2.Describe();

        
    }
}
