using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.SellerApplications.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.SellerApplications.Queries;

public class GetMySellerApplicationQueryHandler
    : IRequestHandler<GetMySellerApplicationQuery, SellerApplicationDto?>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;

    public GetMySellerApplicationQueryHandler(IUnitOfWork uow, ICurrentUserService currentUser)
    {
        _uow = uow;
        _currentUser = currentUser;
    }

    public async Task<SellerApplicationDto?> Handle(GetMySellerApplicationQuery request, CancellationToken ct)
    {
        var userId = _currentUser.UserId!.Value;
        var application = await _uow.SellerApplications.GetByUserIdAsync(userId, ct);

        if (application is null)
            return null;

        return MapToDto(application);
    }

    private static SellerApplicationDto MapToDto(SellerApplication app) =>
        new()
        {
            Id = app.Id,
            UserId = app.UserId,
            UserName = app.Applicant?.UserName ?? string.Empty,
            BusinessName = app.BusinessName,
            Description = app.Description,
            Status = app.Status,
            RejectionReason = app.RejectionReason,
            ReviewedAt = app.ReviewedAt,
            ReviewedById = app.ReviewedById,
            ReviewedByName = app.ReviewedBy?.UserName,
            CreatedAt = app.CreatedAt
        };
}
