using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Gamemanagement.Model;

public class GameProvider
{
    [JsonPropertyName("id")]
    public GameProviderId Id { get; set; }

    [JsonPropertyName("gameAgreegatorId")]
    public GameAgreegatorId GameAgreegatorId { get; set; }

    [JsonPropertyName("gameAgreegator")]
    public GameAgreegator GameAgreegator { get; set; }

    [JsonPropertyName("games")]
    public ICollection<Game> Games { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("gameProviderSlug")]
    public string GameProviderSlug { get; set; }

    [JsonPropertyName("gameProviderStatus")]
    public GameProviderStatus GameProviderStatus { get; set; }
}
