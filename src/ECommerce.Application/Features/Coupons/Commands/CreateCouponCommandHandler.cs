using AutoMapper;
using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Domain.Entities.Promotions;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands;

public class CreateCouponCommandHandler : IRequestHandler<CreateCouponCommand, CouponDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateCouponCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CouponDto> Handle(CreateCouponCommand request, CancellationToken ct)
    {
        if (await _uow.Coupons.CodeExistsAsync(request.Code.ToUpperInvariant(), ct))
            throw new BusinessRuleViolationException("DuplicateCouponCode", $"Coupon code '{request.Code}' already exists.");

        var coupon = Coupon.Create(
            request.Code, request.DiscountType, request.DiscountValue,
            request.IsActive, request.MinimumOrderAmount,
            request.MaximumDiscountAmount, request.MaxUsageCount,
            request.StartsAt, request.ExpiresAt, request.Description);

        await _uow.Coupons.AddAsync(coupon, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<CouponDto>(coupon);
    }
}
