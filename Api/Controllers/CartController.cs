using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Cart.Commands;
using ECommerce.Application.Features.Cart.DTOs;
using ECommerce.Application.Features.Cart.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
public class CartController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;

    public CartController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var result = await Sender.Send(new GetCartQuery(userId), ct);
        return OkResult(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddToCartRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new AddToCartCommand(userId, request.ProductId, request.VariantId, request.Quantity);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Item added to cart.");
    }

    [HttpPut("items/{productId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid productId, [FromBody] UpdateCartItemRequest request, [FromQuery] Guid? variantId, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new UpdateCartItemCommand(userId, productId, variantId, request.Quantity);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Cart item updated.");
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid productId, [FromQuery] Guid? variantId, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new RemoveFromCartCommand(userId, productId, variantId);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Item removed from cart.");
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart(CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        await Sender.Send(new ClearCartCommand(userId), ct);
        return OkResult<object?>(null, "Cart cleared.");
    }
}
