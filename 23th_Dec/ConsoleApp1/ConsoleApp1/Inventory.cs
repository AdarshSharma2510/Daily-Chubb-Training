//using System.Collections.Generic;

//public class Product
//{
//    public int ID;
//    public string Name;
//    public double Price;
//    public int Quantity;

//    public Product(int id, string name, double rate, int quant)
//    {
//        this.ID = id;
//        this.Name = name;
//        this.Price = rate;
//        this.Quantity = quant;
//    }
//}

//public class Inventory
//{
//    public static void inven(string[] args)
//    {
//        List<Product> inventory = new List<Product>();

//        inventory.Add(101, "Laptop", 55000, 10);
//        inventory.Add(102, "Mouse", 800, 25);
//        inventory.Add(103, "Keyboard", 1500, 15);
//        inventory.Add(104, "Monitor", 12000, 3);
//        inventory.Add(105, "Webcam", 3000, 2);

//        // 1.
//        inventory.Add(106, "GPU", 800000, 1);

//        // 2.
//        int searchId = 103;
//        foreach (Product prod in inventory)
//        {
//            if (prod.ID == searchId)
//            {
//                Console.WriteLine($"Found : {prod.Name}, Price : {prod.Price}, Quantity : {prod.Quantity}");
//                break;
//            }
//        }

//        // 3.

//        int updateId = 104;
//        int updatedQuantity = 10;
//        foreach (Product prod in inventory)
//        {
//            if (prod.ID == updateId)
//            {
//                prod.Quantity = updatedQuantity;
//                Console.WriteLine($"Updated : {prod.Name}, Price : {prod.Price}, Quantity : {prod.Quantity}");
//            }
//        }

//        // 4. 
//        int Removeid = 106;
//        foreach (Product p in products)
//        {
//            if (p.Id == id)
//            {
//                products.Remove(p);
//                Console.WriteLine("Product removed.");
//                break;
//            }
//        }

//        // 5. 
//        Console.WriteLine("\nProducts with quantity below 5:");

//        foreach (Product p in products)
//        {
//            if (p.Quantity < 5)
//            {
//                Console.WriteLine($"{p.Id} - {p.Name} - {p.Quantity}");
//            }
//        }

//        // 6.
//        double total = 0;

//        foreach (Product p in products)
//        {
//            total += p.Price * p.Quantity;
//        }

//        Console.WriteLine($"\nTotal Inventory Value: {total}");

//        // 7.
//        Product expensive = products[0];

//        foreach (Product p in products)
//        {
//            if (p.Price > expensive.Price)
//            {
//                expensive = p;
//            }
//        }

//        Console.WriteLine("\nMost Expensive Product:");
//        Console.WriteLine($"{expensive.Id} - {expensive.Name} - {expensive.Price}");

//    }
//}