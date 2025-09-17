using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for retrieving all available bonuses for a player.
/// Used with the /getall_User_bonus endpoint.
/// </summary>
public class GetBonusesRequest
{
    /// <summary>
    /// The unique identifier of the player whose bonuses should be retrieved.
    /// </summary>

    [JsonPropertyName("playerId")]
    [JsonProperty("playerId")]
    public required Guid PlayerId { get; set; }
}
