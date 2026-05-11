using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken ct = default);
    Task<Order?> GetWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<(IReadOnlyList<Order> Items, int Total)> GetByBuyerAsync(Guid buyerId, int page, int pageSize, CancellationToken ct = default);
    Task<(IReadOnlyList<Order> Items, int Total)> GetAllPagedAsync(int page, int pageSize, OrderStatus? status = null, CancellationToken ct = default);
}
