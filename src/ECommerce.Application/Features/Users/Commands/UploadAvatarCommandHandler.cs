using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.Interfaces.Services;
using MediatR;

namespace ECommerce.Application.Features.Users.Commands;

public class UploadAvatarCommandHandler : IRequestHandler<UploadAvatarCommand, string>
{
    private readonly IUnitOfWork _uow;
    private readonly IImageService _imageService;

    public UploadAvatarCommandHandler(IUnitOfWork uow, IImageService imageService)
    {
        _uow = uow;
        _imageService = imageService;
    }

    public async Task<string> Handle(UploadAvatarCommand request, CancellationToken ct)
    {
        var user = await _uow.Users.GetWithProfileAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(ApplicationUser), request.UserId);

        if (user.Profile is null)
            throw new NotFoundException(nameof(UserProfile), request.UserId);

        if (!string.IsNullOrEmpty(user.Profile.AvatarPublicId))
            await _imageService.DeleteAsync(user.Profile.AvatarPublicId, ct);

        var result = await _imageService.UploadAsync(request.ImageStream, request.FileName, ImageFolder.Avatars, ct);
        user.Profile.UpdateAvatar(result.Url, result.PublicId);

        await _uow.SaveChangesAsync(ct);
        return result.Url;
    }
}
