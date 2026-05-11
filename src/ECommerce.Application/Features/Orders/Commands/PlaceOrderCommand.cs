using ECommerce.Application.Features.Orders.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public record PlaceOrderCommand(
    Guid BuyerId,
    Guid ShippingAddressId,
    string? CouponCode,
    string? Notes
) : IRequest<OrderDto>;
