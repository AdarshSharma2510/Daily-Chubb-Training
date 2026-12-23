//using System.Collections.Generic;

//public class Employee
//{
//    int Id;
//    string Name;
//    string Designation;

//    public Employee(int id, string name, string designation)
//    {
//        this.Id = id;
//        this.Name = name;
//        this.Designation = designation;
//    }
//}

//public class Department
//{
//    public static void dept(string[] args)
//    {
//        Dictionary<string, List<Employee>> office = new Dicitonary<string, List<Employee>>()
//        {
//            {
//                "IT", new List<Employee>()
//                {
//                    new Employee(101, "Rahul", "Developer"),
//                    new Employee(102, "Priya", "Tester"),
//                    new Employee(103, "Arjun", "Manager")
//                }
//            },

//            {
//                "HR", new List<Employee>()
//                {
//                    new Employee(104, "Sneha", "Recruiter"),
//                    new Employee(105, "Kiran", "HR Executive")
//                }
//            },

//            {
//                "Operations", new List<Employee>()
//                {
//                    new Employee(106, "Amit", "Analyst"),
//                    new Employee(107, "Neha", "Coordinator")
//                }
//            }
//        };

//        // 1. 
//        if (office.ContainsKey("Testing"))
//        {
//            Console.WriteLine("Department already exists");
//        }
//        else
//        {
//            office.Add("Testing", new List<Employee>());
//        }

//        // 2.
//        Employee emp = { 108, "Rohit", "Manager" };

//        stirng AddDeptName = "HR";
//        office.[AddDeptName].Add(emp);

//        // 3. 

//        searchId = 105;

//        foreach (var dept in office)
//        {
//            foreach (Employee emp in dept.Value)
//            {
//                if (emp.Id == id)
//                {
//                    Console.WriteLine("Employee Found!");
//                    Console.WriteLine("Name: " + emp.Name);
//                    Console.WriteLine("Designation: " + emp.Designation);
//                    Console.WriteLine("Department: " + dept.Key);
//                    break;
//                }
//            }
//        }
//        // 4. 
//        Employee found = null;

//        foreach (Employee emp in office["HR"])
//        {
//            if emp.Id = id{
//                found = emp;
//                break;
//            }
//        }

//        if (found != null)
//        {
//            office["HR"].Remove(found);
//            office["IT"].Add(found);
//        }

//        // 5. 
//        foreach (var dept in departments)
//        {
//            Console.WriteLine(dept.Key + ": " + dept.Value.Count);
//        }

//        // 6.
//        string highestDept = "";
//        int maxCount = -1;

//        foreach (var dept in departments)
//        {
//            if (dept.Value.Count > maxCount)
//            {
//                maxCount = dept.Value.Count;
//                highestDept = dept.Key;
//            }
//        }

//        Console.WriteLine("Department with highest employees: " + highestDept);
//        Console.WriteLine("Employee Count: " + maxCount);

//        // 7. 
//        int total = 0;

//        foreach (var dept in departments)
//        {
//            total += dept.Value.Count;
//        }

//        Console.WriteLine("Total Employees: " + total);
//    }
//}