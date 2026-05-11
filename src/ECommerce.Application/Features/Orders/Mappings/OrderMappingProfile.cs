using AutoMapper;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Entities.Orders;

namespace ECommerce.Application.Features.Orders.Mappings;

public class OrderMappingProfile : Profile
{
    public OrderMappingProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.BuyerName,      o => o.MapFrom(s => s.Buyer != null ? s.Buyer.UserName : string.Empty))
            .ForMember(d => d.SubTotal,       o => o.MapFrom(s => s.SubTotal.Amount))
            .ForMember(d => d.ShippingCost,   o => o.MapFrom(s => s.ShippingCost.Amount))
            .ForMember(d => d.DiscountAmount, o => o.MapFrom(s => s.DiscountAmount.Amount))
            .ForMember(d => d.Total,          o => o.MapFrom(s => s.Total.Amount))
            .ForMember(d => d.Currency,       o => o.MapFrom(s => s.Total.Currency));

        CreateMap<Order, OrderSummaryDto>()
            .ForMember(d => d.Total,     o => o.MapFrom(s => s.Total.Amount))
            .ForMember(d => d.Currency,  o => o.MapFrom(s => s.Total.Currency))
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Items.Sum(i => i.Quantity)));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.UnitPrice, o => o.MapFrom(s => s.UnitPrice.Amount))
            .ForMember(d => d.Currency,  o => o.MapFrom(s => s.UnitPrice.Currency))
            .ForMember(d => d.LineTotal, o => o.MapFrom(s => s.LineTotal.Amount));
    }
}
