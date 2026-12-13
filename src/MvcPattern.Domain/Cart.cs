namespace MvcPattern.Domain;

public sealed class Cart
{
    private readonly List<CartItem> _items = [];

    public Guid Id { get; private set; }
    public IReadOnlyList<CartItem> Items => _items;

    private Cart()
    {
    }

    public Cart(Guid id)
    {
        Id = id;
    }

    public void AddItem(string productName, decimal unitPrice, int quantity)
    {
        var existing = _items.Find(item =>
            item.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase));

        if (existing is not null)
            _items.Remove(existing);

        var mergedQuantity = quantity + (existing?.Quantity ?? 0);

        _items.Add(new CartItem(Guid.NewGuid(), productName, unitPrice, mergedQuantity));
    }

    public decimal Total() => _items.Sum(item => item.LineTotal());
}
