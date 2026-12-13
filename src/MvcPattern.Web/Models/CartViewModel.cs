namespace MvcPattern.Web.Models;

public sealed class CartViewModel
{
    public required Guid CartId { get; init; }
    public required IReadOnlyList<CartLineViewModel> Lines { get; init; }
    public required decimal Total { get; init; }
}

public sealed class CartLineViewModel
{
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal UnitPrice { get; init; }
    public required decimal LineTotal { get; init; }
    public required bool BulkDiscountApplied { get; init; }
}

public sealed class AddItemRequest
{
    public required string ProductName { get; init; }
    public required decimal UnitPrice { get; init; }
    public required int Quantity { get; init; }
}
