using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for login operations.
/// Used to provide information about a successful player login and their wallet balances.
/// Associated endpoint: POST /login
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the user and their wallet balances.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required LoginData Data { get; set; }

    /// <summary>
    /// A message describing the result of the login operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Contains user identification and wallet balance information.
/// </summary>
public class LoginData
{
    /// <summary>
    /// The unique identifier for the logged-in user.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }

    /// <summary>
    /// The real money balance in the user's wallet.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The bonus money balance in the user's wallet.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public decimal BonusWalletBalance { get; set; }
}
