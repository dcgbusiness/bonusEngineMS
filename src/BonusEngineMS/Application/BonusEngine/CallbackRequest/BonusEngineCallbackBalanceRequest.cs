using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for retrieving balance information for a specific user.
/// Used with the /bonus-engine/callback/balance endpoint to get wallet balance details.
/// </summary>
public class BonusEngineBalanceRequest
{
    /// <summary>
    /// The unique identifier of the user whose balance information is being requested.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }
}
