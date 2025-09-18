using System.Text.Json;
using System.Text.Json.Serialization;
using Cart.Domain.Enums;

namespace Cart.Domain.Converters;

public sealed class VerifyValueJsonConverter : JsonConverter<VerifyValue>
{
    public override VerifyValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var stringValue = reader.GetString();
        
        return stringValue switch
        {
            "EqualThan" => VerifyValue.EqualThan,
            "LowerEqualThan" => VerifyValue.LowerEqualThan,
            "GreaterEqualThan" => VerifyValue.GreaterEqualThan,
            _ => throw new JsonException($"No se puede convertir '{stringValue}' a VerifyValue")
        };
    }

    public override void Write(Utf8JsonWriter writer, VerifyValue value, JsonSerializerOptions options)
    {
        var stringValue = value switch
        {
            VerifyValue.EqualThan => "EqualThan",
            VerifyValue.LowerEqualThan => "LowerEqualThan",
            VerifyValue.GreaterEqualThan => "GreaterEqualThan",
            _ => throw new JsonException($"No se puede convertir {value} a string")
        };
        
        writer.WriteStringValue(stringValue);
    }
}
