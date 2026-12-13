using OrderManagement.Models;

namespace OrderManagement.Services;

public class OrderService
{
    private readonly OrderStore store = new();
    private readonly IDiscountCalculator discountCalculator;

    public OrderService(IDiscountCalculator? discountCalculator = null)
    {
        this.discountCalculator = discountCalculator ?? new PercentageDiscountCalculator();
    }

    public Order CreateOrder(
        string customerName, string productName, int quantity, decimal unitPrice, decimal discountPercent = 0m)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(productName);
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(unitPrice);

        Order newOrder = new()
        {
            OrderID = store.NextOrderId,
            CustomerName = customerName.Trim(),
            ProductName = productName.Trim(),
            Quantity = quantity,
            UnitPrice = unitPrice,
            DiscountPercent = discountPercent
        };

        decimal subtotal = newOrder.Subtotal;
        decimal discountAmount = discountCalculator.CalculateDiscount(subtotal, discountPercent);
        if (discountAmount < 0m || discountAmount > subtotal)
        {
            throw new InvalidOperationException(
                "Discount amount must be between zero and the order subtotal.");
        }

        newOrder.DiscountAmount = decimal.Round(discountAmount, 2, MidpointRounding.AwayFromZero);
        store.Add(newOrder);
        return newOrder;
    }

    public IReadOnlyList<Order> GetAllOrders() => store.GetAllOrders();

    public Order? FindOrderById(int orderId)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(orderId, 1);
        return store.FindOrderById(orderId);
    }

    public Order ChangeOrderStatus(int orderId, OrderStatus newStatus)
    {
        Order order = FindOrderById(orderId)
            ?? throw new KeyNotFoundException($"Order {orderId} not found.");

        if (order.Status != OrderStatus.Pending ||
            (newStatus != OrderStatus.Completed && newStatus != OrderStatus.Cancelled))
        {
            throw new InvalidOperationException(
                $"Cannot change order {order.OrderID} from {order.Status} to {newStatus}.");
        }

        order.Status = newStatus;
        return order;
    }
}
