namespace ECommerce.Application.Features.Auth.DTOs;

public record VerifyEmailRequest(Guid UserId, string Token);
