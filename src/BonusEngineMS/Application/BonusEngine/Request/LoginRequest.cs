using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for player login operations.
/// Used with the /login endpoint to authenticate players and retrieve their wallet balances.
/// </summary>
public class LoginRequest : BaseRequest
{
    /// <summary>
    /// The username of the player attempting to log in.
    /// </summary>
    [JsonProperty("username")]
    public required string Username { get; set; }

    /// <summary>
    /// The current balance in the player's real money wallet.
    /// </summary>
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The current balance in the player's bonus wallet.
    /// </summary>
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The deposit amount associated with this login, if applicable.
    /// </summary>
    [JsonProperty("deposit")]
    public required decimal Deposit { get; set; }

    /// <summary>
    /// The sport category associated with this login. Default is "all".
    /// </summary>
    [JsonProperty("sport")]
    public required string Sport { get; set; } = "all";

    /// <summary>
    /// The currency used for the player's transactions.
    /// </summary>
    [JsonProperty("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The payment provider used for deposits. Default is "all".
    /// </summary>
    [JsonProperty("payment_provider")]
    public required string PaymentProvider { get; set; } = "all";

    /// <summary>
    /// The device type the player is using to log in. Default is "all".
    /// </summary>
    [JsonProperty("device_type")]
    public required string DeviceType { get; set; } = "all";
}
