using ECommerce.Application.Features.SellerApplications.Commands;
using ECommerce.Application.Features.SellerApplications.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Authorize]
[Route("api/seller-applications")]
public class SellerApplicationsController : BaseApiController
{
    // POST /api/seller-applications
    [HttpPost]
    public async Task<IActionResult> Apply([FromBody] ApplyForSellerRequest request, CancellationToken ct)
    {
        var result = await Sender.Send(
            new ApplyForSellerCommand(request.BusinessName, request.Description), ct);
        return OkResult(result, "Application submitted successfully.");
    }

    // GET /api/seller-applications/me
    [HttpGet("me")]
    public async Task<IActionResult> GetMyApplication(CancellationToken ct)
    {
        var result = await Sender.Send(new GetMySellerApplicationQuery(), ct);
        return OkResult(result);
    }
}

public record ApplyForSellerRequest(string BusinessName, string Description);
