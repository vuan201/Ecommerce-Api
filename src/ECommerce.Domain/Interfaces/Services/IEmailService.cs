namespace ECommerce.Domain.Interfaces.Services;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
    Task SendOrderConfirmationAsync(string to, string orderNumber, CancellationToken ct = default);
    Task SendPasswordResetAsync(string to, string resetLink, CancellationToken ct = default);
    Task SendEmailVerificationAsync(string to, string verificationLink, CancellationToken ct = default);
}
