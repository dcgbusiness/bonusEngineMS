using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Gamemanagement.Model;

public class GameAgreegator
{
    [JsonPropertyName("id")]
    public GameAgreegatorId Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("gameProviders")]
    public ICollection<GameProvider> GameProviders { get; set; }

    [JsonPropertyName("gameProviderSlug")]
    public string GameAggregatorSlug { get; set; }
}
