using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for activating a bonus for a player.
/// Used with the /activate_bonus endpoint to enable a bonus on the player's account.
/// </summary>
public class ActivateBonusRequest : BaseRequest
{
    /// <summary>
    /// The unique identifier of the user's bonus to activate.
    /// </summary>
    [JsonProperty("userbonus_id")]
    public required string UserBonusId { get; set; }
}
