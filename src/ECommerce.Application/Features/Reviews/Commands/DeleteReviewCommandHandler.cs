using ECommerce.Domain.Entities.Reviews;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands;

public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand>
{
    private readonly IUnitOfWork _uow;

    public DeleteReviewCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(DeleteReviewCommand request, CancellationToken ct)
    {
        var review = await _uow.Reviews.GetByIdAsync(request.ReviewId, ct)
            ?? throw new NotFoundException(nameof(Review), request.ReviewId);

        if (!request.IsAdmin && review.UserId != request.RequestingUserId)
            throw new ForbiddenAccessException();

        _uow.Reviews.Remove(review);
        await _uow.SaveChangesAsync(ct);
    }
}
