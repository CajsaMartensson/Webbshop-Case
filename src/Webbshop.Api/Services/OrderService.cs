using Webbshop.Api.Data;
using Webbshop.Api.Models;

namespace Webbshop.Api.Services;

public class OrderService
{
    private readonly Store _store;

    public OrderService(Store store)
    {
        _store = store;
    }

    public Order? GetOrder(int orderId)
    {
        return _store.Orders.FirstOrDefault(o => o.Id == orderId);
    }

    public Result<Order> Checkout(Guid cartId, string? discountCode = null)
    {
        var cart = _store.Carts.FirstOrDefault(c => c.Id == cartId);
        if (cart == null)
            return Result<Order>.Fail("Varukorgen finns inte.");

        if (cart.IsCheckedOut)
            return Result<Order>.Fail("Varukorgen är redan utcheckad.");

        if (cart.Items.Count == 0)
            return Result<Order>.Fail("Varukorgen är tom.");

        // Kontrollera att allt finns i lager innan vi skapar ordern
        foreach (var item in cart.Items)
        {
            var product = _store.Products.First(p => p.Id == item.ProductId);
            if (item.Quantity > product.Stock)
                return Result<Order>.Fail($"Det finns bara {product.Stock} st {product.Name} i lager.");
        }

        DiscountCode? discount = null;
        if (!string.IsNullOrWhiteSpace(discountCode))
        {
            discount = _store.DiscountCodes.FirstOrDefault(d =>
                string.Equals(d.Code, discountCode.Trim(), StringComparison.OrdinalIgnoreCase));
            if (discount == null)
                return Result<Order>.Fail("Rabattkoden är ogiltig.");
        }

        var order = new Order
        {
            Id = _store.NextOrderId(),
            CartId = cart.Id,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in cart.Items)
        {
            var product = _store.Products.First(p => p.Id == item.ProductId);
            product.Stock -= item.Quantity;

            order.Lines.Add(new OrderLine
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = item.Quantity
            });
        }

        order.Subtotal = order.Lines.Sum(l => l.UnitPrice * l.Quantity);

        if (discount != null)
        {
            var amount = discount.Type == DiscountType.Percent
                ? Math.Round(order.Subtotal * discount.Value / 100m, 2)
                : discount.Value;

            // The discount can never be larger than the price of the goods
            order.Discount = Math.Min(amount, order.Subtotal);
            order.DiscountCode = discount.Code;
        }

        // Shipping is based on the subtotal before discount
        order.Shipping = order.Subtotal >= 500 ? 0 : 49;
        order.Total = order.Subtotal - order.Discount + order.Shipping;

        cart.IsCheckedOut = true;
        _store.Orders.Add(order);

        return Result<Order>.Ok(order);
    }
}
