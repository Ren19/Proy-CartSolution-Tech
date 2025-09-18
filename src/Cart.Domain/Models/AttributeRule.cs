namespace Cart.Domain.Models;

public sealed record AttributeRule(
    long ProductId,
    long AttributeId,
    string Name,
    int DefaultQuantity,
    int MaxQuantity,
    decimal PriceImpactAmount,
    bool IsRequired,
    long? NegativeAttributeId,
    int Order,
    string StatusId,
    string? UrlImage);
