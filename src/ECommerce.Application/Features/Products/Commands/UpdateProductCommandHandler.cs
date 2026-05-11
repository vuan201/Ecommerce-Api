using AutoMapper;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Product), request.Id);

        if (await _uow.Products.SlugExistsAsync(request.Slug, excludeId: request.Id, ct: ct))
            throw new BusinessRuleViolationException("DuplicateSlug", $"Slug '{request.Slug}' is already taken.");

        product.Update(request.Name, request.Slug, request.Description,
            new Money(request.Price, request.Currency), request.StockQuantity, request.CategoryId);

        _uow.Products.Update(product);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<ProductDto>(product);
    }
}
