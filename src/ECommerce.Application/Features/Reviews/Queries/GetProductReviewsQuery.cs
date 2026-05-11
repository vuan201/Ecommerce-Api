using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Reviews.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Reviews.Queries;

public record GetProductReviewsQuery(Guid ProductId, int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<ReviewDto>>;
