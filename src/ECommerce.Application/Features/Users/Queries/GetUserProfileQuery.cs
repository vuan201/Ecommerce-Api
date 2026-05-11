using ECommerce.Application.Features.Users.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Users.Queries;

public record GetUserProfileQuery(Guid UserId) : IRequest<UserProfileDto>;
