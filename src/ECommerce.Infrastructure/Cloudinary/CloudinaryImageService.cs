using CloudinaryDotNet;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Cloudinary;

public class CloudinaryImageService : IImageService
{
    private readonly CloudinaryDotNet.Cloudinary _cloudinary;

    private static readonly Dictionary<ImageFolder, string> FolderMap = new()
    {
        [ImageFolder.Avatars]    = "avatars",
        [ImageFolder.Products]   = "products",
        [ImageFolder.Banners]    = "banners",
        [ImageFolder.Categories] = "categories",
    };

    public CloudinaryImageService(IOptions<CloudinarySettings> options)
    {
        var s = options.Value;
        _cloudinary = new CloudinaryDotNet.Cloudinary(new Account(s.CloudName, s.ApiKey, s.ApiSecret));
    }

    public async Task<ImageUploadResult> UploadAsync(Stream imageStream, string fileName, ImageFolder folder, CancellationToken ct = default)
    {
        var folderName = FolderMap[folder];
        var uploadParams = new CloudinaryDotNet.Actions.ImageUploadParams
        {
            File           = new FileDescription(fileName, imageStream),
            Folder         = folderName,
            UseFilename    = false,
            UniqueFilename = true,
            Overwrite      = false
        };

        var result = await _cloudinary.UploadAsync(uploadParams, ct);

        if (result.Error is not null)
            throw new InvalidOperationException($"Cloudinary upload failed: {result.Error.Message}");

        return new ImageUploadResult(result.SecureUrl.ToString(), result.PublicId, folderName);
    }

    public async Task DeleteAsync(string publicId, CancellationToken ct = default)
    {
        var deleteParams = new CloudinaryDotNet.Actions.DeletionParams(publicId);
        await _cloudinary.DestroyAsync(deleteParams);
    }

    public string GetTransformedUrl(string publicId, int width, int height) =>
        _cloudinary.Api.UrlImgUp
            .Transform(new CloudinaryDotNet.Transformation().Width(width).Height(height).Crop("fill"))
            .BuildUrl(publicId);
}
