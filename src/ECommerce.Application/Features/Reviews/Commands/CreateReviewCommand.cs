using ECommerce.Application.Features.Reviews.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands;

public record CreateReviewCommand(
    Guid ProductId,
    Guid UserId,
    int Rating,
    string? Title,
    string? Body
) : IRequest<ReviewDto>;
