using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands;

public record CreateCouponCommand(
    string Code,
    string? Description,
    DiscountType DiscountType,
    decimal DiscountValue,
    bool IsActive,
    decimal? MinimumOrderAmount,
    decimal? MaximumDiscountAmount,
    int? MaxUsageCount,
    DateTime? StartsAt,
    DateTime? ExpiresAt
) : IRequest<CouponDto>;
