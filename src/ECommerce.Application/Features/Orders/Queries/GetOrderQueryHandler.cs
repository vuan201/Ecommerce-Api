using AutoMapper;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetOrderQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<OrderDto> Handle(GetOrderQuery request, CancellationToken ct)
    {
        var order = await _uow.Orders.GetWithDetailsAsync(request.OrderId, ct)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        if (!request.IsAdmin && order.BuyerId != request.RequestingUserId)
            throw new ForbiddenAccessException();

        return _mapper.Map<OrderDto>(order);
    }
}
