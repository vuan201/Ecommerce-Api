using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Application.Features.SellerApplications.Commands;

public class ReviewSellerApplicationCommandHandler : IRequestHandler<ReviewSellerApplicationCommand>
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReviewSellerApplicationCommandHandler(
        IUnitOfWork uow,
        ICurrentUserService currentUser,
        UserManager<ApplicationUser> userManager)
    {
        _uow = uow;
        _currentUser = currentUser;
        _userManager = userManager;
    }

    public async Task Handle(ReviewSellerApplicationCommand request, CancellationToken ct)
    {
        var reviewerId = _currentUser.UserId!.Value;

        var application = await _uow.SellerApplications.GetByIdAsync(request.ApplicationId, ct)
            ?? throw new NotFoundException(nameof(SellerApplication), request.ApplicationId);

        if (request.Action == ReviewAction.Approve)
        {
            application.Approve(reviewerId);

            var applicant = await _userManager.FindByIdAsync(application.UserId.ToString())
                ?? throw new NotFoundException(nameof(ApplicationUser), application.UserId);

            var addRoleResult = await _userManager.AddToRoleAsync(applicant, "Seller");
            if (!addRoleResult.Succeeded)
                throw new BusinessRuleViolationException(
                    "AssignRole", string.Join("; ", addRoleResult.Errors.Select(e => e.Description)));
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.RejectionReason))
                throw new BusinessRuleViolationException("SellerApplication", "Rejection reason is required.");

            application.Reject(reviewerId, request.RejectionReason);
        }

        await _uow.SaveChangesAsync(ct);
    }
}
