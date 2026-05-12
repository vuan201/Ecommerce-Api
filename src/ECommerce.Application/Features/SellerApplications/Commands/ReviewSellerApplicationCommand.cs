using MediatR;

namespace ECommerce.Application.Features.SellerApplications.Commands;

public enum ReviewAction { Approve, Reject }

public record ReviewSellerApplicationCommand(
    Guid ApplicationId,
    ReviewAction Action,
    string? RejectionReason = null) : IRequest;
