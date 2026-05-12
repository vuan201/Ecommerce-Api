using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Domain.Entities.Identity;

public class SellerApplication : AuditableEntity
{
    public Guid UserId { get; private set; }
    public ApplicationUser? Applicant { get; private set; }

    public SellerApplicationStatus Status { get; private set; } = SellerApplicationStatus.Pending;
    public string BusinessName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? RejectionReason { get; private set; }
    public DateTime? ReviewedAt { get; private set; }
    public Guid? ReviewedById { get; private set; }
    public ApplicationUser? ReviewedBy { get; private set; }

    public static SellerApplication Create(Guid userId, string businessName, string description)
    {
        return new SellerApplication
        {
            UserId = userId,
            BusinessName = businessName,
            Description = description,
            Status = SellerApplicationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve(Guid reviewerId)
    {
        if (Status != SellerApplicationStatus.Pending)
            throw new BusinessRuleViolationException("SellerApplication", "Only pending applications can be approved.");

        Status = SellerApplicationStatus.Approved;
        ReviewedById = reviewerId;
        ReviewedAt = DateTime.UtcNow;
    }

    public void Reject(Guid reviewerId, string reason)
    {
        if (Status != SellerApplicationStatus.Pending)
            throw new BusinessRuleViolationException("SellerApplication", "Only pending applications can be rejected.");

        Status = SellerApplicationStatus.Rejected;
        RejectionReason = reason;
        ReviewedById = reviewerId;
        ReviewedAt = DateTime.UtcNow;
    }
}
