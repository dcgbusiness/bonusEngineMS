using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for bet result processing operations.
/// Used to provide information about processed bet results and updated wallet balances.
/// Associated endpoint: POST /betResult
/// </summary>
public class BetResultResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the bet result processing and updated balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required BetResultData Data { get; set; }

    /// <summary>
    /// A message describing the result of the bet result processing operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Data model containing detailed information about a processed bet result.
/// </summary>
public class BetResultData
{
    /// <summary>
    /// The unique identifier of the bet.
    /// </summary>
    [JsonPropertyName("bet_id")]
    [JsonProperty("bet_id")]
    public required string BetId { get; set; }

    /// <summary>
    /// The internal identifier of the bet.
    /// </summary>
    [JsonPropertyName("internal_bet_id")]
    [JsonProperty("internal_bet_id")]
    public required string InternalBetId { get; set; }

    /// <summary>
    /// The updated balance in the player's real money wallet after processing the bet result.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after processing the bet result.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The amount of real money that changed due to the bet result.
    /// </summary>
    [JsonPropertyName("real_amount_change")]
    [JsonProperty("real_amount_change")]
    public required decimal RealAmountChange { get; set; }

    /// <summary>
    /// The amount of bonus money that changed due to the bet result.
    /// </summary>
    [JsonPropertyName("bonus_amount_change")]
    [JsonProperty("bonus_amount_change")]
    public required decimal BonusAmountChange { get; set; }

    /// <summary>
    /// The amount that contributes to wagering requirements from this bet result.
    /// </summary>
    [JsonPropertyName("wagering_amount")]
    [JsonProperty("wagering_amount")]
    public required decimal WageringAmount { get; set; }

    /// <summary>
    /// Timestamp when the bet result was processed.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonProperty("timestamp")]
    public required string Timestamp { get; set; }
}
