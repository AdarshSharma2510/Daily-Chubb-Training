using System;

class Switch
{
    public static void fror()
    {
        object[] values = { 100, 200, "Rahul", 25.5, true };

        foreach (object value in values)
        {
            switch (value)
            {
                case int number:
                    Console.WriteLine($"Integer : {number}");
                    break;

                case string name:
                    Console.WriteLine($"String : {name}");
                    break;

                case double amount:
                    Console.WriteLine($"Double : {amount}");
                    break;

                case bool status:
                    Console.WriteLine($"Boolean : {status}");
                    break;
                default:
                    Console.WriteLine($"Unknown Type");
                    break;

            }
        }
    }
}