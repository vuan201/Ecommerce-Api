using AutoMapper;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductListDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetProductsQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductListDto>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var searchParams = new ProductSearchParams
        {
            SearchTerm = request.SearchTerm,
            CategoryId = request.CategoryId,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            MinRating = request.MinRating,
            InStockOnly = request.InStockOnly,
            SellerId = request.SellerId,
            SortBy = request.SortBy,
            Descending = request.Descending,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        var (items, total) = await _uow.Products.SearchAsync(searchParams, ct);
        var dtos = _mapper.Map<IReadOnlyList<ProductListDto>>(items);
        return PagedResult<ProductListDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
