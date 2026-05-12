using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Features.Products.DTOs;
using ECommerce.Application.Features.Products.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

public class ProductsController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAuthorizationService _authorizationService;

    public ProductsController(ICurrentUserService currentUser, IAuthorizationService authorizationService)
    {
        _currentUser = currentUser;
        _authorizationService = authorizationService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts(
        [FromQuery] string? searchTerm,
        [FromQuery] Guid? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] double? minRating,
        [FromQuery] bool? inStockOnly,
        [FromQuery] string? sortBy,
        [FromQuery] bool descending = false,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var query = new GetProductsQuery(searchTerm, categoryId, minPrice, maxPrice, minRating, inStockOnly, null, sortBy, descending, pageNumber, pageSize);
        var result = await Sender.Send(query, ct);
        return OkResult(result);
    }

    [HttpGet("{id:guid}", Name = "GetProductById")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProduct(Guid id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetProductQuery(id), ct);
        return OkResult(result);
    }

    [HttpPost]
    [Authorize(Policy = "SellerOrAdmin")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var sellerId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new CreateProductCommand(request.Name, request.Slug, request.Description, request.Price, request.Currency, request.StockQuantity, request.CategoryId, sellerId);
        var result = await Sender.Send(command, ct);
        return CreatedResult("GetProductById", new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "SellerOrAdmin")]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        var product = await Sender.Send(new GetProductQuery(id), ct);
        var authResult = await _authorizationService.AuthorizeAsync(User, product, "ProductOwner");
        if (!authResult.Succeeded) return Forbid();

        var command = new UpdateProductCommand(id, request.Name, request.Slug, request.Description, request.Price, request.Currency, request.StockQuantity, request.CategoryId);
        var result = await Sender.Send(command, ct);
        return OkResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "SellerOrAdmin")]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken ct)
    {
        var product = await Sender.Send(new GetProductQuery(id), ct);
        var authResult = await _authorizationService.AuthorizeAsync(User, product, "ProductOwner");
        if (!authResult.Succeeded) return Forbid();

        await Sender.Send(new DeleteProductCommand(id), ct);
        return OkResult<object?>(null, "Product deleted.");
    }

    [HttpPost("{id:guid}/images")]
    [Authorize(Policy = "SellerOrAdmin")]
    public async Task<IActionResult> UploadProductImage(Guid id, IFormFile file, [FromQuery] bool isPrimary = false, CancellationToken ct = default)
    {
        var product = await Sender.Send(new GetProductQuery(id), ct);
        var authResult = await _authorizationService.AuthorizeAsync(User, product, "ProductOwner");
        if (!authResult.Succeeded) return Forbid();

        var command = new UploadProductImageCommand(id, file.OpenReadStream(), file.FileName, isPrimary);
        var result = await Sender.Send(command, ct);
        return OkResult(result, "Image uploaded.");
    }
}
