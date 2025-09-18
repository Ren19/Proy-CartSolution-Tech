namespace Cart.Domain.Entities;

public sealed record Cart(string Id, List<CartItem> Items, string Currency, decimal Subtotal);