using ECommerce.Domain.Entities.Promotions;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CouponRepository : Repository<Coupon>, ICouponRepository
{
    public CouponRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Coupon?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Code == code, ct);

    public async Task<bool> CodeExistsAsync(string code, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(c => c.Code == code, ct);
}
