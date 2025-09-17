using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for deposit operations.
/// Used to provide information about a processed deposit and updated wallet balances.
/// Associated endpoint: POST /deposit
/// </summary>
public class DepositResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the deposit result and updated balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required DepositData Data { get; set; }

    /// <summary>
    /// A message describing the result of the deposit operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Data model containing detailed information about a processed deposit.
/// </summary>
public class DepositData
{
    /// <summary>
    /// The unique identifier of the user who made the deposit.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The updated balance in the player's real money wallet after deposit.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after deposit.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }
}
