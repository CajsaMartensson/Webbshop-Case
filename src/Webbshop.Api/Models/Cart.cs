namespace Webbshop.Api.Models;

public class Cart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public List<CartItem> Items { get; set; } = new();
    public bool IsCheckedOut { get; set; }
}

public class CartItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
