using System.Text.Json.Serialization;
using BonusEngineMS.Application.Wallet.WalletEnum;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.Wallet.WalletMicroserviceRequest;

/// <summary>
/// Request model for updating a bonus status and associated wallet balances.
/// Used with the BonusEngine/UpdateBonus wallet endpoint.
/// </summary>
public class WalletMicroserviceUpdateBonusCallbackRequest
{
    /// <summary>
    /// The unique identifier of the bonus transaction to update.
    /// </summary>
    [JsonPropertyName("bonusId")]
    [JsonProperty("bonusId")]
    public required string BonusId { get; set; }

    /// <summary>
    /// The unique identifier of the user whose bonus data is being updated.
    /// </summary>
    [JsonPropertyName("userId")]
    [JsonProperty("userId")]
    public required string UserId { get; set; }

    /// <summary>
    /// The new status of the bonus (e.g., EXPIRED, CANCELED, COMPLETED, LOST).
    /// </summary>
    [JsonPropertyName("bonusStatus")]
    [JsonProperty("bonusStatus")]
    public required WalletBonusStatus BonusStatus { get; set; }

    /// <summary>
    /// The current balance of the real money wallet after the update.
    /// </summary>
    [JsonPropertyName("realWalletBalance")]
    [JsonProperty("realWalletBalance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The current balance of the bonus wallet after the update.
    /// </summary>
    [JsonPropertyName("bonusWalletBalance")]
    [JsonProperty("bonusWalletBalance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The change in the real money wallet balance due to this update.
    /// </summary>
    [JsonPropertyName("realAmountChange")]
    [JsonProperty("realAmountChange")]
    public required decimal RealAmountChange { get; set; }

    /// <summary>
    /// The change in the bonus wallet balance due to this update.
    /// </summary>
    [JsonPropertyName("bonusAmountChange")]
    [JsonProperty("bonusAmountChange")]
    public required decimal BonusAmountChange { get; set; }
}
