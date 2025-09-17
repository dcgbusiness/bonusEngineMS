using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for updating bet results.
/// Used with the /betResult endpoint to process bet results.
/// </summary>
public class UpdateBetResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the bonus activation operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; } = null!;

    /// <summary>
    /// Additional data including user and wallet information.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public UpdateBetResponseData? Data { get; set; }
}

/// <summary>
/// Contains user and wallet balance information for bet result updates.
/// </summary>
public class UpdateBetResponseData
{
    /// <summary>
    /// The unique identifier for the user.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The balance of the user's real money wallet.
    /// </summary>
    [JsonPropertyName("real_wallet_balance")]
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The balance of the user's bonus wallet.
    /// </summary>
    [JsonPropertyName("bonus_wallet_balance")]
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }
}
