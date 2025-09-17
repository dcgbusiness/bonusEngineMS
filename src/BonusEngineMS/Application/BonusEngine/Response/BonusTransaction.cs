using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Data model representing a bonus-related transaction.
/// Contains detailed information about bonus transactions including wallet amounts and status.
/// </summary>
public class BonusTransaction
{
    /// <summary>
    /// The unique identifier of the bonus transaction.
    /// </summary>
    [JsonPropertyName("_id")]
    [JsonProperty("_id")]
    public required string Id { get; set; }

    /// <summary>
    /// The identifier of the bonus associated with this transaction.
    /// </summary>
    [JsonPropertyName("bonus_id")]
    [JsonProperty("bonus_id")]
    public required string BonusId { get; set; }

    /// <summary>
    /// The type of bonus (e.g., welcome, deposit, free spins).
    /// </summary>
    [JsonPropertyName("bonus_type")]
    [JsonProperty("bonus_type")]
    public required string BonusType { get; set; }

    /// <summary>
    /// The campaign code associated with this bonus transaction.
    /// </summary>
    [JsonPropertyName("campaign_code")]
    [JsonProperty("campaign_code")]
    public required string CampaignCode { get; set; }

    /// <summary>
    /// The amount in the bonus wallet affected by this transaction.
    /// </summary>
    [JsonPropertyName("bonus_wallet_amount")]
    [JsonProperty("bonus_wallet_amount")]
    public required decimal BonusWalletAmount { get; set; }

    /// <summary>
    /// The amount of free spins in the wallet affected by this transaction.
    /// </summary>
    [JsonPropertyName("free_spin_wallet_amount")]
    [JsonProperty("free_spin_wallet_amount")]
    public required decimal FreeSpinWalletAmount { get; set; }

    /// <summary>
    /// The amount of free bets in the wallet affected by this transaction.
    /// </summary>
    [JsonPropertyName("free_bet_wallet_amount")]
    [JsonProperty("free_bet_wallet_amount")]
    public required decimal FreeBetWalletAmount { get; set; }

    /// <summary>
    /// The wagering amount required to complete the bonus requirements.
    /// </summary>
    [JsonPropertyName("wagering_amount")]
    [JsonProperty("wagering_amount")]
    public required decimal WageringAmount { get; set; }

    /// <summary>
    /// The current status of the bonus transaction (e.g., active, completed, expired).
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required string Status { get; set; }

    /// <summary>
    /// The date and time when the transaction was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    [JsonProperty("createdAt")]
    public required DateTime CreatedAt { get; set; }
}
