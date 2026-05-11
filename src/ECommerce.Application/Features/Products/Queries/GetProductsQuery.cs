using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public record GetProductsQuery(
    string? SearchTerm = null,
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    double? MinRating = null,
    bool? InStockOnly = null,
    Guid? SellerId = null,
    string? SortBy = null,
    bool Descending = false,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<ProductListDto>>;
