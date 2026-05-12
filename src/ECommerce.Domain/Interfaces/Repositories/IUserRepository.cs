using ECommerce.Domain.Entities.Identity;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken ct = default);
    Task<ApplicationUser?> GetWithProfileAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByUserNameAsync(string userName, CancellationToken ct = default);

    // Admin-only: bypass soft-delete query filter
    Task<(IReadOnlyList<ApplicationUser> Users, int Total)> GetPagedAsync(
        int pageNumber, int pageSize, string? search, bool includeDeleted, CancellationToken ct = default);
    Task<ApplicationUser?> GetWithProfileForAdminAsync(Guid id, CancellationToken ct = default);
}
