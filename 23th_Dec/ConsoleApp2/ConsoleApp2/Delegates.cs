using System.Security.Cryptography.X509Certificates;

class Delegate
{
    public delegate int DeliveryCharge(int distance);

    public static int StandardDelivery(int distance)
    {
        return distance * 10;
    }

    public static int ExpressDelivery(int distance)
    {
        return distance * 20;
    }

    public static int PremiumDelivery(int distance)
    {
        return distance * 30;
    }

    public static int CalculateDelivery(int distance, DeliveryCharge charge)
    {
        return charge(distance);
    }
    public static void Mains()
    {
        int distance = 25;
        Console.WriteLine("Using Methods:");
        Console.WriteLine($"Standard: ₹{CalculateDelivery(distance, StandardDelivery)}");
        Console.WriteLine($"Express: ₹{CalculateDelivery(distance, ExpressDelivery)}");
        Console.WriteLine($"Premium: ₹{CalculateDelivery(distance, PremiumDelivery)}");
    }
}