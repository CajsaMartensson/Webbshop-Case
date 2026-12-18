namespace Webbshop.Api.Models;

public class DiscountCode
{
    public string Code { get; set; } = "";
    public DiscountType Type { get; set; }
    public decimal Value { get; set; } // 20 = 20 % or 20 kr, depending on Type
}

public enum DiscountType
{
    Percent,
    FixedAmount
}