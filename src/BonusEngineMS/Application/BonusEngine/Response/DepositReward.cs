using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Data model representing deposit reward details for bonus campaigns.
/// Used within bonus campaign information to specify deposit-related reward rules.
/// </summary>
public class DepositReward
{
    /// <summary>
    /// The deposit number or identifier this reward applies to.
    /// </summary>
    [JsonPropertyName("deposit")]
    [JsonProperty("deposit")]
    public required string Deposit { get; set; }

    /// <summary>
    /// The percentage of the deposit amount to be awarded as bonus.
    /// </summary>
    [JsonPropertyName("percent_of_deposit")]
    [JsonProperty("percent_of_deposit")]
    public required string PercentOfDeposit { get; set; }
}
