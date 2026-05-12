using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Admin.Users.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Admin.Users.Queries;

public record GetUsersQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    bool IncludeDeleted = false) : IRequest<PagedResult<UserListDto>>;
