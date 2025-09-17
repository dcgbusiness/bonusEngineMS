using System.Text.Json;
using System.Text.Json.Serialization;
using BonusEngineMS.Application.Gamemanagement.Model;

namespace BonusEngineMS.Infrastructure.External.Gamemanagement.Convertors;

public class GameAgreegatorIdConverter : JsonConverter<GameAgreegatorId>
{
    public override GameAgreegatorId Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected StartObject token");
        }

        Guid? idValue = null;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break; // Break the loop when the end of the object is reached.
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();
                if (propertyName == "value")
                {
                    reader.Read(); // Move to the value token
                    var value = reader.GetString();
                    idValue = new Guid(value);
                }
            }
        }

        if (!idValue.HasValue)
        {
            throw new JsonException(
                "The expected 'value' property was not found or not in the expected format."
            );
        }

        return new GameAgreegatorId(idValue.Value.ToString());
    }

    public override void Write(
        Utf8JsonWriter writer,
        GameAgreegatorId value,
        JsonSerializerOptions options
    )
    {
        writer.WriteStartObject();
        writer.WriteString("value", value.Value.ToString());
        writer.WriteEndObject();
    }
}
