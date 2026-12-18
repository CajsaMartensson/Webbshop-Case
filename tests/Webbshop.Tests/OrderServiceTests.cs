using Webbshop.Api.Data;
using Webbshop.Api.Models;
using Webbshop.Api.Services;
using Xunit;

namespace Webbshop.Tests;

public class OrderServiceTests
{
    private readonly Store _store;
    private readonly CartService _carts;
    private readonly OrderService _orders;

    public OrderServiceTests()
    {
        // Varje test får en egen, ny butik med samma exempeldata
        _store = Store.CreateWithSampleData();
        _carts = new CartService(_store);
        _orders = new OrderService(_store);
    }

    [Fact]
    public void Checkout_WhenItemsAreInStock_CreatesOrderAndReducesStock()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 2, quantity: 3); // USB-C-laddare, 40 i lager

        var result = _orders.Checkout(cart.Id);

        Assert.True(result.Success);
        Assert.Equal(3 * 249m, result.Value!.Subtotal);
        Assert.Equal(37, _store.Products.Single(p => p.Id == 2).Stock);
    }

    [Fact]
    public void Checkout_WhenQuantityIsMoreThanStock_Fails()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 1, quantity: 3); // Hörlurar, 2 i lager

        var result = _orders.Checkout(cart.Id);

        Assert.False(result.Success);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock);
    }

    [Fact]
    public void Checkout_WhenSubtotalIsBelow500_AddsShipping()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 3, quantity: 1); // Mobilskal, 149 kr

        var result = _orders.Checkout(cart.Id);

        Assert.Equal(49m, result.Value!.Shipping);
        Assert.Equal(198m, result.Value!.Total);
    }

    [Fact]
    public void Checkout_WhenSameProductIsAddedInSeveralSteps_FailsAndKeepsStock()
    {
        var cart = _carts.CreateCart();

        // Hörlurar: 2 i lager. Lägg till 1 + 1 + 1 = 3 i separata anrop.
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);
        _carts.AddItem(cart.Id, productId: 1, quantity: 1);

        var result = _orders.Checkout(cart.Id);

        Assert.False(result.Success);
        Assert.Equal(2, _store.Products.Single(p => p.Id == 1).Stock); // stock must be untouched
    }

    [Fact]
    public void Checkout_WithPercentCode_ReducesTotalAndShowsDiscountOnOrder()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 4, quantity: 1); // Powerbank, 399 kr

        var result = _orders.Checkout(cart.Id, "jul20"); // gemener: ska också fungera

        Assert.True(result.Success);
        Assert.Equal("JUL20", result.Value!.DiscountCode);
        Assert.Equal(79.80m, result.Value.Discount);
        Assert.Equal(399m - 79.80m + 49m, result.Value.Total); // frakt 49 eftersom subtotal < 500
    }

    [Fact]
    public void Checkout_WithInvalidCode_FailsAndKeepsStock()
    {
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 2, quantity: 1); // USB-C-laddare, 40 i lager

        var result = _orders.Checkout(cart.Id, "FINNS-INTE");

        Assert.False(result.Success);
        Assert.Equal(40, _store.Products.Single(p => p.Id == 2).Stock); // lagret ska vara orört
    }

    [Fact]
    public void Checkout_WithFixedCodeLargerThanSubtotal_DiscountIsCappedAtSubtotal()
    {
        _store.DiscountCodes.Add(new DiscountCode { Code = "STOR", Type = DiscountType.FixedAmount, Value = 1000m });
        var cart = _carts.CreateCart();
        _carts.AddItem(cart.Id, productId: 3, quantity: 1); // Mobilskal, 149 kr

        var result = _orders.Checkout(cart.Id, "STOR");

        Assert.Equal(149m, result.Value!.Discount);
        Assert.Equal(49m, result.Value.Total); // bara frakten kvar
    }
}
