using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Interfaces.Services;

public interface IImageService
{
    Task<ImageUploadResult> UploadAsync(Stream imageStream, string fileName, ImageFolder folder, CancellationToken ct = default);
    Task DeleteAsync(string publicId, CancellationToken ct = default);
    string GetTransformedUrl(string publicId, int width, int height);
}

public record ImageUploadResult(string Url, string PublicId, string Folder);
