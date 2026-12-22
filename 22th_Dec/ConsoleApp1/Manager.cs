using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Manager : Employeee
    {
        public int TeamSize { get; set; } = 0;

        public void ManageTeam()
        {
            Console.WriteLine($"{Name} is managing a team of {TeamSize} developers.");
        }
    }
}