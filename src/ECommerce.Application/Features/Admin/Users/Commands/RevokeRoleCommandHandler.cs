using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Admin.Users.Commands;

public class RevokeRoleCommandHandler : IRequestHandler<RevokeRoleCommand>
{
    private static readonly HashSet<string> ValidRoles =
        [UserRole.Admin, UserRole.Seller, UserRole.Customer];

    private readonly UserManager<ApplicationUser> _userManager;

    public RevokeRoleCommandHandler(UserManager<ApplicationUser> userManager)
        => _userManager = userManager;

    public async Task Handle(RevokeRoleCommand request, CancellationToken ct)
    {
        if (!ValidRoles.Contains(request.Role))
            throw new BusinessRuleViolationException("InvalidRole", $"Role '{request.Role}' does not exist.");

        var user = await _userManager.FindByIdAsync(request.UserId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        if (!await _userManager.IsInRoleAsync(user, request.Role))
            return;

        var result = await _userManager.RemoveFromRoleAsync(user, request.Role);
        if (!result.Succeeded)
            throw new BusinessRuleViolationException(
                "RevokeRole", string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
