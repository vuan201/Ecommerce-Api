using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.SellerApplications.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.SellerApplications.Queries;

public class GetSellerApplicationsQueryHandler
    : IRequestHandler<GetSellerApplicationsQuery, PagedResult<SellerApplicationDto>>
{
    private readonly IUnitOfWork _uow;

    public GetSellerApplicationsQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<PagedResult<SellerApplicationDto>> Handle(
        GetSellerApplicationsQuery request, CancellationToken ct)
    {
        var (items, total) = await _uow.SellerApplications.GetPagedAsync(
            request.PageNumber, request.PageSize, request.Status, ct);

        var dtos = items.Select(MapToDto).ToList();

        return PagedResult<SellerApplicationDto>.Create(dtos, total, request.PageNumber, request.PageSize);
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
