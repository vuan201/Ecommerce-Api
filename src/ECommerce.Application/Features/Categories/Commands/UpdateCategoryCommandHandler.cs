using AutoMapper;
using ECommerce.Application.Features.Categories.DTOs;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Categories.Commands;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Category), request.Id);

        if (await _uow.Categories.SlugExistsAsync(request.Slug, excludeId: request.Id, ct: ct))
            throw new BusinessRuleViolationException("DuplicateSlug", $"Slug '{request.Slug}' is already taken.");

        category.Update(request.Name, request.Slug, request.Description, request.DisplayOrder);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<CategoryDto>(category);
    }
}
