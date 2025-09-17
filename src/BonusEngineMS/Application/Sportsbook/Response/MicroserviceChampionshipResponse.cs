using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Sportsbook.Response;

public record MicroserviceChampionshipResponse
{
    [JsonPropertyName("championshipId")]
    public int ChampionshipId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}
