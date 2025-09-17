using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for withdrawing funds from a player's account.
/// Used with the /withdraw endpoint to process withdrawals.
/// </summary>
public class WithdrawRequest : BaseRequest
{
    /// <summary>
    /// The amount to withdraw from the player's account.
    /// </summary>
    [JsonProperty("withdraw_amount")]
    public required decimal WithdrawAmount { get; set; }

    /// <summary>
    /// Flag indicating whether to cancel the bonus (1 = true, 0 = false).
    /// </summary>
    [JsonProperty("cancel_bonus")]
    public required int CancelBonus { get; set; }

    /// <summary>
    /// Flag indicating whether to cancel the withdrawal (1 = true, 0 = false).
    /// </summary>
    [JsonProperty("cancel_withdraw")]
    public required int CancelWithdraw { get; set; }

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
