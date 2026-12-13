namespace OrderManagement.Models;

public class Order
{
    public int OrderID { get; init; }
    public string CustomerName { get; init; } = "";
    public string ProductName { get; init; } = "";
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal DiscountPercent { get; init; }
    public OrderStatus Status { get; internal set; } = OrderStatus.Pending;

    public decimal Subtotal =>
        decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);

    public decimal DiscountAmount { get; internal set; }

    public decimal FinalTotal => Subtotal - DiscountAmount;
}
