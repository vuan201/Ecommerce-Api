using AutoMapper;
using ECommerce.Application.Features.Users.DTOs;
using ECommerce.Domain.Entities.Identity;

namespace ECommerce.Application.Features.Users.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<ApplicationUser, UserProfileDto>()
            .ForMember(d => d.FirstName,  o => o.MapFrom(s => s.Profile != null ? s.Profile.FirstName : null))
            .ForMember(d => d.LastName,   o => o.MapFrom(s => s.Profile != null ? s.Profile.LastName : null))
            .ForMember(d => d.FullName,   o => o.MapFrom(s => s.Profile != null ? s.Profile.FullName : null))
            .ForMember(d => d.AvatarUrl,  o => o.MapFrom(s => s.Profile != null ? s.Profile.AvatarUrl : null))
            .ForMember(d => d.Bio,        o => o.MapFrom(s => s.Profile != null ? s.Profile.Bio : null))
            .ForMember(d => d.DateOfBirth,o => o.MapFrom(s => s.Profile != null ? s.Profile.DateOfBirth : null))
            .ForMember(d => d.Roles,      o => o.Ignore());
    }
}
