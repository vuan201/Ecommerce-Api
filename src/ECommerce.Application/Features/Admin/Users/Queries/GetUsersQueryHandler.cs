using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Admin.Users.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Admin.Users.Queries;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PagedResult<UserListDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public GetUsersQueryHandler(IUnitOfWork uow, UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<PagedResult<UserListDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var (users, total) = await _uow.Users.GetPagedAsync(
            request.PageNumber, request.PageSize, request.Search, request.IncludeDeleted, ct);

        var dtos = new List<UserListDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            dtos.Add(new UserListDto
            {
                Id        = user.Id,
                UserName  = user.UserName ?? string.Empty,
                Email     = user.Email ?? string.Empty,
                IsDeleted = user.IsDeleted,
                CreatedAt = user.CreatedAt,
                Roles     = roles.ToList()
            });
        }

        return PagedResult<UserListDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
