using ECommerce.Application.Features.Admin.Users.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Admin.Users.Queries;

public record GetUserDetailQuery(Guid UserId) : IRequest<UserDetailDto>;
