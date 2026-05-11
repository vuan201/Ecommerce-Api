using AutoMapper;
using ECommerce.Application.Features.Coupons.DTOs;
using ECommerce.Domain.Entities.Promotions;

namespace ECommerce.Application.Features.Coupons.Mappings;

public class CouponMappingProfile : Profile
{
    public CouponMappingProfile()
    {
        CreateMap<Coupon, CouponDto>();
    }
}
