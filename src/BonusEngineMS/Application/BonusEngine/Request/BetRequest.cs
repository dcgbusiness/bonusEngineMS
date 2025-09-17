using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for placing a bet.
/// Used with the /bet endpoint to process bet placement and update wallet balances.
/// </summary>
public class BetRequest : BaseRequest
{
    /// <summary>
    /// Internal system identifier for the bet.
    /// </summary>
    [JsonProperty("internal_bet_id")]
    public required Guid InternalBetId { get; set; }

    /// <summary>
    /// External identifier for the bet.
    /// </summary>
    [JsonProperty("bet_id")]
    public required string BetId { get; set; }

    /// <summary>
    /// Product type (e.g., "casino", "sports").
    /// </summary>
    [JsonProperty("product_type")]
    public required string ProductType { get; set; }

    /// <summary>
    /// Type of bet being placed (e.g., "normal", "free").
    /// </summary>
    [JsonProperty("bet_type")]
    public required string BetType { get; set; }

    /// <summary>
    /// Amount of real money being bet.
    /// </summary>
    [JsonProperty("real_bet_amount")]
    public required decimal RealBetAmount { get; set; }

    /// <summary>
    /// Amount of bonus money being bet.
    /// </summary>
    [JsonProperty("bonus_bet_amount")]
    public required decimal BonusBetAmount { get; set; }

    /// <summary>
    /// Identifier of the provider (game provider or sportsbook).
    /// </summary>
    [JsonProperty("provider_id")]
    public required string ProviderId { get; set; }

    /// <summary>
    /// Identifier of the game the bet is placed on.
    /// </summary>
    [JsonProperty("game_id")]
    public required string GameId { get; set; }

    /// <summary>
    /// Identifier of the sport, if applicable.
    /// </summary>
    [JsonProperty("sport_id")]
    public required string? SportId { get; set; }

    /// <summary>
    /// Identifier of the event being bet on.
    /// </summary>
    [JsonProperty("event_id")]
    public required string? EventId { get; set; }

    /// <summary>
    /// Identifier of the league the event belongs to.
    /// </summary>
    [JsonProperty("league_id")]
    public required string? LeagueId { get; set; }

    /// <summary>
    /// Identifier of the market being bet on.
    /// </summary>
    [JsonProperty("market_id")]
    public required string? MarketId { get; set; }

    /// <summary>
    /// The odds for the bet.
    /// </summary>
    [JsonProperty("odds")]
    public required string? Odds { get; set; }

    /// <summary>
    /// Type of ticket (e.g., "live", "pre-match").
    /// </summary>
    [JsonProperty("ticket")]
    public required string? Ticket { get; set; }

    /// <summary>
    /// Current balance in the player's real money wallet.
    /// </summary>
    [JsonProperty("real_wallet_balance")]
    public required decimal RealWalletBalance { get; set; }

    /// <summary>
    /// Current balance in the player's bonus wallet.
    /// </summary>
    [JsonProperty("bonus_wallet_balance")]
    public required decimal BonusWalletBalance { get; set; }
}
