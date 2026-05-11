using ECommerce.Application.Features.Categories.Commands;
using ECommerce.Application.Features.Categories.DTOs;
using ECommerce.Application.Features.Categories.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class CategoriesController : BaseApiController
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategories(CancellationToken ct)
    {
        var result = await Sender.Send(new GetCategoriesQuery(), ct);
        return OkResult(result);
    }

    [HttpGet("{id:guid}", Name = "GetCategoryById")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCategory(Guid id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetCategoryQuery(id), ct);
        return OkResult(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var command = new CreateCategoryCommand(request.Name, request.Slug, request.Description, request.ParentCategoryId);
        var result = await Sender.Send(command, ct);
        return CreatedResult("GetCategoryById", new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] UpdateCategoryRequest request, CancellationToken ct)
    {
        var command = new UpdateCategoryCommand(id, request.Name, request.Slug, request.Description, request.DisplayOrder);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct)
    {
        await Sender.Send(new DeleteCategoryCommand(id), ct);
        return OkResult<object?>(null, "Category deleted.");
    }
}
