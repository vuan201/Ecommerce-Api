using ECommerce.Application.Features.Categories.DTOs;
using MediatR;

namespace ECommerce.Application.Features.Categories.Queries;

public record GetCategoriesQuery(bool IncludeSubCategories = true) : IRequest<IReadOnlyList<CategoryDto>>;
