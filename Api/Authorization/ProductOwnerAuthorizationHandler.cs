using System.Security.Claims;
using ECommerce.Application.Features.Products.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Api.Authorization;

public class ProductOwnerAuthorizationHandler
    : AuthorizationHandler<ProductOwnerRequirement, ProductDto>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ProductOwnerRequirement requirement,
        ProductDto product)
    {
        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userIdClaim, out var userId) && userId == product.SellerId)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
