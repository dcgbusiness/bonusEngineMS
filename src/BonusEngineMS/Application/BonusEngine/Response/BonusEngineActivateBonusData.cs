using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Data model containing wallet balance information after a bonus activation operation.
/// </summary>
public class BonusEngineActivateBonusData
{
    /// <summary>
    /// The unique identifier of the user who activated the bonus.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The updated balance in the player's real money wallet after bonus activation.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after bonus activation.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }
}
