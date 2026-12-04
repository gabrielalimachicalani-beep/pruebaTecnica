using System.Text.Json;
using System.Text.Json.Serialization;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Api.Converters;

/// <summary>
/// Lee la moneda desde el JSON. Acepta Bolivianos/BOB y Dolares/Dólares/USD (sin distinguir mayúsculas).
/// Rechaza números y cualquier otro valor.
/// </summary>
public sealed class MonedaJsonConverter : JsonConverter<Moneda>
{
    public override Moneda Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException("La moneda debe enviarse como texto.");

        var original = reader.GetString();

        return original?.Trim().ToUpperInvariant() switch
        {
            "BOLIVIANOS" or "BOB" => Moneda.Bolivianos,
            "DOLARES" or "DÓLARES" or "USD" => Moneda.Dolares,
            _ => throw new JsonException($"Moneda no soportada: '{original}'.")
        };
    }

    public override void Write(Utf8JsonWriter writer, Moneda value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}