using MvcPattern.Domain;

namespace MvcPattern.Tests;

public class CartTests
{
    [Fact]
    public void AddItem_merges_quantity_for_the_same_product()
    {
        var cart = new Cart(Guid.NewGuid());

        cart.AddItem("Widget", unitPrice: 10m, quantity: 2);
        cart.AddItem("widget", unitPrice: 10m, quantity: 3);

        var item = Assert.Single(cart.Items);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void LineTotal_has_no_discount_below_the_bulk_threshold()
    {
        var item = new CartItem(Guid.NewGuid(), "Widget", unitPrice: 10m, quantity: 4);

        Assert.False(item.HasBulkDiscount);
        Assert.Equal(40m, item.LineTotal());
    }

    [Fact]
    public void Exactly_five_items_gets_the_bulk_discount()
    {
        // Regression test: an early draft compared `Quantity > BulkDiscountThreshold`,
        // which denied the discount to the exact quantity (5) that should trigger it.
        var item = new CartItem(Guid.NewGuid(), "Widget", unitPrice: 10m, quantity: CartItem.BulkDiscountThreshold);

        Assert.True(item.HasBulkDiscount);
        Assert.Equal(42.5m, item.LineTotal());
    }

    [Fact]
    public void Total_sums_every_lines_discounted_total()
    {
        var cart = new Cart(Guid.NewGuid());
        cart.AddItem("Widget", unitPrice: 10m, quantity: 5);
        cart.AddItem("Gadget", unitPrice: 20m, quantity: 1);

        Assert.Equal(42.5m + 20m, cart.Total());
    }

    [Fact]
    public void AddItem_rejects_a_non_positive_quantity()
    {
        var cart = new Cart(Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() => cart.AddItem("Widget", unitPrice: 10m, quantity: 0));
    }
}
