using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model for cancelling a bonus via microservice communication.
/// Used for internal communication between microservices to cancel a player's bonus.
/// </summary>
public class MicroserviceCancelBonusRequest
{
    /// <summary>
    /// The unique identifier of the user/player whose bonus will be cancelled.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }

    /// <summary>
    /// The unique identifier of the bonus to be cancelled.
    /// </summary>
    [JsonPropertyName("bonus_id")]
    [JsonProperty("bonus_id")]
    public required string BonusId { get; set; }
}
