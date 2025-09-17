using System.Text.Json.Serialization;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.CallbackRequest;

/// <summary>
/// Request model for allocating a bonus to a specific user.
/// Used in the bonus allocation process to assign bonus rewards to players.
/// </summary>
public class BonusEngineCallbackAllocateBonusRequest
{
    /// <summary>
    /// The unique identifier of the user to whom the bonus will be allocated.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The detailed bonus data to be allocated to the user.
    /// Contains all bonus parameters, restrictions, and rules.
    /// </summary>
    [JsonPropertyName("bonus_data")]
    [JsonProperty("bonus_data")]
    public required Bonus BonusData { get; set; }
}
