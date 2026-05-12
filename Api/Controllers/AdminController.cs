using ECommerce.Application.Features.Admin.Users.Commands;
using ECommerce.Application.Features.Admin.Users.Queries;
using ECommerce.Application.Features.SellerApplications.Commands;
using ECommerce.Application.Features.SellerApplications.Queries;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize(Policy = "AdminOnly")]
[Route("api/admin")]
public class AdminController : BaseApiController
{
    // GET /api/admin/users?pageNumber=1&pageSize=10&search=...&includeDeleted=false
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] bool includeDeleted = false,
        CancellationToken ct = default)
    {
        var result = await Sender.Send(
            new GetUsersQuery(pageNumber, pageSize, search, includeDeleted), ct);
        return OkResult(result);
    }

    // GET /api/admin/users/{id}
    [HttpGet("users/{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken ct)
    {
        var result = await Sender.Send(new GetUserDetailQuery(id), ct);
        return OkResult(result);
    }

    // POST /api/admin/users/{id}/roles   body: { "role": "Seller" }
    [HttpPost("users/{id:guid}/roles")]
    public async Task<IActionResult> AssignRole(Guid id, [FromBody] RoleRequest request, CancellationToken ct)
    {
        await Sender.Send(new AssignRoleCommand(id, request.Role), ct);
        return OkResult<object?>(null, $"Role '{request.Role}' assigned.");
    }

    // DELETE /api/admin/users/{id}/roles/{role}
    [HttpDelete("users/{id:guid}/roles/{role}")]
    public async Task<IActionResult> RevokeRole(Guid id, string role, CancellationToken ct)
    {
        await Sender.Send(new RevokeRoleCommand(id, role), ct);
        return OkResult<object?>(null, $"Role '{role}' revoked.");
    }

    // DELETE /api/admin/users/{id}
    [HttpDelete("users/{id:guid}")]
    public async Task<IActionResult> BanUser(Guid id, CancellationToken ct)
    {
        await Sender.Send(new BanUserCommand(id), ct);
        return OkResult<object?>(null, "User banned.");
    }

    // GET /api/admin/seller-applications?pageNumber=1&pageSize=10&status=0
    [HttpGet("seller-applications")]
    public async Task<IActionResult> GetSellerApplications(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] SellerApplicationStatus? status = null,
        CancellationToken ct = default)
    {
        var result = await Sender.Send(
            new GetSellerApplicationsQuery(pageNumber, pageSize, status), ct);
        return OkResult(result);
    }

    // PUT /api/admin/seller-applications/{id}/approve
    [HttpPut("seller-applications/{id:guid}/approve")]
    public async Task<IActionResult> ApproveSellerApplication(Guid id, CancellationToken ct)
    {
        await Sender.Send(new ReviewSellerApplicationCommand(id, ReviewAction.Approve), ct);
        return OkResult<object?>(null, "Application approved. Seller role assigned.");
    }

    // PUT /api/admin/seller-applications/{id}/reject
    [HttpPut("seller-applications/{id:guid}/reject")]
    public async Task<IActionResult> RejectSellerApplication(
        Guid id, [FromBody] RejectApplicationRequest request, CancellationToken ct)
    {
        await Sender.Send(
            new ReviewSellerApplicationCommand(id, ReviewAction.Reject, request.Reason), ct);
        return OkResult<object?>(null, "Application rejected.");
    }
}

public record RoleRequest(string Role);
public record RejectApplicationRequest(string Reason);
