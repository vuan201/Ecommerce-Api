using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Commands;

public record UpdateProductCommand(
    Guid Id, string Name, string Slug, string Description,
    decimal Price, string Currency, int StockQuantity, Guid CategoryId
) : IRequest<ProductDto>;
