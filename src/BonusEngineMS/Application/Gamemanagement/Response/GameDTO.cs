using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.Gamemanagement.Response;

public class GameDTO
{
    [JsonProperty("provider_unique_id")]
    [JsonPropertyName("provider_unique_id")]
    public string ProviderUniqueId { get; set; }

    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonProperty("unique_id")]
    [JsonPropertyName("unique_id")]
    public string UniqueId { get; set; }

    [JsonProperty("free_spin")]
    [JsonPropertyName("free_spin")]
    public int FreeSpin { get; set; }
}
