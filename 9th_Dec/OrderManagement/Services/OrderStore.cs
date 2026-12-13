using OrderManagement.Models;

namespace OrderManagement.Services;

internal sealed class OrderStore
{
    private readonly List<Order> orders = new();

    public int NextOrderId { get; private set; } = 1;

    public void Add(Order order)
    {
        if (orders.Exists(existingOrder => existingOrder.OrderID == order.OrderID))
        {
            throw new InvalidOperationException(
                $"Order {order.OrderID} already exists. Duplicate order IDs are not allowed.");
        }

        orders.Add(order);
        NextOrderId++;
    }

    public IReadOnlyList<Order> GetAllOrders() => orders.AsReadOnly();

    public Order? FindOrderById(int orderId) =>
        orders.Find(order => order.OrderID == orderId);
}
