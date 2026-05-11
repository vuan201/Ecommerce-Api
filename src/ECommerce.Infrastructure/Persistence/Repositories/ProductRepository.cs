using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Product?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(p => p.Slug == slug, ct);

    public async Task<Product?> GetWithDetailsAsync(Guid id, CancellationToken ct = default) =>
        await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Seller)
            .Include(p => p.Images)
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default) =>
        await _dbSet.Where(p => p.CategoryId == categoryId).ToListAsync(ct);

    public async Task<IReadOnlyList<Product>> GetBySellerAsync(Guid sellerId, CancellationToken ct = default) =>
        await _dbSet.Where(p => p.SellerId == sellerId).ToListAsync(ct);

    public async Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(p => p.Slug == slug && (excludeId == null || p.Id != excludeId), ct);

    public async Task<(IReadOnlyList<Product> Items, int Total)> SearchAsync(ProductSearchParams sp, CancellationToken ct = default)
    {
        var query = _dbSet
            .Include(p => p.Category)
            .Include(p => p.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(sp.SearchTerm))
            query = query.Where(p => p.Name.Contains(sp.SearchTerm) || p.Description.Contains(sp.SearchTerm));

        if (sp.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == sp.CategoryId);

        if (sp.MinPrice.HasValue)
            query = query.Where(p => p.BasePrice.Amount >= sp.MinPrice.Value);

        if (sp.MaxPrice.HasValue)
            query = query.Where(p => p.BasePrice.Amount <= sp.MaxPrice.Value);

        if (sp.MinRating.HasValue)
            query = query.Where(p => p.AverageRating >= sp.MinRating.Value);

        if (sp.InStockOnly == true)
            query = query.Where(p => p.StockQuantity > 0);

        if (sp.SellerId.HasValue)
            query = query.Where(p => p.SellerId == sp.SellerId);

        query = sp.SortBy?.ToLowerInvariant() switch
        {
            "price"  => sp.Descending ? query.OrderByDescending(p => p.BasePrice.Amount) : query.OrderBy(p => p.BasePrice.Amount),
            "rating" => sp.Descending ? query.OrderByDescending(p => p.AverageRating)    : query.OrderBy(p => p.AverageRating),
            "name"   => sp.Descending ? query.OrderByDescending(p => p.Name)             : query.OrderBy(p => p.Name),
            _        => sp.Descending ? query.OrderByDescending(p => p.CreatedAt)        : query.OrderBy(p => p.CreatedAt)
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((sp.PageNumber - 1) * sp.PageSize)
            .Take(sp.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }
}
