namespace Cart.Domain.Entities;

public sealed record CartItem(long ProductId, int Quantity, decimal UnitPrice, decimal Subtotal, List<GroupSelection> Groups);
