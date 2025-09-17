using System.Text.Json.Serialization;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for retrieving all available bonuses for a player.
/// Associated endpoints: GET /getall_User_bonus
/// </summary>
public class GetAvailableBonusesForPlayerRequest
{
    /// <summary>
    /// The client identifier for which to retrieve available bonuses.
    /// </summary>
    [JsonProperty("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// The project identifier for which to retrieve available bonuses.
    /// </summary>
    [JsonProperty("project_id")]
    public required string ProjectId { get; set; }

    /// <summary>
    /// The unique identifier of the user whose balance information is being requested.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }

    /// <summary>
    /// The type of bonus (e.g., welcome, deposit, login, code).
    /// </summary>
    [JsonPropertyName("bonus_type")]
    [JsonProperty("bonus_type")]
    public required string BonusType { get; set; }
}
