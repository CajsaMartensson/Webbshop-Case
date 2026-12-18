using Webbshop.Api.Data;
using Webbshop.Api.Models;

namespace Webbshop.Api.Services;

public class CartService
{
    private readonly Store _store;

    public CartService(Store store)
    {
        _store = store;
    }

    public Cart CreateCart()
    {
        var cart = new Cart();
        _store.Carts.Add(cart);
        return cart;
    }

    public Cart? GetCart(Guid cartId)
    {
        return _store.Carts.FirstOrDefault(c => c.Id == cartId);
    }

    public Result<Cart> AddItem(Guid cartId, int productId, int quantity)
    {
        var cart = GetCart(cartId);
        if (cart == null)
            return Result<Cart>.Fail("Varukorgen finns inte.");

        if (cart.IsCheckedOut)
            return Result<Cart>.Fail("Varukorgen är redan utcheckad.");

        var product = _store.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
            return Result<Cart>.Fail("Produkten finns inte.");

        if (quantity <= 0)
            return Result<Cart>.Fail("Antal måste vara minst 1.");

        var existing = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing != null)
            existing.Quantity += quantity;
        else
            cart.Items.Add(new CartItem { ProductId = productId, Quantity = quantity });

        return Result<Cart>.Ok(cart);
    }

    public Result<Cart> RemoveItem(Guid cartId, int productId)
    {
        var cart = GetCart(cartId);
        if (cart == null)
            return Result<Cart>.Fail("Varukorgen finns inte.");

        cart.Items.RemoveAll(i => i.ProductId == productId);
        return Result<Cart>.Ok(cart);
    }
}
