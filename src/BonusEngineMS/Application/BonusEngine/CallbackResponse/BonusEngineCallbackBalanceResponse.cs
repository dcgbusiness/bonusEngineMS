using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.CallbackResponse;

/// <summary>
/// Response model for balance-related operations in the Bonus Engine.
/// Used by various endpoints to return wallet balance information.
/// Associated endpoints: POST /login, POST /deposit, POST /withdraw, POST /bet, POST /betResult
/// </summary>
public class BonusEngineCallbackBalanceResponse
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
