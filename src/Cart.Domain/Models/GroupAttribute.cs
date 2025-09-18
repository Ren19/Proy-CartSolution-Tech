namespace Cart.Domain.Models;

public sealed record GroupAttribute(
    string GroupAttributeId,
    GroupAttributeType GroupAttributeType,
    string Description,
    QuantityInformation QuantityInformation,
    List<AttributeRule> Attributes,
    int Order);
