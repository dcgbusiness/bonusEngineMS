using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model to process a withdrawal after risk assessment.
/// </summary>
public class MicroserviceWithdrawRequest
{
    /// <summary>
    /// The unique identifier of the player requesting the withdrawal.
    /// </summary>
    [JsonPropertyName("playerId")]
    [JsonProperty("playerId")]
    public required Guid PlayerId { get; set; }

    /// <summary>
    /// The amount to withdraw from the player's account.
    /// </summary>
    [JsonPropertyName("withdrawAmount")]
    [JsonProperty("withdrawAmount")]
    public required decimal WithdrawAmount { get; set; }

    /// <summary>
    /// Indicates whether to cancel bonuses when processing this withdrawal.
    /// </summary>
    [JsonPropertyName("cancelBonus")]
    [JsonProperty("cancelBonus")]
    public required bool CancelBonus { get; set; }

    /// <summary>
    /// The current balance in the player's real wallet.
    /// </summary>
    [JsonPropertyName("realWalletBalance")]
    [JsonProperty("realWalletBalance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The current balance in the player's bonus wallet.
    /// </summary>
    [JsonPropertyName("bonusWalletBalance")]
    [JsonProperty("bonusWalletBalance")]
    public required decimal BonusWalletBalance { get; set; }
}
