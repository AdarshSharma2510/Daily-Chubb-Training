using System;
using System.Collections.Generic;

public class Department
{
    public static void dept(string[] args)
    {
        // Initialize the dictionary with departments and their employee lists
        Dictionary<string, List<string>> departments = new Dictionary<string, List<string>>
        {
            { "IT", new List<string> { "Rahul", "Priya", "Arjun" } },
            { "HR", new List<string> { "Sneha", "Kiran" } },
            { "Finance", new List<string> { "Amit", "Neha" } }
        };

        // 1. Add a new employee to IT
        departments["IT"].Add("Vikram");

        // 2. Remove Kiran from HR
        departments["HR"].Remove("Kiran");

        // 3. Create a new department named Marketing with two employees
        departments.Add("Marketing", new List<string> { "Rohan", "Ananya" });

        // 4. Display only IT employees
        Console.WriteLine("4. IT Employees:");
        if (departments.TryGetValue("IT", out List<string> itEmployees))
        {
            Console.WriteLine(string.Join(", ", itEmployees));
        }

        // 5. Display each department and its employee count
        Console.WriteLine("\n5. Department Employee Counts:");
        foreach (var dept in departments)
        {
            Console.WriteLine($"{dept.Key}: {dept.Value.Count}");
        }

        // 6. Display all departments along with their employees
        Console.WriteLine("\n6. All Departments and Employees:");
        foreach (var dept in departments)
        {
            Console.WriteLine($"{dept.Key} -> {string.Join(", ", dept.Value)}");
        }
    }
}
