using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class SellerApplicationRepository : ISellerApplicationRepository
{
    private readonly ApplicationDbContext _context;

    public SellerApplicationRepository(ApplicationDbContext context) => _context = context;

    public async Task<SellerApplication?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.SellerApplications
            .Include(s => s.Applicant)
            .Include(s => s.ReviewedBy)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<SellerApplication?> GetByUserIdAsync(Guid userId, CancellationToken ct = default) =>
        await _context.SellerApplications
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public async Task<(IReadOnlyList<SellerApplication> Items, int Total)> GetPagedAsync(
        int pageNumber, int pageSize, SellerApplicationStatus? status, CancellationToken ct = default)
    {
        var query = _context.SellerApplications
            .Include(s => s.Applicant)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(s => s.Status == status.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(SellerApplication application, CancellationToken ct = default) =>
        await _context.SellerApplications.AddAsync(application, ct);
}
