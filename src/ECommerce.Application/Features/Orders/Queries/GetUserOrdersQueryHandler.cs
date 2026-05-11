using AutoMapper;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Orders.Queries;

public class GetUserOrdersQueryHandler : IRequestHandler<GetUserOrdersQuery, PagedResult<OrderSummaryDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetUserOrdersQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PagedResult<OrderSummaryDto>> Handle(GetUserOrdersQuery request, CancellationToken ct)
    {
        var (items, total) = await _uow.Orders.GetByBuyerAsync(request.UserId, request.PageNumber, request.PageSize, ct);
        var dtos = _mapper.Map<IReadOnlyList<OrderSummaryDto>>(items);
        return PagedResult<OrderSummaryDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
