using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUserRepository? _users;
    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private IOrderRepository? _orders;
    private IReviewRepository? _reviews;
    private ICouponRepository? _coupons;
    private IRefreshTokenRepository? _refreshTokens;
    private IAddressRepository? _addresses;
    private ISellerApplicationRepository? _sellerApplications;

    public UnitOfWork(ApplicationDbContext context) => _context = context;

    public IUserRepository Users         => _users         ??= new UserRepository(_context);
    public IProductRepository Products   => _products      ??= new ProductRepository(_context);
    public ICategoryRepository Categories => _categories   ??= new CategoryRepository(_context);
    public IOrderRepository Orders       => _orders        ??= new OrderRepository(_context);
    public IReviewRepository Reviews     => _reviews       ??= new ReviewRepository(_context);
    public ICouponRepository Coupons     => _coupons       ??= new CouponRepository(_context);
    public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
    public IAddressRepository Addresses  => _addresses     ??= new AddressRepository(_context);
    public ISellerApplicationRepository SellerApplications => _sellerApplications ??= new SellerApplicationRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _transaction = await _context.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
            await _transaction.CommitAsync(ct);
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction is not null)
            await _transaction.RollbackAsync(ct);
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
