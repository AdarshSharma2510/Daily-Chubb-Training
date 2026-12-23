using System.Collections.Generic;
using System;
using System.Linq;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public string Category { get; set; }
    public int Quantity { get; set; }

    public Product(int Id, string Name, string Category, int price, int Quantity)
    {
        this.Id = Id;
        this.Name = Name;
        this.Category = Category;
        this.Price = price;
        this.Quantity = Quantity;
    }
    public override string ToString()
    {
        return $"{Name} (${Price})";
    }
}

public class Inventory
{
    public static void Maina()
    {
        List<Product> inventory = new List<Product>
        {
            new Product (101,"Laptop","Electronics", 55000, 10 ),
            new Product (102, "Mouse", "Accessories", 800, 20 ),
            new Product (103, "Keyboard","Accessories",   1500,   15 ),
            new Product (104, "Monitor","Electronics",   12000,  5 ),
            new Product (105, "Webcam",  "Accessories",   3000, 3 ),
            new Product (106, "Tablet", "Electronics",   25000,   8 )
        };

        List<Product> above = new List<Product>();
        above = inventory.FindAll(x => x.Price >= 5000);

        //Console.WriteLine(string.Join(", ", above));

        var details = inventory.Select(x => $"Id: {x.Id}, Name: {x.Name}, Category: {x.Category}, Price: {x.Price}, Quantity: {x.Quantity}");

        //Console.WriteLine(string.Join(", ", details));

        var sorted = inventory.OrderByDescending(x => x.Price);

        //Console.WriteLine(string.Join(", ", sorted));

        var top = inventory.OrderByDescending(x => x.Price).Take(3).Select(x => $"Id: {x.Id}, Name: {x.Name}, Category: {x.Category}, Price: {x.Price}, Quantity: {x.Quantity}"); ;

        //Console.WriteLine(string.Join(", ", top));

        var grouped = inventory.GroupBy(x => x.Category);
        //foreach (var group in grouped)
        //{
        //    Console.WriteLine($"{group.Key}");
        //    foreach (var item in group)
        //    {
        //        Console.WriteLine($"  Id: {item.Id}, Name: {item.Name}, Price: {item.Price}, Quantity: {item.Quantity}");
        //    }
        //}

        var avg = inventory.Average(x => x.Price);
        //Console.WriteLine(avg);

        var sum = inventory.Sum(x => x.Price);

        var less = inventory.FindAll(x => x.Quantity <= 5);

    }
}