using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RepairShop.Api.Common;

/// <summary>
/// Fechas de entrada siempre a UTC, nunca 500 por formato:
/// con offset ("2026-12-31T12:00:00-06:00") se convierte; con Z se respeta;
/// sin zona o solo fecha ("2026-12-31") se interpreta como UTC.
/// Antes, un DateTime Kind=Unspecified contra timestamptz de Postgres tronaba con 500.
/// </summary>
public sealed class UtcDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            var text = reader.GetString();
            if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dto))
                return dto.UtcDateTime;
            throw new JsonException($"La fecha '{text}' no es válida. Usa formato ISO, ej: 2026-12-31T12:00:00Z.");
        }
        throw new JsonException("La fecha debe ser texto en formato ISO, ej: 2026-12-31T12:00:00Z.");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        var utc = value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
        writer.WriteStringValue(utc.ToString("yyyy-MM-ddTHH:mm:ss.fffffffZ", CultureInfo.InvariantCulture));
    }
}

public sealed class NullableUtcDateTimeConverter : JsonConverter<DateTime?>
{
    private static readonly UtcDateTimeConverter Inner = new();

    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType == JsonTokenType.Null ? null : Inner.Read(ref reader, typeof(DateTime), options);

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value is null) writer.WriteNullValue();
        else Inner.Write(writer, value.Value, options);
    }
}
