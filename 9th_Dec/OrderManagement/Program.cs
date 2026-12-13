using OrderManagement.Models;
using OrderManagement.Services;

OrderService orderService = new();

while (true)
{
    Console.WriteLine("\nOrder Management");
    Console.WriteLine("1. Create an order");
    Console.WriteLine("2. Display all orders");
    Console.WriteLine("3. Search for an order by ID");
    Console.WriteLine("4. Cancel an order");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Complete an order");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();
    if (choice is null || choice.Trim() == "5")
    {
        Console.WriteLine("Goodbye!");
        return;
    }

    switch (choice.Trim())
    {
        case "1":
            string? customerName = ReadRequiredText("Customer name: ");
            if (customerName is null) return;

            string? productName = ReadRequiredText("Product name: ");
            if (productName is null) return;

            int? quantity = ReadPositiveInteger("Quantity: ");
            if (quantity is null) return;

            decimal? unitPrice = ReadPositivePrice();
            if (unitPrice is null) return;

            decimal? discountPercent = ReadDiscountPercent();
            if (discountPercent is null) return;

            try
            {
                Order newOrder = orderService.CreateOrder(
                    customerName, productName, quantity.Value, unitPrice.Value, discountPercent.Value);
                Console.WriteLine($"Order created successfully. Order ID: {newOrder.OrderID}");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Order total is too large. The order was not created.");
            }
            break;

        case "2":
            IReadOnlyList<Order> orders = orderService.GetAllOrders();
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                break;
            }

            foreach (Order order in orders)
            {
                DisplayOrder(order);
            }
            break;

        case "3":
        case "4":
        case "6":
            int? orderId = ReadPositiveInteger("Order ID: ");
            if (orderId is null) return;

            if (choice.Trim() == "3")
            {
                Order? matchingOrder = orderService.FindOrderById(orderId.Value);
                if (matchingOrder is null)
                {
                    Console.WriteLine($"Order {orderId} not found.");
                }
                else
                {
                    DisplayOrder(matchingOrder);
                }
            }
            else
            {
                try
                {
                    Order updatedOrder = orderService.ChangeOrderStatus(orderId.Value,
                        choice.Trim() == "4" ? OrderStatus.Cancelled : OrderStatus.Completed);
                    Console.WriteLine(
                        $"Order {updatedOrder.OrderID} {updatedOrder.Status.ToString().ToLowerInvariant()} successfully.");
                }
                catch (KeyNotFoundException exception)
                {
                    Console.WriteLine(exception.Message);
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
            break;

        default:
            Console.WriteLine("Invalid option. Choose a number from 1 to 6.");
            break;
    }
}

static string? ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (!string.IsNullOrWhiteSpace(input)) return input.Trim();

        Console.WriteLine("A value is required.");
    }
}

static int? ReadPositiveInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (int.TryParse(input, out int value) && value > 0) return value;

        Console.WriteLine("Enter a positive whole number.");
    }
}

static decimal? ReadPositivePrice()
{
    while (true)
    {
        Console.Write("Unit price: ");
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (decimal.TryParse(input, out decimal value) && value > 0) return value;

        Console.WriteLine("Enter a positive price.");
    }
}

static decimal? ReadDiscountPercent()
{
    while (true)
    {
        Console.Write("Discount percentage (0-100, blank for none): ");
        string? input = Console.ReadLine();
        if (input is null) return null;
        if (string.IsNullOrWhiteSpace(input)) return 0m;
        if (decimal.TryParse(input, out decimal value) && value >= 0m && value <= 100m)
        {
            return value;
        }

        Console.WriteLine("Enter a discount percentage from 0 to 100.");
    }
}

static void DisplayOrder(Order order)
{
    Console.WriteLine(
        $"Order ID: {order.OrderID} | Customer: {order.CustomerName} | " +
        $"Product: {order.ProductName} | Quantity: {order.Quantity} | " +
        $"Unit price: {order.UnitPrice:F2} | Status: {order.Status} | " +
        $"Discount: {order.DiscountPercent}% | Subtotal: {order.Subtotal:F2} | " +
        $"Discount amount: {order.DiscountAmount:F2} | Final total: {order.FinalTotal:F2}");
}
