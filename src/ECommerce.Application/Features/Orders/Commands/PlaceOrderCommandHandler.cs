using AutoMapper;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using MediatR;
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;

namespace ECommerce.Application.Features.Orders.Commands;

public class PlaceOrderCommandHandler : IRequestHandler<PlaceOrderCommand, OrderDto>
{
    private readonly IUnitOfWork _uow;
    private readonly ICartRepository _cartRepository;
    private readonly IMapper _mapper;

    public PlaceOrderCommandHandler(IUnitOfWork uow, ICartRepository cartRepository, IMapper mapper)
    {
        _uow = uow;
        _cartRepository = cartRepository;
        _mapper = mapper;
    }

    public async Task<OrderDto> Handle(PlaceOrderCommand request, CancellationToken ct)
    {
        var cart = await _cartRepository.GetCartAsync(request.BuyerId, ct);
        if (cart is null || !cart.Items.Any())
            throw new BusinessRuleViolationException("EmptyCart", "Your cart is empty.");

        var address = await _uow.Addresses.GetByIdAsync(request.ShippingAddressId, ct)
            ?? throw new NotFoundException(nameof(Address), request.ShippingAddressId);

        if (address.UserId != request.BuyerId)
            throw new ForbiddenAccessException();

        var orderTotal = cart.CalculateTotal();
        var shippingCost = new Money(30000, orderTotal.Currency);
        var discountAmount = Money.Zero(orderTotal.Currency);

        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var coupon = await _uow.Coupons.GetByCodeAsync(request.CouponCode.ToUpperInvariant(), ct)
                ?? throw new NotFoundException("Coupon", request.CouponCode);

            if (!coupon.IsValid(orderTotal))
                throw new BusinessRuleViolationException("InvalidCoupon", "Coupon is not valid or has expired.");

            discountAmount = coupon.CalculateDiscount(orderTotal);
            coupon.IncrementUsage();
        }

        await _uow.BeginTransactionAsync(ct);
        try
        {
            var order = Domain.Entities.Orders.Order.CreateFromCart(
                cart, request.BuyerId, request.ShippingAddressId,
                shippingCost, discountAmount, request.CouponCode);

            if (request.Notes is not null)
                order.AddNote(request.Notes);

            await _uow.Orders.AddAsync(order, ct);
            await _uow.SaveChangesAsync(ct);
            await _uow.CommitTransactionAsync(ct);

            await _cartRepository.DeleteCartAsync(request.BuyerId, ct);

            return _mapper.Map<OrderDto>(order);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(ct);
            throw;
        }
    }
}
