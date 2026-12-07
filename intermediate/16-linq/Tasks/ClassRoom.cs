namespace Linqs.Tasks;

public static class ClassRoom
{
    public static void Tasks01()
    {
        var products = Data.Products;

        var myProduct = products
            .Where(w => w.Price > 1_000_000)
            .Select(w => $"{w.Name}: {w.Brand}, {w.Price}, {w.Stock}");

        Data.Print(myProduct);
    }

    public static void Tasks02()
    {
        var products = Data.Products;

        var myProduct = products
            .Where(w => w.IsActive == true)
            .Select(w => $"{w.Name}: {w.Price}");

        Data.Print(myProduct);
    }

    public static void Tasks03()
    {
        var products = Data.Products;

        var myProduct = products
            .Where(w => w.Category == "Texnika")
            .Select(w => $"{w.Name}");

        Data.Print(myProduct);
    }

    public static void Tasks04()
    {
        var products = Data.Products;

        var myProduct = products
            .Where(w => w.Brand == "Samsung")
            .Select(w => $"{w.Name}");

        if (myProduct.Any())
            Data.Print(myProduct);

        else
            Console.WriteLine("Mahsulot topilmadi");
    }

    public static void Tasks05()
    {
        var products = Data.Products;

        var myProduct = products
            .OrderBy(w => w.Price)
            .Take(5)
            .Select(w => $"{w.Name} - {w.Price}");

        Data.Print(myProduct);
    }

    public static void Tasks06()
    {
        var products = Data.Products;

        var myProduct = products
            .OrderByDescending(w => w.Price)
            .Take(10)
            .Select(w => $"{w.Name} - {w.Price}");

        Data.Print(myProduct);
    }

    public static void Tasks07()
    {
        var products = Data.Products;

        var myProduct = products
            .OrderByDescending(w => w.Rating)
            .Where(w => w.Rating >= 4.5)
            .Select(w => $"{w.Name} - {w.Rating}");

        Data.Print(myProduct);
    }

    public static void Tasks08()
    {
        var products = Data.Products;

        var myProduct = products
            .Where(w => w.Stock == 0)
            .Select(w => $"{w.Name} - {w.Stock}");

        Data.Print(myProduct);
    }

    public static void Tasks09()
    {
        var products = Data.Products;

        var myProduct = products
            .Select(w => w.Category)
            .Distinct();

        Data.Print(myProduct);
    }

    public static void Tasks10()
    {
        var products = Data.Products;

        var myProduct = products
            .GroupBy(w => w.Category)
            .Select(w => new
            {
                Category = w.Key,
                Count = w.Count()
            });

        Data.Print(myProduct);
    }

    public static void Tasks11()
    {
        var products = Data.Products;

        var myProduct = products
            .GroupBy(w => w.Category)
            .Select(x => new
            {
                Category = x.Key,
                Count = x.Count(),
                Average = x.Average(p => p.Price),
            });

        Data.Print(myProduct);
    }

    public static void Tasks12()
    {
        var products = Data.Products;

        var myDictionary = products
        .ToDictionary(e => e.Id);

        Console.Write(myDictionary[25].Name);
    }

    public static void Tasks13()
    {
        var products = Data.Products;
        int i = 0;
        var myProduct = products
            .Select(w => new
            {
                Name = w.Name,
                TotalPrice = w.Stock * w.Price
            });

        var result = myProduct
            .Select(p => $"{i++} - {p.Name}: {p.TotalPrice}");

        var sum = myProduct.Sum(p => p.TotalPrice);

        Data.Print(result);

        Console.WriteLine($"Summa = {sum}");
    }

    public static void Tasks14()
    {
        var products = Data.Products;

        var myProduct = products
           .GroupBy(w => w.Brand)
           .Select(group => new
           {
               Brend = group.Key,
               TotalProductCount = group.Count()
           })
           .OrderByDescending(w => w.TotalProductCount)
           .Take(3);

        Data.Print(myProduct);
    }

    public static void Tasks15()
    {
        var products = Data.Products;

        var myProduct = products
           .Where(w => w.IsActive
                && w.Price >= 200_000
                && w.Price <= 5_000_000
                && w.Stock > 0)
           .Select(w => new
           {
               Name = w.Name,
               Category = w.Category,
               Price = w.Price
           })
           .OrderBy(w => w.Category)
           .ThenByDescending(w => w.Price);

        Data.Print(myProduct);
    }

}