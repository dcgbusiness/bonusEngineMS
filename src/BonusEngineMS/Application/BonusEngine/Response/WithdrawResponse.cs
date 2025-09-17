using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for withdrawal operations.
/// Used to provide information about a processed withdrawal and updated wallet balances.
/// Associated endpoint: POST /withdraw
/// </summary>
public class WithdrawResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the withdrawal result and updated balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required WithdrawData Data { get; set; }

    /// <summary>
    /// A message describing the result of the withdrawal operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Data model containing detailed information about a processed withdrawal.
/// </summary>
public class WithdrawData
{
    /// <summary>
    /// The unique identifier of the user who made the withdrawal.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The updated balance in the player's real money wallet after withdrawal.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after withdrawal.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The amount of real money that changed due to the withdrawal.
    /// </summary>
    [JsonPropertyName("real_amount_change")]
    [JsonProperty("real_amount_change")]
    public required decimal RealAmountChange { get; set; }

    /// <summary>
    /// The amount of bonus money that changed due to the withdrawal.
    /// </summary>
    [JsonPropertyName("bonus_amount_change")]
    [JsonProperty("bonus_amount_change")]
    public required decimal BonusAmountChange { get; set; }
}
