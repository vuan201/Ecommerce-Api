using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record CreateProductCommand(
    string Name, string Slug, string Description,
    decimal Price, string Currency, int StockQuantity,
    Guid CategoryId, Guid SellerId
) : IRequest<ProductDto>;
