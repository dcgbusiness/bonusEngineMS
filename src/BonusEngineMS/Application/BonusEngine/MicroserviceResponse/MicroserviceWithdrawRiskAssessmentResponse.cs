using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse;

/// <summary>
/// Response model containing the risk assessment information for a withdrawal request,
/// including details about potential bonus cancellation implications.
/// </summary>
public class MicroserviceWithdrawRiskAssessmentResponse
{
    /// <summary>
    /// The amount initially requested for withdrawal by the user.
    /// </summary>
    [JsonPropertyName("requestedAmount")]
    [JsonProperty("requestedAmount")]
    public required decimal RequestedAmount { get; set; }

    /// <summary>
    /// The maximum amount that can be withdrawn without triggering a bonus cancellation.
    /// </summary>
    [JsonPropertyName("maxWithdrawWithoutCancelBonus")]
    [JsonProperty("maxWithdrawWithoutCancelBonus")]
    public required decimal MaxWithdrawWithoutCancelBonus { get; set; }

    /// <summary>
    /// Indicates whether a bonus cancellation is required for the requested withdrawal.
    /// Value of 1 means bonus cancellation is required, 0 means it's not.
    /// </summary>
    [JsonPropertyName("requireBonusCancel")]
    [JsonProperty("requireBonusCancel")]
    public required bool RequireBonusCancel { get; set; }

    /// <summary>
    /// The actual amount that would be lost if the withdrawal proceeds with bonus cancellation.
    /// </summary>
    [JsonPropertyName("realLostAmount")]
    [JsonProperty("realLostAmount")]
    public required decimal RealLostAmount { get; set; }

    /// <summary>
    /// The bonus amount that would be forfeited if the withdrawal proceeds with bonus cancellation.
    /// </summary>
    [JsonPropertyName("bonusLostAmount")]
    [JsonProperty("bonusLostAmount")]
    public required decimal BonusLostAmount { get; set; }
}
