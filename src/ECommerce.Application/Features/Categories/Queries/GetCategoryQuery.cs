using ECommerce.Application.Features.Categories.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries;

public record GetCategoryQuery(Guid Id) : IRequest<CategoryDto>;
