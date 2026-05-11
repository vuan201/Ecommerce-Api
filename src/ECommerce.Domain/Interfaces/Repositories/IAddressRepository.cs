using ECommerce.Domain.Entities.Identity;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface IAddressRepository : IRepository<Address>
{
    Task<IReadOnlyList<Address>> GetByUserAsync(Guid userId, CancellationToken ct = default);
    Task<Address?> GetDefaultAsync(Guid userId, CancellationToken ct = default);
}
