using AutoMapper;
using ECommerce.Application.Features.Reviews.DTOs;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Reviews;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Commands;

public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, ReviewDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateReviewCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ReviewDto> Handle(CreateReviewCommand request, CancellationToken ct)
    {
        if (!await _uow.Products.ExistsAsync(request.ProductId, ct))
            throw new NotFoundException(nameof(Product), request.ProductId);

        var existing = await _uow.Reviews.GetByUserAndProductAsync(request.UserId, request.ProductId, ct);
        if (existing is not null)
            throw new BusinessRuleViolationException("DuplicateReview", "You have already reviewed this product.");

        var review = Review.Create(request.ProductId, request.UserId, request.Rating, request.Title, request.Body);
        await _uow.Reviews.AddAsync(review, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<ReviewDto>(review);
    }
}
