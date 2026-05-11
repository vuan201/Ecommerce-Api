using ECommerce.Application.Features.Users.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Users.Commands;

public record UpdateProfileCommand(
    Guid UserId,
    string? FirstName,
    string? LastName,
    DateTime? DateOfBirth,
    string? Bio
) : IRequest<UserProfileDto>;
