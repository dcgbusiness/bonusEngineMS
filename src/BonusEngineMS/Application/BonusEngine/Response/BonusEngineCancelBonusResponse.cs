using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for bonus cancellation operations.
/// Used with bonus cancellation endpoints to return the updated wallet balances after bonus cancellation.
/// Associated endpoints: POST /withdraw
/// </summary>
public class BonusEngineCancelBonusResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the bonus cancellation operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// The detailed data about the updated wallet balances after bonus cancellation.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required BonusEngineCancelBonusData Data { get; set; }
}
