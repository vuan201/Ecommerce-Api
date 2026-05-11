using AutoMapper;
using ECommerce.Application.Features.Orders.Commands;
using ECommerce.Application.Features.Orders.DTOs;
using ECommerce.Domain.Entities.Cart;
using ECommerce.Domain.Entities.Identity;
using ECommerce.Domain.Entities.Promotions;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces.Repositories;
using ECommerce.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;

namespace ECommerce.Application.Tests;

public class PlaceOrderCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ICartRepository> _cartRepoMock = new();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<IAddressRepository> _addressRepoMock = new();
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<ICouponRepository> _couponRepoMock = new();

    private readonly PlaceOrderCommandHandler _handler;

    public PlaceOrderCommandHandlerTests()
    {
        _uowMock.Setup(u => u.Addresses).Returns(_addressRepoMock.Object);
        _uowMock.Setup(u => u.Orders).Returns(_orderRepoMock.Object);
        _uowMock.Setup(u => u.Coupons).Returns(_couponRepoMock.Object);

        _handler = new PlaceOrderCommandHandler(_uowMock.Object, _cartRepoMock.Object, _mapperMock.Object);
    }

    private static CartAggregate BuildCartWithItem()
    {
        var cart = new CartAggregate { UserId = Guid.NewGuid() };
        cart.AddItem(new CartItem
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Áo thun",
            UnitPrice = new Money(200_000, "VND"),
            Quantity = 1,
            Slug = "ao-thun",
            ImageUrl = "https://img.example.com/ao-thun.jpg"
        });
        return cart;
    }

    [Fact]
    public async Task Handle_CartIsNull_ThrowsBusinessRuleViolationException()
    {
        _cartRepoMock.Setup(r => r.GetCartAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CartAggregate?)null);

        var command = new PlaceOrderCommand(Guid.NewGuid(), Guid.NewGuid(), null, null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<BusinessRuleViolationException>().WithMessage("*empty*");
    }

    [Fact]
    public async Task Handle_CartIsEmpty_ThrowsBusinessRuleViolationException()
    {
        var emptyCart = new CartAggregate { UserId = Guid.NewGuid() };
        _cartRepoMock.Setup(r => r.GetCartAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyCart);

        var command = new PlaceOrderCommand(Guid.NewGuid(), Guid.NewGuid(), null, null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<BusinessRuleViolationException>().WithMessage("*empty*");
    }

    [Fact]
    public async Task Handle_AddressNotFound_ThrowsNotFoundException()
    {
        var buyerId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Address?)null);

        var command = new PlaceOrderCommand(buyerId, Guid.NewGuid(), null, null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_AddressBelongsToDifferentUser_ThrowsForbiddenAccessException()
    {
        var buyerId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        var address = Address.Create(Guid.NewGuid(), "X", "0900000000", "123 A", "P1", "Q1", "HCM"); // different user

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);

        var command = new PlaceOrderCommand(buyerId, Guid.NewGuid(), null, null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_ValidOrderNoCoupon_CreatesOrderAndDeletesCart()
    {
        var buyerId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        var address = Address.Create(buyerId, "X", "0900000000", "123 A", "P1", "Q1", "HCM");
        var expectedDto = new OrderDto { OrderNumber = "ORD-TEST" };

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(address);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _mapperMock.Setup(m => m.Map<OrderDto>(It.IsAny<object>())).Returns(expectedDto);

        var command = new PlaceOrderCommand(buyerId, addressId, null, null);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().BeSameAs(expectedDto);
        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _cartRepoMock.Verify(r => r.DeleteCartAsync(buyerId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CouponNotFound_ThrowsNotFoundException()
    {
        var buyerId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Address.Create(buyerId, "X", "0900000000", "123 A", "P1", "Q1", "HCM"));
        _couponRepoMock.Setup(r => r.GetByCodeAsync("INVALID", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Coupon?)null);

        var command = new PlaceOrderCommand(buyerId, addressId, "INVALID", null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_CouponInvalid_ThrowsBusinessRuleViolationException()
    {
        var buyerId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        var expiredCoupon = Coupon.Create("EXPIRED", DiscountType.Percentage, 10,
            expiresAt: DateTime.UtcNow.AddDays(-1));

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Address.Create(buyerId, "X", "0900000000", "123 A", "P1", "Q1", "HCM"));
        _couponRepoMock.Setup(r => r.GetByCodeAsync("EXPIRED", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredCoupon);

        var command = new PlaceOrderCommand(buyerId, addressId, "EXPIRED", null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<BusinessRuleViolationException>().WithMessage("*not valid*");
    }

    [Fact]
    public async Task Handle_ExceptionDuringCommit_RollsBack()
    {
        var buyerId = Guid.NewGuid();
        var addressId = Guid.NewGuid();
        var cart = BuildCartWithItem();
        cart.UserId = buyerId;

        _cartRepoMock.Setup(r => r.GetCartAsync(buyerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cart);
        _addressRepoMock.Setup(r => r.GetByIdAsync(addressId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Address.Create(buyerId, "X", "0900000000", "123 A", "P1", "Q1", "HCM"));
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB error"));

        var command = new PlaceOrderCommand(buyerId, addressId, null, null);

        await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
            .Should().ThrowAsync<Exception>();

        _uowMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
