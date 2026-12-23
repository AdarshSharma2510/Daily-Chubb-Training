using System;

class Lambda
{
    public delegate int Operation(int a, int b); // Delegate

    public static void lamb(string[] args)
    {
        Operation add = (a, b) => a + b; // Lambda Expression

        Operation subtract = (a, b) => a - b;

        Operation multiply = (a, b) => a * b;

        Console.WriteLine("Addition: " + add(20, 10));

        Console.WriteLine("Subtraction: " + subtract(20, 10));

        Console.WriteLine("Multiplication: " + multiply(20, 10));

        Operation calculate = (a, b) => // It can also be written in multiple lines
        {
            int result = a + b;
            Console.WriteLine("Calculating...");
            return result;
        };

        Console.WriteLine(calculate(10, 20));
    }
}
// Instead of writing
// int add(int a, int b)
//{ 
//    return a + b;
//}
// We simply write add = (a, b) => a + b;