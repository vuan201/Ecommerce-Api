using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface ISellerApplicationRepository
{
    Task<SellerApplication?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SellerApplication?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<(IReadOnlyList<SellerApplication> Items, int Total)> GetPagedAsync(
        int pageNumber, int pageSize, SellerApplicationStatus? status, CancellationToken ct = default);
    Task AddAsync(SellerApplication application, CancellationToken ct = default);
}
