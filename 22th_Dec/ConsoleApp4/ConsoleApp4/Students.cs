using System;
using System.Collections.Generic;

public class Students
{
	public static void ma(string[] args)
	{
        List<string> names = new List<string>()
        {
            "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
        };

        names.AddRange(new string[] { "Adarsh", "Sharma" });
        names.Insert(2, "Anjum");
        names.Remove("Arjun");
        names[names.IndexOf("Priya")] = "Anjali";
        Console.WriteLine(names.Contains("Sneha"));
        names.Sort();
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

    }
	
}
