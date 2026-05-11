using AutoMapper;
using ECommerce.Application.Features.Users.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.Users.Commands;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserProfileDto>
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IMapper _mapper;

    public UpdateProfileCommandHandler(IUnitOfWork uow, UserManager<ApplicationUser> userManager, IMapper mapper)
    {
        _uow = uow;
        _userManager = userManager;
        _mapper = mapper;
    }

    public async Task<UserProfileDto> Handle(UpdateProfileCommand request, CancellationToken ct)
    {
        var user = await _uow.Users.GetWithProfileAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        user.Profile?.Update(request.FirstName, request.LastName, request.DateOfBirth, request.Bio);
        await _uow.SaveChangesAsync(ct);

        var dto = _mapper.Map<UserProfileDto>(user);
        dto.Roles = (await _userManager.GetRolesAsync(user)).ToList();
        return dto;
    }
}
