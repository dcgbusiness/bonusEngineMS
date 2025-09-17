using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for initiating a withdrawal request from a player's account.
/// Used with the /withdraw_request endpoint to handle the initial withdrawal request before processing.
/// </summary>
public class WithdrawRequestRequest : BaseRequest
{
    /// <summary>
    /// The amount the player is requesting to withdraw.
    /// </summary>
    [JsonProperty("requested_amount")]
    public required decimal RequestedAmount { get; set; }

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
}
