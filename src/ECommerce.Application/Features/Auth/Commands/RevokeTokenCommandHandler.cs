using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Auth.Commands;

public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand>
{
    private readonly IUnitOfWork _uow;

    public RevokeTokenCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(RevokeTokenCommand request, CancellationToken ct)
    {
        var token = await _uow.RefreshTokens.GetByTokenAsync(request.RefreshToken, ct)
            ?? throw new NotFoundException(nameof(RefreshToken), request.RefreshToken);

        if (!token.IsActive)
            throw new DomainException("Token is already revoked or expired.");

        token.Revoke(request.IpAddress);
        await _uow.SaveChangesAsync(ct);
    }
}
