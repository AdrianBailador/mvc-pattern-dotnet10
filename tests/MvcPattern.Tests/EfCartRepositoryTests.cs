using Microsoft.EntityFrameworkCore;
using MvcPattern.Infrastructure;

namespace MvcPattern.Tests;

public class EfCartRepositoryTests
{
    [Fact]
    public async Task A_newly_created_carts_first_item_survives_a_reload()
    {
        // Regression test: GetOrCreateAsync used to save the brand-new, empty
        // cart immediately. That left it tracked as Unchanged, so when the first
        // item was added afterward, EF's change tracker misclassified the new
        // owned CartItem as Modified instead of Added and SaveChangesAsync threw
        // DbUpdateConcurrencyException ("entity does not exist in the store").
        // The fix: a brand-new cart is only ever tracked as Added, never saved
        // empty, so its first item is saved in the same insert.
        var options = new DbContextOptionsBuilder<CartDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var cartId = Guid.NewGuid();

        await using (var context = new CartDbContext(options))
        {
            var repository = new EfCartRepository(context);
            var cart = await repository.GetOrCreateAsync(cartId);
            cart.AddItem("Widget", unitPrice: 10m, quantity: 1);
            await repository.SaveAsync(cart);
        }

        await using var reloadedContext = new CartDbContext(options);
        var reloaded = await new EfCartRepository(reloadedContext).GetOrCreateAsync(cartId);

        var item = Assert.Single(reloaded.Items);
        Assert.Equal("Widget", item.ProductName);
    }
}
