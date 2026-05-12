using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Admin.Users.Commands;

public class BanUserCommandHandler : IRequestHandler<BanUserCommand>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public BanUserCommandHandler(UserManager<ApplicationUser> userManager)
        => _userManager = userManager;

    public async Task Handle(BanUserCommand request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        if (user.IsDeleted)
            return;

        user.SoftDelete();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new BusinessRuleViolationException(
                "BanUser", string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
