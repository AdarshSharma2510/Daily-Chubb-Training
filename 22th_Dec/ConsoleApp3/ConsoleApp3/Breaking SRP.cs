class Employee // Breaking SRP Principle
{
    public void CalculateSalary()
    { 
        Console.WriteLine("Calculating salary");
    }

    public void SaveToDatabase() 
    {
        Console.WriteLine("Saving employee to database"); 
    }

    public void SendEmail()
    {
        Console.WriteLine("Sending email");
    }

}