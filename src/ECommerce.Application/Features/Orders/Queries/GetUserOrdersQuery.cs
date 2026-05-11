using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public record GetUserOrdersQuery(Guid UserId, int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<OrderSummaryDto>>;
