using C__Advanced_Session02;

internal class Program
{
    private static void Main(string[] args)
    {
        List<Product> Catalog = new()
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200.00, Stock = 10 },
            new Product { Id = 2, Name = "Smartphone", Category = "Electronics", Price = 800.00, Stock = 20 },
            new Product { Id = 3, Name = "Headphones", Category = "Electronics", Price = 150.00, Stock = 30 },
            new Product { Id = 4, Name = "Shoes", Category = "Fashion", Price = 100.00, Stock = 15 },
            new Product { Id = 5, Name = "T-shirt", Category = "Fashion", Price = 25.00, Stock = 50 },
            new Product { Id = 6, Name = "Coffee Maker", Category = "Home Appliances", Price = 80.00, Stock = 12 },
            new Product { Id = 7, Name = "Blender", Category = "Home Appliances", Price = 60.00, Stock = 18 },
            new Product { Id = 8, Name = "Jeans", Category = "Clothing", Price = 60.00, Stock = 12 },
            new Product { Id = 9, Name = "Jacket", Category = "Clothing", Price = 120.00, Stock = 5 },
            new Product { Id = 10, Name = "Socks", Category = "Clothing", Price = 15.00, Stock = 0 }
        };

        Console.WriteLine("--- Electronics ---");
        foreach (Product product in SearchProducts(Catalog, p => p.Category == "Electronics"))
        {
            Console.WriteLine($"{product.Name} - ${product.Price:0.00} (Stock: {product.Stock})");
        }

        Console.WriteLine();
        Console.WriteLine("--- Under $50 ---");
        foreach (Product product in SearchProducts(Catalog, p => p.Price < 50))
        {
            Console.WriteLine($"{product.Name} - ${product.Price:0.00} (Stock: {product.Stock})");
        }

        Console.WriteLine();
        Console.WriteLine("--- In Stock ---");
        foreach (Product product in SearchProducts(Catalog, p => p.Stock > 0))
        {
            Console.WriteLine($"{product.Name} - ${product.Price:0.00} (Stock: {product.Stock})");
        }

        Console.WriteLine();
        Console.WriteLine("--- Clothing Under $100 ---");
        foreach (Product product in SearchProducts(Catalog, p => p.Category == "Clothing" && p.Price < 100))
        {
            Console.WriteLine($"{product.Name} - ${product.Price:0.00} (Stock: {product.Stock})");
        }

        Console.WriteLine();
        Console.WriteLine("--- Short Report ---");
        PrintReport(Catalog, p => Console.WriteLine($"{p.Name} - ${p.Price:0.00}"));

        Console.WriteLine();
        Console.WriteLine("--- Detailed Report ---");
        PrintReport(Catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price:0.00} | Stock: {p.Stock}"));

        Console.WriteLine();
        Console.WriteLine("--- Summary List ---");
        List<string> summaries = TransformProducts(Catalog, p => $"{p.Name} (${p.Price:0.00})");
        foreach (string summary in summaries)
        {
            Console.WriteLine(summary);
        }

        Console.WriteLine();
        Console.WriteLine("--- Price Labels ---");
        List<string> labels = TransformProducts(Catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
        for (int i = 0; i < Catalog.Count; i++)
        {
            Console.WriteLine($"{Catalog[i].Name}: {labels[i]}");
        }

        Console.WriteLine();
        Console.WriteLine("--- Low-Stock Alert ---");
        foreach (Product product in FilterProducts(Catalog, p => p.Stock < 20))
        {
            Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
        }
    }

    // Func<Product, bool> supplies the condition used to search the products.
    private static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> results = new();
        foreach (Product product in products)
        {
            if (filter(product))
            {
                results.Add(product);
            }
        }

        return results;
    }

    // Action<Product> runs a void operation for each product.
    private static void PrintReport(List<Product> products, Action<Product> action)
    {
        foreach (Product product in products)
        {
            action(product);
        }
    }

    // Func<Product, string> maps each product to a string.
    private static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> results = new();
        foreach (Product product in products)
        {
            results.Add(transform(product));
        }

        return results;
    }

    // Predicate<Product> checks each product and selects matching items.
    private static List<Product> FilterProducts(List<Product> products, Predicate<Product> filter)
    {
        List<Product> results = new();
        foreach (Product product in products)
        {
            if (filter(product))
            {
                results.Add(product);
            }
        }

        return results;
    }
}
