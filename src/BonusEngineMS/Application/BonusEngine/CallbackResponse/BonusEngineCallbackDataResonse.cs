using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.CallbackResponse;

/// <summary>
/// Response model for bonus engine callback operations.
/// Contains detailed user account information including wallet balances.
/// Associated endpoints: POST /bonus-engine/callback/balance, POST /bonus-engine/callback/updateBonus, POST /bonus-engine/callback/bonusAllocation
/// </summary>
public record BonusEngineCallbackDataResponse
{
    /// <summary>
    /// The unique identifier of the user.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The username of the player.
    /// May be null in some responses.
    /// </summary>
    [JsonPropertyName("username")]
    [JsonProperty("username")]
    public string? Username { get; set; }

    /// <summary>
    /// The current balance in the player's real money wallet.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The current balance in the player's bonus wallet.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The timestamp when the response was generated.
    /// Format is implementation-specific and should be used for logging and auditing.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonProperty("timestamp")]
    public required string Timestamp { get; set; }
}
