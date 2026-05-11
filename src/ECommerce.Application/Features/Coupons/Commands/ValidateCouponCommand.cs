using ECommerce.Application.Features.Coupons.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Coupons.Commands;

public record ValidateCouponCommand(string Code, decimal OrderTotal, string Currency) : IRequest<ValidateCouponResponse>;
