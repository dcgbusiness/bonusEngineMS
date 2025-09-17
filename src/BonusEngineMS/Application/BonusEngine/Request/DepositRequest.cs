using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for processing player deposits.
/// Used with the /deposit endpoint to update wallet balances after a deposit is made.
/// </summary>
public class DepositRequest : BaseRequest
{
    /// <summary>
    /// The currency code used for the deposit transaction.
    /// </summary>
    [JsonProperty("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The payment provider used to process the deposit.
    /// </summary>
    [JsonProperty("payment_provider")]
    public required string PaymentProvider { get; set; }

    /// <summary>
    /// The amount being deposited into the player's account.
    /// </summary>
    [JsonProperty("deposit")]
    public required decimal Deposit { get; set; }

    /// <summary>
    /// Bonus campaign code to apply with this deposit, if applicable.
    /// </summary>
    [JsonProperty("campaign_code")]
    public required string CampaignCode { get; set; }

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
