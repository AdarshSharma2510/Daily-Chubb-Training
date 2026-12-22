using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Developer : Employeee
    {
        public Developer(string name) : base(name)
        {
            Console.WriteLine("Developer Constructor " + Name);
        }

        public string ProgrammingLanguage { get; set; } = "";

        public void WriteCode()
        {
            Console.WriteLine($"{Name} is writing code in {ProgrammingLanguage}");
        }
    }
}