using ECommerce.Application.Features.Coupons.Commands;
using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Application.Features.Coupons.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class CouponsController : BaseApiController
{
    [HttpPost("validate")]
    [Authorize]
    public async Task<IActionResult> ValidateCoupon([FromBody] ValidateCouponRequest request, CancellationToken ct)
    {
        var command = new ValidateCouponCommand(request.Code, request.OrderTotal, request.Currency);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponRequest request, CancellationToken ct)
    {
        var command = new CreateCouponCommand(
            request.Code,
            request.Description,
            request.DiscountType,
            request.DiscountValue,
            request.IsActive,
            request.MinimumOrderAmount,
            request.MaximumDiscountAmount,
            request.MaxUsageCount,
            request.StartsAt,
            request.ExpiresAt);
        var result = await Sender.Send(command, ct);
        return OkResult(result, "Coupon created.");
    }

    [HttpGet("{code}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetCoupon(string code, CancellationToken ct)
    {
        var result = await Sender.Send(new GetCouponQuery(code), ct);
        return OkResult(result);
    }
}
