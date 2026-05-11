using MediatR;

namespace ECommerce.Application.Features.Users.Commands;

public record UploadAvatarCommand(Guid UserId, Stream ImageStream, string FileName) : IRequest<string>;
