using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.SellerApplications.DTOs;

public class SellerApplicationDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string BusinessName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public SellerApplicationStatus Status { get; init; }
    public string? RejectionReason { get; init; }
    public DateTime? ReviewedAt { get; init; }
    public Guid? ReviewedById { get; init; }
    public string? ReviewedByName { get; init; }
    public DateTime CreatedAt { get; init; }
}
