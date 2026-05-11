using ECommerce.Domain.Entities.Reviews;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(ApplicationDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<Review> Items, int Total)> GetByProductAsync(Guid productId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _dbSet.Where(r => r.ProductId == productId)
            .Include(r => r.User).ThenInclude(u => u.Profile)
            .OrderByDescending(r => r.CreatedAt);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }

    public async Task<Review?> GetByUserAndProductAsync(Guid userId, Guid productId, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId, ct);

    public async Task<(double Average, int Count)> GetRatingStatsAsync(Guid productId, CancellationToken ct = default)
    {
        var reviews = await _dbSet.Where(r => r.ProductId == productId).ToListAsync(ct);
        if (!reviews.Any()) return (0, 0);
        return (reviews.Average(r => r.Rating), reviews.Count);
    }
}
