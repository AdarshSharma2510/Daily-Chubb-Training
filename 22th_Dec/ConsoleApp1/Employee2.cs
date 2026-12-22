using System;

public class Employee2
{
	public string Name { get; set; }

	public Employee2(string name)
	{
		Name = name;
		Console.WriteLine("Employee Constructor " + Name);
	}
}
