using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.Gamemanagement.Response;

public class GameProviderDTO
{
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonProperty("unique_id")]
    [JsonPropertyName("unique_id")]
    public string UniqueId { get; set; }

    [JsonProperty("is_live_game")]
    [JsonPropertyName("is_live_game")]
    public int IsLiveGame { get; set; }
}
