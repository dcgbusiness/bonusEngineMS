using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model for activating a bonus via microservice communication.
/// Used for internal communication between microservices to activate a player's bonus.
/// </summary>
public class MicroserviceActivateBonusRequest
{
    /// <summary>
    /// The unique identifier of the user/player for whom the bonus will be activated.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }

    /// <summary>
    /// The unique identifier of the bonus to be activated.
    /// </summary>
    [JsonPropertyName("bonus_id")]
    [JsonProperty("bonus_id")]
    public required string BonusId { get; set; }
}
