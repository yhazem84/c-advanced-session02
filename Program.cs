using CSAdvanced_02;

#region Products list intialization
List<Product> products = new()
{
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9,Name="Headphones", Category="Electronics", Price=150,Stock=40 }
};
#endregion

#region Search Products
static void SearchProducts(List<Product> products, Func<Product, bool> filter)
{
    foreach (var p in products)
    {
        if (filter(p))
        {
            Console.WriteLine($"{p.Name} - {p.Price}$ (Stock: {p.Stock})");
        }
    }
}

Console.WriteLine("---Electronics---");
SearchProducts(products, p => p.Category == "Electronics");
Console.WriteLine("---------------------------");

Console.WriteLine("---Under 50$---");
SearchProducts(products, p => p.Price < 50);
Console.WriteLine("---------------------------");

Console.WriteLine("---In Stock---");
SearchProducts(products, p => p.Stock > 0);
Console.WriteLine("---------------------------");

Console.WriteLine("---Clothing under 100$---");
SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100);
Console.WriteLine("---------------------------");

//Func delegate that takes a Product and returns a bool to achieve a certain condition of filter purpose
#endregion

#region Print Report
static void PrintReport (List<Product> products, Action<Product> report)
{
    foreach (var p in products)
        {
        report(p);
        }

}

Console.WriteLine("---Short Report---");
PrintReport(products, p=> Console.WriteLine($"{p.Name} - {p.Price}$"));
Console.WriteLine("---------------------------");

Console.WriteLine("---Detailed Report---");
PrintReport(products, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
Console.WriteLine("---------------------------");

// action delegate that takes product and doesn't return anything to print what I want in the report
#endregion

#region Transform Products
static void TransformProducts(List<Product> products, Func<Product, string> transformation)
{
    foreach (var p in products)
    {
        Console.WriteLine(transformation(p));
    }
}
Console.WriteLine("---Summary List---");
TransformProducts(products, p => $"{p.Name} (${p.Price})");
Console.WriteLine("---------------------------");

Console.WriteLine("---Price Label---");
TransformProducts(products, p => p.Price > 100 ? $"{p.Name}: Expensive!" : $"{p.Name}: Affordable");
Console.WriteLine("---------------------------");

// func delegate that takes product and returns a string to transform the product into a certain string format
#endregion

#region Filter Products
static void FilterProducts(List<Product> products, Predicate<Product> filter)
{
    foreach (var p in products)
    {
        if (filter(p))
        {
            Console.WriteLine($"{p.Name}: only {p.Stock} left!");
        }
    }
}
Console.WriteLine("---Low Stock Alert---");
FilterProducts(products, p => p.Stock < 20);

// predicate delegate that takes product and returns a bool to filter products based on a condition
#endregion





