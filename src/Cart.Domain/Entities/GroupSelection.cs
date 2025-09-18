namespace Cart.Domain.Entities;

public sealed record GroupSelection(string GroupAttributeId, List<AttributeSelection> Attributes);
