using ECommerce.Application.Features.SellerApplications.DTOs;
using MediatR;

namespace ECommerce.Application.Features.SellerApplications.Queries;

public record GetMySellerApplicationQuery : IRequest<SellerApplicationDto?>;
