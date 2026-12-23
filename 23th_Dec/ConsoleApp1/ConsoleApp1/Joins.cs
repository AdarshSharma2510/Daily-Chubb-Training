using System;
using System.Collections.Generic;
using System.Linq;

class Emp
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
}

class Depart
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
}

class Prog
{
    public static void Mains(string[] args)
    {
        List<Emp> employees = new List<Emp>()
        {
            new Emp { Id = 101, Name = "Rahul", DepartmentId = 1 },
            new Emp{ Id = 102, Name = "Priya", DepartmentId = 2 },
            new Emp { Id = 103, Name = "Amit", DepartmentId = 1 },
            new Emp{ Id = 104, Name = "Sneha", DepartmentId = 3 },
            new Emp { Id = 105, Name = "Kiran", DepartmentId = 5 }
        };

        List<Depart> departments = new List<Depart>()
        {
            new Depart{ DepartmentId = 1, DepartmentName = "IT" },
            new Depart{ DepartmentId = 2, DepartmentName = "HR" },
            new Depart { DepartmentId = 3, DepartmentName = "Finance" },
            new Depart { DepartmentId = 4, DepartmentName = "Marketing" }
        };

        //var result = employees.Join(
        //    departments,
        //    e => e.DepartmentId,
        //    d => d.DepartmentId,
        //    (e, d) => new
        //    {
        //        e.Name,
        //        d.DepartmentName
        //    }
        //);


        var result = from e in employees
                     join d in departments
                     on e.DepartmentId equals d.DepartmentId
                     select new
                     {
                         e.Name,
                         d.DepartmentName
                     };
        foreach (var item in result)
        {
            Console.WriteLine($"{item.Name} - {item.DepartmentName}");
        }
    }
}