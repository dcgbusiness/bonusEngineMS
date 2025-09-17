using System.Text.Json.Serialization;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for a list of available bonuses for a player. The campaign_code is the bonus code used throughout the bonus system.
/// Used to return a list of available bonuses for a specific player.
/// Associated endpoints: GET /getall_User_bonus
/// </summary>
public class GetAvailableBonusesForPlayerResponse
{
    /// <summary>
    /// The detailed data containing the player's available bonuses.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required List<Campaign?>? Data { get; set; }

    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the operation to retrieve player bonuses.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}
