using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for updating the status and outcome of a bet.
/// Used with the /betResult endpoint to process bet results.
/// </summary>
public class UpdateBetRequest : BaseRequest
{
    /// <summary>
    /// External identifier of the bet.
    /// </summary>
    [JsonProperty("bet_id")]
    public required string BetId { get; set; }

    /// <summary>
    /// Internal system identifier of the bet.
    /// </summary>
    [JsonProperty("internal_bet_id")]
    public required Guid InternalBetId { get; set; }

    /// <summary>
    /// The total amount won from the bet.
    /// </summary>
    [JsonProperty("total_win_amount")]
    public required decimal TotalWinAmount { get; set; }

    /// <summary>
    /// The amount won from real money.
    /// </summary>
    [JsonProperty("real_win_amount")]
    public required decimal RealWinAmount { get; set; }

    /// <summary>
    /// The amount won from bonus money.
    /// </summary>
    [JsonProperty("bonus_win_amount")]
    public required decimal BonusWinAmount { get; set; }

    /// <summary>
    /// The actual amount won from the bet.
    /// </summary>
    [JsonProperty("actual_win_amount")]
    public required decimal ActualWinAmount { get; set; }

    /// <summary>
    /// Indicates if the bet is a win (1) or loss (0).
    /// </summary>
    [JsonProperty("isWin")]
    public required int IsWin { get; set; }

    /// <summary>
    /// Indicates if this is a resettlement of a previously settled bet (1) or not (0).
    /// </summary>
    [JsonProperty("isResettle")]
    public required int IsResettle { get; set; }

    /// <summary>
    /// Indicates if the bet is being unsettled (1) or not (0).
    /// </summary>
    [JsonProperty("isUnsettle")]
    public required int IsUnsettle { get; set; }

    /// <summary>
    /// Indicates if the bet is being rolled back (1) or not (0).
    /// </summary>
    [JsonProperty("isRollback")]
    public required int IsRollback { get; set; }

    /// <summary>
    /// The timestamp when the bet result was determined.
    /// </summary>
    [JsonProperty("result_time")]
    public required string ResultTime { get; set; }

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
