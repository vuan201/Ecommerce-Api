using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Reviews.Commands;
using ECommerce.Application.Features.Reviews.DTOs;
using ECommerce.Application.Features.Reviews.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController : BaseApiController
{
    private readonly ICurrentUserService _currentUser;

    public ReviewsController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet("products/{productId:guid}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductReviews(Guid productId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var result = await Sender.Send(new GetProductReviewsQuery(productId, pageNumber, pageSize), ct);
        return OkResult(result);
    }

    [HttpPost("products/{productId:guid}/reviews")]
    [Authorize]
    public async Task<IActionResult> CreateReview(Guid productId, [FromBody] CreateReviewRequest request, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var command = new CreateReviewCommand(productId, userId, request.Rating, request.Title, request.Body);
        var result = await Sender.Send(command, ct);
        return OkResult(result, "Review submitted.");
    }

    [HttpDelete("reviews/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteReview(Guid id, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedAccessException();
        var isAdmin = _currentUser.IsInRole("Admin");
        var command = new DeleteReviewCommand(id, userId, isAdmin);
        await Sender.Send(command, ct);
        return OkResult<object?>(null, "Review deleted.");
    }
}
