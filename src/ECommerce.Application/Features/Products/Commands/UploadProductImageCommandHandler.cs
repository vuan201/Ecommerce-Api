using AutoMapper;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.Interfaces.Services;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class UploadProductImageCommandHandler : IRequestHandler<UploadProductImageCommand, ProductImageDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IImageService _imageService;
    private readonly IMapper _mapper;

    public UploadProductImageCommandHandler(IUnitOfWork uow, IImageService imageService, IMapper mapper)
    {
        _uow = uow;
        _imageService = imageService;
        _mapper = mapper;
    }

    public async Task<ProductImageDto> Handle(UploadProductImageCommand request, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(request.ProductId, ct)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        var result = await _imageService.UploadAsync(request.ImageStream, request.FileName, ImageFolder.Products, ct);

        var image = ProductImage.Create(request.ProductId, result.Url, result.PublicId, request.IsPrimary);
        product.Images.Add(image);

        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<ProductImageDto>(image);
    }
}
