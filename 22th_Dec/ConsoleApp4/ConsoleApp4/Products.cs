using System;
using System.Collections.Generic;
public class Products
{
    public static void prods(string[] args)
    {
        Dictionary<string, int> products = new Dictionary<string, int>();

        products.Add("Laptop", 55000);
        products.Add("Mouse", 800);
        products.Add("Keyboard", 1500);
        products.Add("Monitor", 12000);
        products.Add("Headphones", 2500);

        products.Add("WebCam", 3000);
        products["laptop"] = 52000;

        products.Remove("Mouse");

        Console.WriteLine(products["Monitor"]);

        Console.WriteLine(products.ContainsKey("Printer"));

        products.TryAdd("Keyboard", 2500);

        if (products.TryGetValue("Printer", out int price))
        {
            Console.WriteLine(price);
        }
        else
        {
            Console.WriteLine("Product not found");
        }

        foreach (var product in products)
        {
            Console.WriteLine($"{product.Key} - {product.Value}");
        }

        Console.WriteLine(products.Count);
    }

}
