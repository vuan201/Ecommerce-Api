using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, ct);

    public async Task<Order?> GetWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _dbSet
            .Include(o => o.Buyer)
            .Include(o => o.ShippingAddress)
            .Include(o => o.Items)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<(IReadOnlyList<Order> Items, int Total)> GetByBuyerAsync(Guid buyerId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbSet.Where(o => o.BuyerId == buyerId).OrderByDescending(o => o.CreatedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Include(o => o.Items).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<(IReadOnlyList<Order> Items, int Total)> GetAllPagedAsync(int page, int pageSize, OrderStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbSet.AsQueryable();
        if (status.HasValue)
            query = query.Where(o => o.Status == status);
        query = query.OrderByDescending(o => o.CreatedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Include(o => o.Items).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }
}
