using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse.WalletResponse;

/// <summary>
/// Response from the wallet microservice for /wm/api/Microservice/BonusEngine/{{userId}}/Balance
/// </summary>
public class WalletMicroserviceBalanceResponse
{
    /// <summary>
    /// Gets or sets the user ID.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the username.
    /// </summary>
    [JsonPropertyName("username")]
    [JsonProperty("username")]
    public required string? Username { get; set; }

    /// <summary>
    /// Gets or sets the real wallet balance.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// Gets or sets the bonus wallet balance.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonProperty("timestamp")]
    public required string Timestamp { get; set; }
}
