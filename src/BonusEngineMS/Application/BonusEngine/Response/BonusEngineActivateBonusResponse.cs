using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for bonus activation operations.
/// Used to return wallet balance information after activating a bonus.
/// Associated endpoints: POST /applyCode
/// </summary>
public class BonusEngineActivateBonusResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the bonus activation operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// The detailed data about the activated bonus and updated wallet balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required BonusEngineActivateBonusData Data { get; set; }
}
