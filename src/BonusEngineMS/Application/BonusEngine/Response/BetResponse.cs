using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for bet placement operations.
/// Used to provide information about a placed bet and updated wallet balances.
/// Associated endpoint: POST /bet
/// </summary>
public class BetResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the bet placement result and updated balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required BetData Data { get; set; }

    /// <summary>
    /// A message describing the result of the bet placement operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Data model containing detailed information about a placed bet.
/// </summary>
public class BetData
{
    /// <summary>
    /// The unique identifier of the user who placed the bet.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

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
    /// The updated balance in the player's real money wallet after placing the bet.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after placing the bet.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// Timestamp when the bet was placed.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonProperty("timestamp")]
    public required string Timestamp { get; set; }
}
