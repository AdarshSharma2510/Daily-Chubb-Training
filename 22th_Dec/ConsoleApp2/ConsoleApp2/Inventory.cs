namespace ConsoleApp2
{
    class Inventory
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }

        // Private field
        private int availableQuantity;

        // Read-only property (outside class)
        public int AvailableQuantity
        {
            get { return availableQuantity; }
        }

        // Parameterized constructor
        public Inventory(int itemId, string itemName, int quantity)
        {
            ItemId = itemId;
            ItemName = itemName;

            if (quantity < 0)
                throw new ArgumentException("Initial stock cannot be negative.");

            availableQuantity = quantity;
        }

        // Add stock
        public void AddStock(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Invalid quantity. Enter a positive number.");
                return;
            }

            availableQuantity += quantity;
            Console.WriteLine($"{quantity} items added successfully.");
        }

        // Remove stock
        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Invalid quantity. Enter a positive number.");
                return;
            }

            if (quantity > availableQuantity)
            {
                Console.WriteLine("Insufficient stock! Cannot remove items.");
                return;
            }

            availableQuantity -= quantity;
            Console.WriteLine($"{quantity} items removed successfully.");
        }

        // Display inventory
        public void DisplayStock()
        {
            Console.WriteLine("\n--- Inventory Details ---");
            Console.WriteLine($"Item ID: {ItemId}");
            Console.WriteLine($"Item Name: {ItemName}");
            Console.WriteLine($"Available Quantity: {AvailableQuantity}");
        }
    }
}