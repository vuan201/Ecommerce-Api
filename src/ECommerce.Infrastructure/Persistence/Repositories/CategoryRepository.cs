using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Slug == slug, ct);

    public async Task<IReadOnlyList<Category>> GetRootCategoriesAsync(CancellationToken ct = default) =>
        await _dbSet.Where(c => c.ParentCategoryId == null).OrderBy(c => c.DisplayOrder).ToListAsync(ct);

    public async Task<IReadOnlyList<Category>> GetWithSubCategoriesAsync(CancellationToken ct = default) =>
        await _dbSet
            .Include(c => c.SubCategories)
            .Include(c => c.ParentCategory)
            .Where(c => c.ParentCategoryId == null)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync(ct);

    public async Task<bool> SlugExistsAsync(string slug, Guid? excludeId = null, CancellationToken ct = default) =>
        await _dbSet.AnyAsync(c => c.Slug == slug && (excludeId == null || c.Id != excludeId), ct);
}
