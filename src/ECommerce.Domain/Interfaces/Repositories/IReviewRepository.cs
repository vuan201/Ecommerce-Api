using ECommerce.Domain.Entities.Reviews;

namespace ECommerce.Domain.Interfaces.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<(IReadOnlyList<Review> Items, int Total)> GetByProductAsync(Guid productId, int page, int pageSize, CancellationToken ct = default);
    Task<Review?> GetByUserAndProductAsync(Guid userId, Guid productId, CancellationToken ct = default);
    Task<(double Average, int Count)> GetRatingStatsAsync(Guid productId, CancellationToken ct = default);
}
