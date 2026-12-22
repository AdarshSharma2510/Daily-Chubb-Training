namespace ConsoleApp2
{
    class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; }

        private int age;

        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                {
                    age = value;
                }
                else
                {
                    throw new ArgumentException("Age must be between 0 and 120.");
                }
            }
        }

        public int NumberOfDays { get; set; }
        public double ChargePerDay { get; set; }
        public Patient()
        {
            PatientId = 0;
            Name = "Unknown";
            Age = 0;
            NumberOfDays = 0;
            ChargePerDay = 0;
        }

        public Patient(int patientId, string name, int age, int numberOfDays, double chargePerDay)
        {
            PatientId = patientId;
            Name = name;
            Age = age;
            NumberOfDays = numberOfDays;
            ChargePerDay = chargePerDay;
        }

        public double CalculateBill()
        {
            return NumberOfDays * ChargePerDay;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Patient ID: {PatientId}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Number of Days: {NumberOfDays}");
            Console.WriteLine($"Charge Per Day: {ChargePerDay}");
            Console.WriteLine($"Total Hospital Bill: {CalculateBill()}");
            Console.WriteLine("--------------------------------");
        }
    }
}