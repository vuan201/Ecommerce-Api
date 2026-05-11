using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public record GetOrderQuery(Guid OrderId, Guid RequestingUserId, bool IsAdmin = false) : IRequest<OrderDto>;
