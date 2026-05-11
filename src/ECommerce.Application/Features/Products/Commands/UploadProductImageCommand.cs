using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record UploadProductImageCommand(
    Guid ProductId,
    Stream ImageStream,
    string FileName,
    bool IsPrimary
) : IRequest<ProductImageDto>;
