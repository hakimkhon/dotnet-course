namespace Linqs.Tasks;

public static class HomeWork
{
    public static void Tasks01()
    {
        var products = Data.Products;

        IEnumerable<string> myStocks = products
            .Where(product => product.Stock <= 5 && product.Stock != 0)
            .OrderByDescending(product => product.Stock)
            .Select(product => $"{product.Name}: {product.Stock}, {product.Rating}");

        Data.Print(myStocks);
    }

    public static void Tasks02()
    {
        var products = Data.Products;

        var myCategory = products
            .Where(p =>
                p.IsActive &&
                (p.Category == "Telefonlar" || p.Category == "Texnika") &&
                (p.Brand == "Samsung" || p.Brand == "Sony"))
            .OrderByDescending(p => p.Price)
            .Select(p => new
            {
                p.Name,
                p.Brand,
                p.Price
            });

        Data.Print(myCategory);
    }
    public static void Tasks03()
    {
        var products = Data.Products;

        var myProduct = products
            .GroupBy(product => product.Category)
            .OrderBy(group => group.Key)
            .SelectMany(group => group
                .OrderByDescending(product => product.Price)
                .Take(2))
            .Select(product => $"{product.Category}: {product.Name}, {product.Price}");

        Data.Print(myProduct);
    }

    // public static void TasksTest()
    // {
    //     var products = Data.Products;

    //     var myProduct = products
    //         .Where(p => p.IsActive)
    //         .GroupBy(product => product.Brand)
    //         .OrderBy(group => group.Key)
    //         .SelectMany(group => group
    //             .OrderByDescending(product => product.Stock)
    //             .Take(2))
    //         .Select(product => $"{product.Brand} - {product.Name}, {product.Stock}, {product.Price}");

    //     Data.Print(myProduct);
    // }

    public static void Tasks04()
    {
        var products = Data.Products;

        var myProduct = products
            .GroupBy(p => p.Brand)
            .Select(group => new
            {
                Brand = group.Key,
                Count = group.Count(),
                Average = group.Average(p => p.Rating),
                Max = group.Max(p => p.Rating)
            })
            .Where(p => p.Average >= 4.5)
            .OrderByDescending(p => p.Average);

        Data.Print(myProduct);
    }

}