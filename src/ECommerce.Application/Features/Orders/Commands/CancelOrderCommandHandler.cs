using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Commands;

public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
{
    private readonly IUnitOfWork _uow;

    public CancelOrderCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await _uow.Orders.GetByIdAsync(request.OrderId, ct)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        if (!request.IsAdmin && order.BuyerId != request.RequestingUserId)
            throw new ForbiddenAccessException();

        order.Cancel(request.Reason);
        await _uow.SaveChangesAsync(ct);
    }
}
