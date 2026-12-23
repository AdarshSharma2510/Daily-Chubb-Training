using System;

class InsufficientStockException : Exception
{
    public InsufficientStockException(string message)
        : base(message)
    {
    }
}

class Program
{
    public static void PlaceOrder(int quantity)
    {
        int availableStock = 10;

        if (quantity > availableStock)
        {
            throw new InsufficientStockException(
                "Requested quantity exceeds available stock");
        }

        Console.WriteLine("Order placed successfully");
    }

    public static void Main(string[] args)
    {
        try
        {
            PlaceOrder(15);
        }
        catch (InsufficientStockException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}