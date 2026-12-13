namespace OrderManagement.Services;

public interface IDiscountCalculator
{
    /// <summary>Returns the discount amount before monetary rounding.</summary>
    decimal CalculateDiscount(decimal subtotal, decimal discountPercent);
}
