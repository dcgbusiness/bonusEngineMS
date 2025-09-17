using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for directly allocating a bonus to a player.
/// </summary>
public class BonusEngineDirectBonusAllocationRequest : BaseRequest
{
    /// <summary>
    /// The bonus code to apply
    /// </summary>
    [JsonProperty("campaign_code")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The amount of the bonus to allocate
    /// </summary>
    [JsonProperty("amount")]
    public decimal Amount { get; set; }
}
