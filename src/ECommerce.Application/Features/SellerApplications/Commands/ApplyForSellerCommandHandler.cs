using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.SellerApplications.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.SellerApplications.Commands;

public class ApplyForSellerCommandHandler : IRequestHandler<ApplyForSellerCommand, SellerApplicationDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;
    private readonly UserManager<ApplicationUser> _userManager;

    public ApplyForSellerCommandHandler(
        IUnitOfWork uow,
        ICurrentUserService currentUser,
        UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _currentUser = currentUser;
        _userManager = userManager;
    }

    public async Task<SellerApplicationDto> Handle(ApplyForSellerCommand request, CancellationToken ct)
    {
        var userId = _currentUser.UserId!.Value;

        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("Seller") || roles.Contains("Admin"))
            throw new BusinessRuleViolationException("SellerApplication", "User is already a Seller or Admin.");

        var existing = await _uow.SellerApplications.GetByUserIdAsync(userId, ct);
        if (existing is not null && existing.Status == SellerApplicationStatus.Pending)
            throw new BusinessRuleViolationException("SellerApplication", "You already have a pending application.");

        if (existing is not null && existing.Status == SellerApplicationStatus.Approved)
            throw new BusinessRuleViolationException("SellerApplication", "Your application has already been approved.");

        var application = SellerApplication.Create(userId, request.BusinessName, request.Description);

        await _uow.SellerApplications.AddAsync(application, ct);
        await _uow.SaveChangesAsync(ct);

        return MapToDto(application, user.UserName ?? string.Empty);
    }

    private static SellerApplicationDto MapToDto(SellerApplication app, string userName) =>
        new()
        {
            Id = app.Id,
            UserId = app.UserId,
            UserName = userName,
            BusinessName = app.BusinessName,
            Description = app.Description,
            Status = app.Status,
            RejectionReason = app.RejectionReason,
            ReviewedAt = app.ReviewedAt,
            ReviewedById = app.ReviewedById,
            CreatedAt = app.CreatedAt
        };
}
