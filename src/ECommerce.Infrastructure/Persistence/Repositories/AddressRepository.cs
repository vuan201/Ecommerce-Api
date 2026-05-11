using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class AddressRepository : Repository<Address>, IAddressRepository
{
    public AddressRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Address>> GetByUserAsync(Guid userId, CancellationToken ct = default) =>
        await _dbSet.Where(a => a.UserId == userId).ToListAsync(ct);

    public async Task<Address?> GetDefaultAsync(Guid userId, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault, ct);
}
