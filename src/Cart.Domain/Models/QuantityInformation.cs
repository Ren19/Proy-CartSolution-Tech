using System.Text.Json.Serialization;
using Cart.Domain.Converters;
using Cart.Domain.Enums;

namespace Cart.Domain.Models;

public sealed record QuantityInformation(
    int GroupAttributeQuantity,
    bool ShowPricePerProduct,
    bool IsShown,
    bool IsEditable,
    bool IsVerified,
    [property: JsonConverter(typeof(VerifyValueJsonConverter))]
    VerifyValue VerifyValue);
