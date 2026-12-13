using Microsoft.EntityFrameworkCore;
using MvcPattern.Domain;

namespace MvcPattern.Infrastructure;

public sealed class CartDbContext(DbContextOptions<CartDbContext> options) : DbContext(options)
{
    public DbSet<Cart> Carts => Set<Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(cart =>
        {
            cart.HasKey(c => c.Id);

            cart.OwnsMany(c => c.Items, items =>
            {
                items.WithOwner().HasForeignKey("CartId");
                items.HasKey(i => i.Id);
            });
        });
    }
}
