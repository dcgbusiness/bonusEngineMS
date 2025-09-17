using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model to check the risk assessment for a withdrawal operation.
/// </summary>
public class MicroserviceWithdrawRiskAssessmentRequest
{
    /// <summary>
    /// The unique identifier of the user/player whose bonus will be cancelled.
    /// </summary>
    [JsonPropertyName("playerId")]
    [JsonProperty("playerId")]
    public required Guid PlayerId { get; set; }

    /// <summary>
    /// The amount to be withdrawn from the player's account.
    /// </summary>
    [JsonPropertyName("requestedAmount")]
    [JsonProperty("requestedAmount")]
    public required decimal RequestedAmount { get; set; }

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
