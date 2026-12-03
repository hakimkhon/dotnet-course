using Generics.Models;

namespace _15_generics_and_class_types
{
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

            // Task 03
            var navbat1 = new GenericQueue<string>();
            navbat1.Dequeue();
            navbat1.Peek();
            navbat1.Enqueue("Birinchi");
            navbat1.Enqueue("Ikkinchi");
            navbat1.Enqueue("uchinchi");
            navbat1.Dequeue();

            var navbat2 = new GenericQueue<int>();

            navbat2.Enqueue(23);
            navbat2.Enqueue(33);
            navbat2.Enqueue(43);
            navbat2.Peek();
            navbat2.Dequeue();
        }
    }
}