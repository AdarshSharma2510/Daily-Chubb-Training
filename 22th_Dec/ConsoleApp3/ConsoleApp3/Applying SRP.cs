class SalaryService
{
    public void calculateSalary()
    {
        Console.WriteLine("Calculating Salary");
    }
}

class EmployeeRepository
{
    public void save()
    {
        Console.WriteLine("Saving Employee to Database");
    }
}

class EmailService
{
    public void SendEmail()
    {
        Console.WriteLine("Sending Email.");
    }
}

// Avoiding a single class having multiple responsibilites. 
// A single class should have only one responsibilty. 
