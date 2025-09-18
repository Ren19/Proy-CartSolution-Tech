namespace Cart.Domain.Models;

public sealed record ProductRule(
    long ProductId,
    string Name,
    decimal Price,
    List<GroupAttribute> GroupAttributes);
