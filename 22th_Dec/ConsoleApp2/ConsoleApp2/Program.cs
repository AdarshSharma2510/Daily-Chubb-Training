public class Program
{
    public static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        int result1 = calc.Add(5, 10); // Calls Add(int, int)
        int result2 = calc.Add(5, 10, 15); // Calls Add(int, int, int)
        double result3 = calc.Add(5.5, 10.5); // Calls Add(double, double)
        
        Console.WriteLine($"Result of Add(int, int): {result1}");
        Console.WriteLine($"Result of Add(int, int, int): {result2}");
        Console.WriteLine($"Result of Add(double, double): {result3}");
    }
}