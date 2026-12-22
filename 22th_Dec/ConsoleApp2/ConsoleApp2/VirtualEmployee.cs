class Employee
{
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }
}

class Developer : Employee
{
    public override void Work()
    {
        Console.WriteLine("Developer has overridden and developing");
    }
}

class Manager : Employee
{
    public override void Work()
    {
        Console.WriteLine("Manager has overridden and managing");
    }
}

class Tester : Employee
{
    public override void Work()
    {
        Console.WriteLine("Tester has overridden and testing");
    }
}