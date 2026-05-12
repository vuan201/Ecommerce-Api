using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.SellerApplications.DTOs;
using ECommerce.Domain.Enums;
using MediatR;

namespace ECommerce.Application.Features.SellerApplications.Queries;

public record GetSellerApplicationsQuery(
    int PageNumber,
    int PageSize,
    SellerApplicationStatus? Status = null) : IRequest<PagedResult<SellerApplicationDto>>;
