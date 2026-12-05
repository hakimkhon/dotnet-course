using System;
using System.Linq;
using System.Collections.Generic;
using Linqs;

internal class Program
{
    private static void Main(string[] args)
    {
        var products = Data.Product;

        IEnumerable<string> task01 = products
            .Where(product => product.Stock <= 5 && product.Stock != 0)
            .OrderBy(product => product.IsActive)
            .Select(product => $"{product.Name}: {product.Stock}, {product.Rating}");

        foreach (string item in task01)
        {
            Console.WriteLine(item);
        }
    }
}
