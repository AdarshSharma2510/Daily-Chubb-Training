namespace OrderManagement.Services;

public class PercentageDiscountCalculator : IDiscountCalculator
{
    public decimal CalculateDiscount(decimal subtotal, decimal discountPercent)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(subtotal);
        ArgumentOutOfRangeException.ThrowIfNegative(discountPercent);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discountPercent, 100m);

        return (subtotal / 100m) * discountPercent;
    }
}
