using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Sportsbook.Response;

public record AvailableSportsResponse
{
    [JsonPropertyName("SportId")]
    public int SportsId { get; set; }

    [JsonPropertyName("Name")]
    public string Name { get; set; }
}
