using AutoMapper;
using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries;

public class GetCouponQueryHandler : IRequestHandler<GetCouponQuery, CouponDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GetCouponQueryHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CouponDto> Handle(GetCouponQuery request, CancellationToken ct)
    {
        var coupon = await _uow.Coupons.GetByCodeAsync(request.Code.ToUpperInvariant(), ct)
            ?? throw new NotFoundException("Coupon", request.Code);

        return _mapper.Map<CouponDto>(coupon);
    }
}
