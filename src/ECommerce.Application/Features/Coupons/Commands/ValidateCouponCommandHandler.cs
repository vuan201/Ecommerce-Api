using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands;

public class ValidateCouponCommandHandler : IRequestHandler<ValidateCouponCommand, ValidateCouponResponse>
{
    private readonly IUnitOfWork _uow;

    public ValidateCouponCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ValidateCouponResponse> Handle(ValidateCouponCommand request, CancellationToken ct)
    {
        var coupon = await _uow.Coupons.GetByCodeAsync(request.Code.ToUpperInvariant(), ct);
        if (coupon is null)
            return new ValidateCouponResponse { IsValid = false, Message = "Coupon not found." };

        var orderTotal = new Money(request.OrderTotal, request.Currency);
        if (!coupon.IsValid(orderTotal))
            return new ValidateCouponResponse { IsValid = false, Message = "Coupon is not valid or has expired." };

        var discount = coupon.CalculateDiscount(orderTotal);
        return new ValidateCouponResponse
        {
            IsValid        = true,
            DiscountAmount = discount.Amount,
            Currency       = discount.Currency
        };
    }
}
