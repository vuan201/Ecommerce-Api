using ECommerce.Application.Features.Admin.Users.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Admin.Users.Queries;

public class GetUserDetailQueryHandler : IRequestHandler<GetUserDetailQuery, UserDetailDto>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public GetUserDetailQueryHandler(IUnitOfWork uow, UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<UserDetailDto> Handle(GetUserDetailQuery request, CancellationToken ct)
    {
        var user = await _uow.Users.GetWithProfileForAdminAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        var roles = await _userManager.GetRolesAsync(user);

        return new UserDetailDto
        {
            Id             = user.Id,
            UserName       = user.UserName ?? string.Empty,
            Email          = user.Email ?? string.Empty,
            PhoneNumber    = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            IsDeleted      = user.IsDeleted,
            CreatedAt      = user.CreatedAt,
            Roles          = roles.ToList(),
            FirstName      = user.Profile?.FirstName,
            LastName       = user.Profile?.LastName,
            FullName       = user.Profile?.FullName,
            AvatarUrl      = user.Profile?.AvatarUrl,
            Bio            = user.Profile?.Bio,
            DateOfBirth    = user.Profile?.DateOfBirth
        };
    }
}
