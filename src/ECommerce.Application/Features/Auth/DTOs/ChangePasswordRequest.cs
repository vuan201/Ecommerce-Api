namespace ECommerce.Application.Features.Auth.DTOs;

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
