using System;
using System.Text.Json.Serialization;
using BonusEngineMS.Domain.Shared;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Represents a bet result request model for internal microservice communication.
/// Contains all necessary information about a processed bet result.
/// </summary>
[Obsolete("This class is intended for debugging purposes only. Do not use in production")]
public class MicroserviceBetResultRequest
{
    /// <summary>
    /// Gets or sets the unique identifier of the user who placed the bet.
    /// </summary>
    [JsonProperty("userId")]
    [JsonPropertyName("userId")]
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the internal identifier for the bet transaction.
    /// </summary>
    [JsonProperty("internalId")]
    [JsonPropertyName("internalId")]
    public Guid InternalId { get; set; }

    /// <summary>
    /// Gets or sets the external bet identifier as provided by the game provider.
    /// </summary>
    [JsonProperty("betId")]
    [JsonPropertyName("betId")]
    public string BetId { get; set; }

    /// <summary>
    /// Gets or sets the total bet amount (real money + bonus money).
    /// </summary>
    [JsonProperty("amount")]
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the amount of real money used for this bet.
    /// </summary>
    [JsonProperty("realMoneyAmount")]
    [JsonPropertyName("realMoneyAmount")]
    public decimal RealMoneyAmount { get; set; }

    /// <summary>
    /// Gets or sets the amount of bonus money used for this bet.
    /// </summary>
    [JsonProperty("bonusMoneyAmount")]
    [JsonPropertyName("bonusMoneyAmount")]
    public decimal BonusMoneyAmount { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier of the game on which the bet was placed.
    /// </summary>
    [JsonProperty("gameId")]
    [JsonPropertyName("gameId")]
    public Guid GameId { get; set; }

    /// <summary>
    /// Gets or sets the game provider slug/identifier.
    /// </summary>
    [JsonProperty("gameProviderSlug")]
    [JsonPropertyName("gameProviderSlug")]
    public string GameProviderSlug { get; set; }

    /// <summary>
    /// Gets or sets the remaining real money balance after the bet was processed.
    /// </summary>
    [JsonProperty("realBalanceAmount")]
    [JsonPropertyName("realBalanceAmount")]
    public decimal RealBalanceAmount { get; set; }

    /// <summary>
    /// Gets or sets the remaining bonus money balance after the bet was processed.
    /// </summary>
    [JsonProperty("bonusBalanceAmount")]
    [JsonPropertyName("bonusBalanceAmount")]
    public decimal BonusBalanceAmount { get; set; }

    /// <summary>
    /// Gets or sets the system clock information providing timing details for the transaction.
    /// </summary>
    [JsonProperty("systemClock")]
    [JsonPropertyName("systemClock")]
    public SystemClock SystemClock { get; set; }

    /// <summary>
    /// Gets or sets the unique identifier for this bet result request.
    /// </summary>
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this bet result was created.
    /// </summary>
    [JsonProperty("created")]
    [JsonPropertyName("created")]
    public DateTime Created { get; set; }

    /// <summary>
    /// Gets or sets the name of the event that triggered this bet result.
    /// </summary>
    [JsonProperty("eventName")]
    [JsonPropertyName("eventName")]
    public string EventName { get; set; }
}
