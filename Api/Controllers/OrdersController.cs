using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Orders.Commands;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Application.Features.Orders.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
public class OrdersController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;

    public OrdersController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new PlaceOrderCommand(userId, request.ShippingAddressId, request.CouponCode, request.Notes);
        var result = await Sender.Send(command, ct);
        return CreatedResult("GetOrderById", new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMyOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var result = await Sender.Send(new GetUserOrdersQuery(userId, pageNumber, pageSize), ct);
        return OkResult(result);
    }

    [HttpGet("{id:guid}", Name = "GetOrderById")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var isAdmin = _currentUser.IsInRole("Admin");
        var result = await Sender.Send(new GetOrderQuery(id, userId, isAdmin), ct);
        return OkResult(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid id, [FromBody] CancelOrderRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var isAdmin = _currentUser.IsInRole("Admin");
        var command = new CancelOrderCommand(id, userId, request.Reason, isAdmin);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Order cancelled.");
    }
}

public class CancelOrderRequest
{
    public string Reason { get; set; } = string.Empty;
}
