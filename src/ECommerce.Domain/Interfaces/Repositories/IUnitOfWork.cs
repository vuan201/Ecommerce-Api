namespace ECommerce.Domain.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IProductRepository Products { get; }
    ISellerApplicationRepository SellerApplications { get; }
    ICategoryRepository Categories { get; }
    IOrderRepository Orders { get; }
    IReviewRepository Reviews { get; }
    ICouponRepository Coupons { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IAddressRepository Addresses { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
