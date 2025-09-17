using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.CallbackResponse;

/// <summary>
/// Response model for allocating bonuses in the Bonus Engine.
/// Used by the /bonus-engine/callback/allocateBonus endpoint.
/// </summary>
public class BonusEngineCallbackAllocateBonusResponse
{
    /// <summary>
    /// A message describing the result of the operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }
}
