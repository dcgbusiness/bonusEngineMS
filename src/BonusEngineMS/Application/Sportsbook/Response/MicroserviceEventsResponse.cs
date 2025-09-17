using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Sportsbook.Response;

public record MicroserviceEventsResponse
{
    [JsonPropertyName("EventId")]
    public int EventId { get; set; }

    [JsonPropertyName("EventName")]
    public string EventName { get; set; }
}
