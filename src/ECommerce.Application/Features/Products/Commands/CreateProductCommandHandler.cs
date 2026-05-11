using AutoMapper;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken ct)
    {
        if (await _uow.Products.SlugExistsAsync(request.Slug, ct: ct))
            throw new BusinessRuleViolationException("DuplicateSlug", $"Slug '{request.Slug}' is already taken.");

        var product = Product.Create(
            request.Name, request.Slug, request.Description,
            new Money(request.Price, request.Currency),
            request.StockQuantity, request.CategoryId, request.SellerId);

        await _uow.Products.AddAsync(product, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<ProductDto>(product);
    }
}
