namespace ECommerce.Infrastructure.Identity;

public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "ECommerceApi";
    public string Audience { get; set; } = "ECommerceApp";
    public int AccessTokenExpiryMinutes { get; set; } = 15;
}
