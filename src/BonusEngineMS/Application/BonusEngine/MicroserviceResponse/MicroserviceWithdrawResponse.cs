using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse;

/// <summary>
/// Response model containing information about a processed withdrawal operation.
/// </summary>
public class MicroserviceWithdrawResponse
{
    /// <summary>
    /// The amount that was withdrawn from the player's account.
    /// </summary>
    [JsonPropertyName("withdrawAmount")]
    [JsonProperty("withdrawAmount")]
    public required decimal WithdrawAmount { get; set; }

    /// <summary>
    /// The updated balance in the player's real money wallet after withdrawal.
    /// </summary>
    [JsonPropertyName("realWalletBalance")]
    [JsonProperty("realWalletBalance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// The updated balance in the player's bonus wallet after withdrawal.
    /// </summary>
    [JsonPropertyName("bonusWalletBalance")]
    [JsonProperty("bonusWalletBalance")]
    public required decimal BonusWalletBalance { get; set; }

    /// <summary>
    /// The amount of real money that changed due to the withdrawal.
    /// </summary>
    [JsonPropertyName("realAmountChange")]
    [JsonProperty("realAmountChange")]
    public required decimal RealAmountChange { get; set; }

    /// <summary>
    /// The amount of bonus money that changed due to the withdrawal.
    /// </summary>
    [JsonPropertyName("bonusAmountChange")]
    [JsonProperty("bonusAmountChange")]
    public required decimal BonusAmountChange { get; set; }
}
