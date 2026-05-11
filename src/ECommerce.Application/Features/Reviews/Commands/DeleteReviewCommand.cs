using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands;

public record DeleteReviewCommand(Guid ReviewId, Guid RequestingUserId, bool IsAdmin = false) : IRequest;
