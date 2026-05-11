using ECommerce.Domain.Interfaces.Repositories;
using MediatR;

namespace ECommerce.Application.Features.Cart.Commands;

public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand>
{
    private readonly ICartRepository _cartRepository;

    public ClearCartCommandHandler(ICartRepository cartRepository) => _cartRepository = cartRepository;

    public async Task Handle(ClearCartCommand request, CancellationToken ct)
    {
        await _cartRepository.DeleteCartAsync(request.UserId, ct);
    }
}
