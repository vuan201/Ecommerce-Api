using ECommerce.Application.Features.Coupons.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Queries;

public record GetCouponQuery(string Code) : IRequest<CouponDto>;
