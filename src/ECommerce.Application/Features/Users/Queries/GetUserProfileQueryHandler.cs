using AutoMapper;
using ECommerce.Application.Features.Users.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Users.Queries;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserProfileDto>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public GetUserProfileQueryHandler(IUnitOfWork uow, UserManager<ApplicationUser> userManager, IMapper mapper)
    {
        _uow = uow;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<UserProfileDto> Handle(GetUserProfileQuery request, CancellationToken ct)
    {
        var user = await _uow.Users.GetWithProfileAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        var dto = _mapper.Map<UserProfileDto>(user);
        dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
        return dto;
    }
}
