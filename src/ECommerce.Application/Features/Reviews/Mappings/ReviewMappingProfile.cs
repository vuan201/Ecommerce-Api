using AutoMapper;
using ECommerce.Application.Features.Reviews.DTOs;
using ECommerce.Domain.Entities.Reviews;

namespace ECommerce.Application.Features.Reviews.Mappings;

public class ReviewMappingProfile : Profile
{
    public ReviewMappingProfile()
    {
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.UserName,      o => o.MapFrom(s => s.User != null ? s.User.UserName : string.Empty))
            .ForMember(d => d.UserAvatarUrl, o => o.MapFrom(s => s.User != null && s.User.Profile != null ? s.User.Profile.AvatarUrl : null));
    }
}
