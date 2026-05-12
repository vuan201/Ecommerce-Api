using System.Net;
using System.Net.Mail;
using ECommerce.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Email;

public class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken ct = default)
    {
        var host     = _config["Smtp:Host"] ?? "smtp.gmail.com";
        var port     = int.Parse(_config["Smtp:Port"] ?? "587");
        var user     = _config["Smtp:UserName"] ?? string.Empty;
        var password = _config["Smtp:Password"] ?? string.Empty;
        var from     = _config["Smtp:From"] ?? user;

        using var client = new SmtpClient(host, port)
        {
            EnableSsl   = true,
            Credentials = new NetworkCredential(user, password)
        };

        var message = new MailMessage(from, to, subject, htmlBody) { IsBodyHtml = true };

        try
        {
            await client.SendMailAsync(message, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}", to);
        }
    }

    public Task SendOrderConfirmationAsync(string to, string orderNumber, CancellationToken ct = default) =>
        SendAsync(to, $"Order Confirmed — {orderNumber}",
            $"<h2>Thank you for your order!</h2><p>Order number: <strong>{orderNumber}</strong></p>", ct);

    public Task SendPasswordResetAsync(string to, string resetLink, CancellationToken ct = default) =>
        SendAsync(to, "Reset Your Password",
            $"<p>Click <a href='{resetLink}'>here</a> to reset your password. Link expires in 1 hour.</p>", ct);

    public Task SendEmailVerificationAsync(string to, string verificationLink, CancellationToken ct = default) =>
        SendAsync(to, "Verify Your Email Address",
            $"<p>Click <a href='{verificationLink}'>here</a> to verify your email address. Link expires in 24 hours.</p>", ct);
}
