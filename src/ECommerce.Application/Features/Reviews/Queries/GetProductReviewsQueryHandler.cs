using AutoMapper;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Reviews.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries;

public class GetProductReviewsQueryHandler : IRequestHandler<GetProductReviewsQuery, PagedResult<ReviewDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetProductReviewsQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PagedResult<ReviewDto>> Handle(GetProductReviewsQuery request, CancellationToken ct)
    {
        var (items, total) = await _uow.Reviews.GetByProductAsync(request.ProductId, request.PageNumber, request.PageSize, ct);
        var dtos = _mapper.Map<IReadOnlyList<ReviewDto>>(items);
        return PagedResult<ReviewDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
