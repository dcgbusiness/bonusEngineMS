using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse.WalletResponse;

/// <summary>
/// Response from the wallet microservice containing player wallet and balance information.
/// Endpoint: /wm/api/Microservice/Players/{{playerId}}/BonusEngine/LoginInfo
/// </summary>
public class WalletMicroserviceLoginInfoResponse
{
    /// <summary>
    /// Gets or sets the real money balance in the player's wallet.
    /// </summary>
    [JsonPropertyName("realWalletBalance")]
    public decimal RealWalletBalance { get; set; }

    /// <summary>
    /// Gets or sets the bonus money balance in the player's wallet.
    /// </summary>
    [JsonPropertyName("bonusWalletBalance")]
    public decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// Gets or sets the amount deposited by the player.
    /// </summary>
    [JsonPropertyName("depositAmount")]
    public decimal DepositAmount { get; set; }

    /// <summary>
    /// Gets or sets the currency code for the wallet balances.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; }
}
