namespace MvcPattern.Domain;

public sealed class CartItem
{
    public const int BulkDiscountThreshold = 5;
    public const decimal BulkDiscountPercentage = 0.15m;

    public Guid Id { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }

    private CartItem()
    {
    }

    public CartItem(Guid id, string productName, decimal unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.", nameof(productName));

        if (unitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot be negative.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least 1.");

        Id = id;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public bool HasBulkDiscount => Quantity >= BulkDiscountThreshold;

    public decimal LineTotal()
    {
        var subtotal = UnitPrice * Quantity;

        return HasBulkDiscount
            ? subtotal * (1 - BulkDiscountPercentage)
            : subtotal;
    }
}
