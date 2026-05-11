using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public record CancelOrderCommand(Guid OrderId, Guid RequestingUserId, string Reason, bool IsAdmin = false) : IRequest;
