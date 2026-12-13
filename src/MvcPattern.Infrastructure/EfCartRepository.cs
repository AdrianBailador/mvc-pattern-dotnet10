using Microsoft.EntityFrameworkCore;
using MvcPattern.Domain;

namespace MvcPattern.Infrastructure;

public sealed class EfCartRepository(CartDbContext context) : ICartRepository
{
    public async Task<Cart> GetOrCreateAsync(Guid cartId, CancellationToken ct = default)
    {
        var cart = await context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, ct);

        if (cart is not null)
            return cart;

        // Deliberately not saved here. A brand-new cart is only ever tracked as
        // Added, never persisted empty — see SaveAsync for why that matters.
        var created = new Cart(cartId);
        context.Carts.Add(created);
        return created;
    }

    public async Task SaveAsync(Cart cart, CancellationToken ct = default)
    {
        await context.SaveChangesAsync(ct);
    }
}
