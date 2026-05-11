using ECommerce.Application.Features.Products.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Products.Queries;

public record GetProductQuery(Guid Id) : IRequest<ProductDto>;
