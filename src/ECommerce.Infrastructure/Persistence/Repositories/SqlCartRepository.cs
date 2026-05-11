using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class SqlCartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public SqlCartRepository(ApplicationDbContext context) => _context = context;

    public Task<CartAggregate?> GetCartAsync(Guid userId, CancellationToken ct = default) =>
        _context.Carts.Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId, ct);

    public async Task SaveCartAsync(CartAggregate cart, CancellationToken ct = default)
    {
        if (_context.Entry(cart).State == EntityState.Detached)
            _context.Carts.Add(cart);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteCartAsync(Guid userId, CancellationToken ct = default)
    {
        var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId, ct);
        if (cart is not null)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync(ct);
        }
    }

    public Task<bool> CartExistsAsync(Guid userId, CancellationToken ct = default) =>
        _context.Carts.AnyAsync(c => c.UserId == userId, ct);
}
