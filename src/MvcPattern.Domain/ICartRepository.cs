namespace MvcPattern.Domain;

public interface ICartRepository
{
    Task<Cart> GetOrCreateAsync(Guid cartId, CancellationToken ct = default);
    Task SaveAsync(Cart cart, CancellationToken ct = default);
}
