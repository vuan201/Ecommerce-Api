using AutoMapper;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities.Catalog;

namespace ECommerce.Application.Features.Products.Mappings;

public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.Price,        o => o.MapFrom(s => s.BasePrice.Amount))
            .ForMember(d => d.Currency,     o => o.MapFrom(s => s.BasePrice.Currency))
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.SellerName,   o => o.MapFrom(s => s.Seller != null ? s.Seller.UserName : string.Empty));

        CreateMap<Product, ProductListDto>()
            .ForMember(d => d.Price,          o => o.MapFrom(s => s.BasePrice.Amount))
            .ForMember(d => d.Currency,       o => o.MapFrom(s => s.BasePrice.Currency))
            .ForMember(d => d.CategoryName,   o => o.MapFrom(s => s.Category != null ? s.Category.Name : string.Empty))
            .ForMember(d => d.PrimaryImageUrl,o => o.MapFrom(s => s.Images.FirstOrDefault(i => i.IsPrimary) != null
                ? s.Images.First(i => i.IsPrimary).Url : s.Images.FirstOrDefault() != null
                ? s.Images.First().Url : null));

        CreateMap<ProductImage, ProductImageDto>();
        CreateMap<ProductVariant, ProductVariantDto>()
            .ForMember(d => d.Price, o => o.MapFrom(s => s.Price.Amount));
    }
}
