using System.Text.Json;
using System.Text.Json.Serialization;

namespace BonusEngineMS.Utils;

public class DateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Unexpected token type: {reader.TokenType}");
        }

        string dateString = reader.GetString();
        if (
            DateTime.TryParse(
                dateString,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out DateTime result
            )
        )
        {
            return result.ToUniversalTime();
        }
        else
        {
            throw new JsonException($"Invalid date format: {dateString}");
        }
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
    }
}
