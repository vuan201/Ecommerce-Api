using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context) => _context = context;

    public async Task<ApplicationUser?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Users.FindAsync([id], ct);

    public async Task<ApplicationUser?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<ApplicationUser?> GetByUserNameAsync(string userName, CancellationToken ct = default) =>
        await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName, ct);

    public async Task<ApplicationUser?> GetWithProfileAsync(Guid id, CancellationToken ct = default) =>
        await _context.Users.Include(u => u.Profile).FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        await _context.Users.AnyAsync(u => u.Email == email, ct);

    public async Task<bool> ExistsByUserNameAsync(string userName, CancellationToken ct = default) =>
        await _context.Users.AnyAsync(u => u.UserName == userName, ct);
}
