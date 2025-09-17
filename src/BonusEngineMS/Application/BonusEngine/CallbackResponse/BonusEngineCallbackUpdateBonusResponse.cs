using System.Text.Json.Serialization;
using BonusEngineMS.Application.BonusEngine.CallbackResponse;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.CallbackResponse;

/// <summary>
/// Response model for updating bonus information in the Bonus Engine.
/// Associated endpoints: bonus-engine/callback/updateBonus
/// </summary>
public class BonusEngineCallbackUpdateBonusResponse
{
    /// <summary>
    /// The detailed data of the user's balance information.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required BonusEngineCallbackDataResponse Data { get; set; }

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
