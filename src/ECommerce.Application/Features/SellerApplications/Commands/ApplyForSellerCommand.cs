using MediatR;
using ECommerce.Application.Features.SellerApplications.DTOs;

namespace ECommerce.Application.Features.SellerApplications.Commands;

public record ApplyForSellerCommand(string BusinessName, string Description) : IRequest<SellerApplicationDto>;
