using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for cancelling an active bonus for a player.
/// Used with the /cancel_bonus endpoint to invalidate a bonus and remove it from the player's account.
/// </summary>
public class CancelBonusRequest : BaseRequest
{
    /// <summary>
    /// The unique identifier of the user's bonus to be cancelled.
    /// </summary>
    [JsonProperty("userbonus_id")]
    public required string UserBonusId { get; set; }
}
