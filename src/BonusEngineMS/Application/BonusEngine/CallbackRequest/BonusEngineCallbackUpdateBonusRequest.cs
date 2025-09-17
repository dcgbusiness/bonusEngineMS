using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for updating a bonus status and associated wallet balances.
/// Used with the /bonus-engine/callback/updateBonus endpoint to update bonus status.
/// </summary>
public class BonusEngineUpdateBonusCallbackRequest
{
    /// <summary>
    /// The unique identifier of the bonus transaction to update.
    /// </summary>
    [JsonPropertyName("bonus_id")]
    [JsonProperty("bonus_id")]
    public required string BonusId { get; set; }

    /// <summary>
    /// The unique identifier of the user whose bonus data is being updated.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The new status of the bonus (e.g., EXPIRED, CANCELED, COMPLETED, LOST).
    /// </summary>
    [JsonPropertyName("bonus_status")]
    [JsonProperty("bonus_status")]
    public required string BonusStatus { get; set; }

    /// <summary>
    /// The current balance of the real money wallet after the update.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The current balance of the bonus wallet after the update.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The change in the real money wallet balance due to this update.
    /// </summary>
    [JsonPropertyName("real_amount_change")]
    [JsonProperty("real_amount_change")]
    public required decimal RealAmountChange { get; set; }

    /// <summary>
    /// The change in the bonus wallet balance due to this update.
    /// </summary>
    [JsonPropertyName("bonus_amount_change")]
    [JsonProperty("bonus_amount_change")]
    public required decimal BonusAmountChange { get; set; }
}
