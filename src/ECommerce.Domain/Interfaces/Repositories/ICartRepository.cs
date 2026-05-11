using ECommerce.Domain.Entities.Cart;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetCartAsync(Guid userId, CancellationToken ct = default);
    Task SaveCartAsync(Cart cart, CancellationToken ct = default);
    Task DeleteCartAsync(Guid userId, CancellationToken ct = default);
    Task<bool> CartExistsAsync(Guid userId, CancellationToken ct = default);
}
