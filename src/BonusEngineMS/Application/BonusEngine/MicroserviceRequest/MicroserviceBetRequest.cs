using System.Text.Json.Serialization;
using BonusEngineMS.Domain.Shared;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Represents a request for a bet in the microservice.
/// This class is intended for debugging purposes only.
/// </summary>
[Obsolete("This class is intended for debugging purposes only. Do not use in production")]
public class MicroserviceBetRequest
{
    /// <summary>
    /// Gets or sets the unique identifier of the user placing the bet.
    /// </summary>
    /// <value>The user's unique identifier.</value>
    [JsonProperty("userId")]
    [JsonPropertyName("userId")]
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the internal identifier used for tracking the bet within the system.
    /// </summary>
    /// <value>The internal unique identifier for the bet transaction.</value>
    [JsonProperty("internalId")]
    [JsonPropertyName("internalId")]
    public Guid InternalId { get; set; }

    /// <summary>
    /// Gets or sets the external bet identifier, typically provided by the game provider.
    /// </summary>
    /// <value>The string identifier used to represent this bet in external systems.</value>
    [JsonProperty("betId")]
    [JsonPropertyName("betId")]
    public string BetId { get; set; }

    /// <summary>
    /// Gets or sets the total amount wagered in the bet (sum of real money and bonus money).
    /// </summary>
    /// <value>The decimal amount of total money wagered.</value>
    [JsonProperty("amountWagered")]
    [JsonPropertyName("amountWagered")]
    public decimal AmountWagered { get; set; }

    /// <summary>
    /// Gets or sets the real money amount wagered in the bet.
    /// </summary>
    /// <value>The decimal amount of real money wagered.</value>
    [JsonProperty("realMoneyAmountWagered")]
    [JsonPropertyName("realMoneyAmountWagered")]
    public decimal RealMoneyAmountWagered { get; set; }

    /// <summary>
    /// Gets or sets the bonus money amount wagered in the bet.
    /// </summary>
    /// <value>The decimal amount of bonus money wagered.</value>
    [JsonProperty("bonusMoneyAmountWagered")]
    [JsonPropertyName("bonusMoneyAmountWagered")]
    public decimal BonusMoneyAmountWagered { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the game.
    /// </summary>
    /// <value>The game's unique identifier.</value>
    [JsonProperty("gameId")]
    [JsonPropertyName("gameId")]
    public Guid GameId { get; set; }

    /// <summary>
    /// Gets or sets the slug identifier of the game provider.
    /// </summary>
    /// <value>A string representing the game provider's slug.</value>
    [JsonProperty("gameProviderSlug")]
    [JsonPropertyName("gameProviderSlug")]
    public string GameProviderSlug { get; set; }

    /// <summary>
    /// Gets or sets the current real money balance amount of the user.
    /// </summary>
    /// <value>The decimal amount of the user's real money balance.</value>
    [JsonProperty("realBalanceAmount")]
    [JsonPropertyName("realBalanceAmount")]
    public decimal RealBalanceAmount { get; set; }

    /// <summary>
    /// Gets or sets the current bonus money balance amount of the user.
    /// </summary>
    /// <value>The decimal amount of the user's bonus money balance.</value>
    [JsonProperty("bonusBalanceAmount")]
    [JsonPropertyName("bonusBalanceAmount")]
    public decimal BonusBalanceAmount { get; set; }

    /// <summary>
    /// Gets or sets the system clock information for the bet transaction.
    /// </summary>
    /// <value>The system clock object containing timestamp information.</value>
    [JsonProperty("systemClock")]
    [JsonPropertyName("systemClock")]
    public SystemClock SystemClock { get; set; }
}
