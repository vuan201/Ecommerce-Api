using System.Security.Claims;
using ECommerce.Domain.Entities.Identity;

namespace ECommerce.Domain.Interfaces.Services;

public interface IJwtService
{
    string GenerateAccessToken(ApplicationUser user, IList<string> roles);
    string GenerateRefreshTokenString();
    ClaimsPrincipal? ValidateExpiredToken(string token);
    Guid? GetUserIdFromToken(string token);
}
