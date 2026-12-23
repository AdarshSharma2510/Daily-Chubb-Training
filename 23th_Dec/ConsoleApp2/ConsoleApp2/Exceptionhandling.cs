using System;

public class InsufficientStockException : Exception
{
    public InsufficientStockException(string message) : base(message) { }
}

public class Product
{
    public int AvailableStock { get; private set; }

    public Product(int initialStock)
    {
        AvailableStock = initialStock;
    }

    public void Purchase(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }

        if (quantity > AvailableStock)
        {
            throw new InsufficientStockException($"Requested quantity ({quantity}) exceeds available stock ({AvailableStock}).");
        }

        AvailableStock -= quantity;
        Console.WriteLine($"Order successful! Purchased {quantity} unit(s). Remaining stock: {AvailableStock}");
    }
}

public class Program
{
    public static void ProcessOrder(Product product, string input)
    {
        try
        {
            Console.WriteLine($"\nInput: \"{input}\"");
            int quantity = int.Parse(input);
            product.Purchase(quantity);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Invalid numeric input. Please enter a valid integer.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InsufficientStockException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Order processing completed");
        }
    }

    public static void Main()
    {
        Product product = new Product(20);

        string[] testInputs = { "5", "-2", "50", "0", "abc" };
        foreach (string input in testInputs)
        {
            ProcessOrder(product, input);
        }

        Console.Write("\nEnter quantity to purchase: ");
        string userInput = Console.ReadLine();
        ProcessOrder(product, userInput);
    }
}