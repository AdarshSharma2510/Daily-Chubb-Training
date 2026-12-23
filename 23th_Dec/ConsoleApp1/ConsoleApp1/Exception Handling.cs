//using System;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        try
//        {
//            int a = 100;
//            int b = 0;

//            int result = a / b;
//            // 1000 records -- they are in memory
//            // some LINQ Statements
//            // Exception

//            Console.WriteLine(result);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Error: " + ex.Message);
//        }
//        finally
//        {
//            // Freeing up your memory
//            Console.WriteLine("Execution completed");
//        }

//        Console.WriteLine("Application continues...");
//    }
//}

using System;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter a number: ");

            int number = int.Parse(Console.ReadLine()!);

            int result = 100 / number;

            Console.WriteLine("Result: " + result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid integer");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Operation completed");
        }
    }
}