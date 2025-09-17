using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.SharedContract;

/// <summary>
/// Data model representing detailed bonus information for a player.
/// Used within responses for bonus-related operations to provide information about player bonuses.
/// Associated endpoints: POST /bonus-engine/callback/bonusAllocation
/// </summary>
public class Bonus
{
    /// <summary>
    /// The unique identifier of the bonus.
    /// </summary>
    [JsonProperty("_id")]
    [JsonPropertyName("_id")]
    public string Id { get; set; }

    /// <summary>
    /// The unique identifier of the user to whom this bonus belongs.
    /// </summary>
    [JsonProperty("user_id")]
    [JsonPropertyName("user_id")]
    public string UserId { get; set; }

    /// <summary>
    /// The username of the user who owns this bonus.
    /// </summary>
    [JsonProperty("username")]
    [JsonPropertyName("username")]
    public string Username { get; set; }

    /// <summary>
    /// The product type associated with this bonus (e.g., casino, sports).
    /// </summary>
    [JsonProperty("product_type")]
    [JsonPropertyName("product_type")]
    public string? ProductType { get; set; }

    /// <summary>
    /// The number of free spins provided with this bonus.
    /// </summary>
    [JsonProperty("amount_of_spins")]
    [JsonPropertyName("amount_of_spins")]
    public int? AmountOfSpins { get; set; }

    /// <summary>
    /// The type of bet, spin, or hand associated with this bonus.
    /// </summary>
    [JsonProperty("bet_spin_hand_type")]
    [JsonPropertyName("bet_spin_hand_type")]
    public string? BetSpinHandType { get; set; }

    /// <summary>
    /// The minimum bet, spin, or hand value required for this bonus.
    /// </summary>
    [JsonProperty("min_of_bet_spin_hand")]
    [JsonPropertyName("min_of_bet_spin_hand")]
    public int? MinOfBetSpinHand { get; set; }

    /// <summary>
    /// The maximum bet, spin, or hand value allowed for this bonus.
    /// </summary>
    [JsonProperty("max_of_bet_spin_hand")]
    [JsonPropertyName("max_of_bet_spin_hand")]
    public int? MaxOfBetSpinHand { get; set; }

    /// <summary>
    /// The minimum percentage of bet, spin, or hand value required for this bonus.
    /// </summary>
    [JsonProperty("min_percent_bet_spin_hand")]
    [JsonPropertyName("min_percent_bet_spin_hand")]
    public int? MinPercentBetSpinHand { get; set; }

    /// <summary>
    /// The maximum percentage of bet, spin, or hand value allowed for this bonus.
    /// </summary>
    [JsonProperty("max_percent_bet_spin_hand")]
    [JsonPropertyName("max_percent_bet_spin_hand")]
    public int? MaxPercentBetSpinHand { get; set; }

    /// <summary>
    /// The games associated with the bet, spin, or hand for this bonus.
    /// </summary>
    [JsonProperty("bet_spin_hand_games")]
    [JsonPropertyName("bet_spin_hand_games")]
    public List<ProviderGames?>? BetSpinHandGames { get; set; } = new();

    /// <summary>
    /// The required wagering amount for this bonus.
    /// </summary>
    [JsonProperty("required_wagering_amount")]
    [JsonPropertyName("required_wagering_amount")]
    public int? RequiredWageringAmount { get; set; }

    /// <summary>
    /// The maximum conversion amount for this bonus.
    /// </summary>
    [JsonProperty("max_conversion_amount")]
    [JsonPropertyName("max_conversion_amount")]
    public int? MaxConversionAmount { get; set; }

    /// <summary>
    /// The games that contribute to the wagering requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering_games")]
    [JsonPropertyName("wagering_games")]
    public List<WageringProviderGames?>? WageringGames { get; set; } = new();

    /// <summary>
    /// The sports that contribute to the wagering requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering_sports")]
    [JsonPropertyName("wagering_sports")]
    public List<SportItem?>? WageringSports { get; set; } = new();

    /// <summary>
    /// The type of transaction associated with this bonus.
    /// </summary>
    [JsonProperty("transaction_type")]
    [JsonPropertyName("transaction_type")]
    public string TransactionType { get; set; }

    /// <summary>
    /// The type of bonus (e.g., deposit, no-deposit).
    /// </summary>
    [JsonProperty("bonus_type")]
    [JsonPropertyName("bonus_type")]
    public string? BonusType { get; set; }

    /// <summary>
    /// The type of wagering requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering_type")]
    [JsonPropertyName("wagering_type")]
    public string WageringType { get; set; }

    /// <summary>
    /// The activation time of this bonus.
    /// </summary>
    [JsonProperty("activation_time")]
    [JsonPropertyName("activation_time")]
    public DateTime? ActivationTime { get; set; }

    /// <summary>
    /// The completion time of this bonus.
    /// </summary>
    [JsonProperty("completion_time")]
    [JsonPropertyName("completion_time")]
    public DateTime? CompletionTime { get; set; }

    /// <summary>
    /// The campaign code associated with this bonus.
    /// </summary>
    [JsonProperty("campaign_code")]
    [JsonPropertyName("campaign_code")]
    public string CampaignCode { get; set; }

    /// <summary>
    /// The amount of bonus provided.
    /// </summary>
    [JsonProperty("bonus_amount")]
    [JsonPropertyName("bonus_amount")]
    public int BonusAmount { get; set; }

    /// <summary>
    /// The cash amount associated with this bonus.
    /// </summary>
    [JsonProperty("cash_amount")]
    [JsonPropertyName("cash_amount")]
    public int CashAmount { get; set; }

    /// <summary>
    /// The number of free spins provided with this bonus.
    /// </summary>
    [JsonProperty("free_spin")]
    [JsonPropertyName("free_spin")]
    public int? FreeSpin { get; set; }

    /// <summary>
    /// The amount of free bet wallet provided with this bonus.
    /// </summary>
    [JsonProperty("free_bet_wallet_amount")]
    [JsonPropertyName("free_bet_wallet_amount")]
    public int? FreeBetWalletAmount { get; set; }

    /// <summary>
    /// The wagering requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering")]
    [JsonPropertyName("wagering")]
    public int? Wagering { get; set; }

    /// <summary>
    /// The amount required to meet the wagering requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering_amount")]
    [JsonPropertyName("wagering_amount")]
    public int? WageringAmount { get; set; }

    /// <summary>
    /// The percentage contribution of wagering towards the requirement for this bonus.
    /// </summary>
    [JsonProperty("wagering_contribute_percent")]
    [JsonPropertyName("wagering_contribute_percent")]
    public int? WageringContributePercent { get; set; }

    /// <summary>
    /// The user action required for this bonus.
    /// </summary>
    [JsonProperty("user_action")]
    [JsonPropertyName("user_action")]
    public string UserAction { get; set; }

    /// <summary>
    /// The status of this bonus.
    /// </summary>
    [JsonProperty("status")]
    [JsonPropertyName("status")]
    public string Status { get; set; }

    /// <summary>
    /// The provider games associated with this bonus.
    /// </summary>
    [JsonProperty("provider_games")]
    [JsonPropertyName("provider_games")]
    public List<ProviderGames?>? ProviderGames { get; set; } = new();

    /// <summary>
    /// The sports leagues and events associated with this bonus.
    /// </summary>
    [JsonProperty("sports_leagues_event")]
    [JsonPropertyName("sports_leagues_event")]
    public List<SportItem?>? SportsLeaguesEvent { get; set; } = new();

    /// <summary>
    /// The provider games associated with free spins for this bonus.
    /// </summary>
    [JsonProperty("free_spins_provider_games")]
    [JsonPropertyName("free_spins_provider_games")]
    public List<ProviderGames?>? FreeSpinsProviderGames { get; set; } = new();

    /// <summary>
    /// The sports leagues and events associated with free bets for this bonus.
    /// </summary>
    [JsonProperty("freebet_sports_leagues_event")]
    [JsonPropertyName("freebet_sports_leagues_event")]
    public List<SportItem?>? FreebetSportsLeaguesEvent { get; set; } = new();

    /// <summary>
    /// The minimum odds required for this bonus.
    /// </summary>
    [JsonProperty("min_odds")]
    [JsonPropertyName("min_odds")]
    public int? MinOdds { get; set; }

    /// <summary>
    /// The maximum stake per free bet for this bonus.
    /// </summary>
    [JsonProperty("max_stake_per_free_bet")]
    [JsonPropertyName("max_stake_per_free_bet")]
    public int? MaxStakePerFreeBet { get; set; }

    /// <summary>
    /// The market associated with this bonus.
    /// </summary>
    [JsonProperty("market")]
    [JsonPropertyName("market")]
    public string? Market { get; set; }

    /// <summary>
    /// The odds associated with this bonus.
    /// </summary>
    [JsonProperty("odds")]
    [JsonPropertyName("odds")]
    public string? Odds { get; set; }

    /// <summary>
    /// The ticket associated with this bonus.
    /// </summary>
    [JsonProperty("ticket")]
    [JsonPropertyName("ticket")]
    public string? Ticket { get; set; }

    /// <summary>
    /// The device type associated with this bonus.
    /// </summary>
    [JsonProperty("device_type")]
    [JsonPropertyName("device_type")]
    public string? DeviceType { get; set; }

    /// <summary>
    /// The minimum deposit amount required for this bonus.
    /// </summary>
    [JsonProperty("min_deposit_amount_for_bonus")]
    [JsonPropertyName("min_deposit_amount_for_bonus")]
    public int? MinDepositAmountForBonus { get; set; }

    /// <summary>
    /// The maximum amount that can be won per spin.
    /// </summary>
    [JsonProperty("max_amount_won_per_spin")]
    [JsonPropertyName("max_amount_won_per_spin")]
    public int? MaxAmountWonPerSpin { get; set; }

    /// <summary>
    /// The type of amount won from free bets (bonus or real).
    /// </summary>
    [JsonProperty("freebet_win_amount_type")]
    [JsonPropertyName("freebet_win_amount_type")]
    public string? FreebetWinAmountType { get; set; }

    /// <summary>
    /// The type of amount won from free spins (bonus or real).
    /// </summary>
    [JsonProperty("freespin_win_amount_type")]
    [JsonPropertyName("freespin_win_amount_type")]
    public string? FreespinWinAmountType { get; set; }

    /// <summary>
    /// The payment providers associated with this bonus.
    /// </summary>
    [JsonProperty("payment_providers")]
    [JsonPropertyName("payment_providers")]
    public List<PaymentProvider?>? PaymentProviders { get; set; } = new();

    /// <summary>
    /// The creation date of this bonus.
    /// </summary>
    [JsonProperty("createdAt")]
    [JsonPropertyName("createdAt")]
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// The last update date of this bonus.
    /// </summary>
    [JsonProperty("updatedAt")]
    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// The start date of the promotion associated with this bonus.
    /// </summary>
    [JsonProperty("campaign_start_date")]
    [JsonPropertyName("campaign_start_date")]
    public DateTime StartDateOfPromotion { get; set; }

    /// <summary>
    /// The end date of the promotion associated with this bonus.
    /// </summary>
    [JsonProperty("campaign_end_date")]
    [JsonPropertyName("campaign_end_date")]
    public DateTime EndDateOfPromotion { get; set; }

    /// <summary>
    /// The validity period of this bonus in days.
    /// </summary>
    [JsonProperty("validity")]
    [JsonPropertyName("validity")]
    public int CompletionTimeInDays { get; set; }
}

/// <summary>
/// Data model representing games from a specific provider.
/// </summary>
public class ProviderGames
{
    /// <summary>
    /// Provider information.
    /// </summary>
    [JsonProperty("provider")]
    [JsonPropertyName("provider")]
    public Provider Provider { get; set; } = new();

    /// <summary>
    /// List of games from the provider.
    /// </summary>
    [JsonProperty("games")]
    [JsonPropertyName("games")]
    public List<Game?>? Games { get; set; } = new();
}

/// <summary>
/// Data model representing provider information.
/// </summary>
public class Provider
{
    /// <summary>
    /// The unique identifier of the provider.
    /// </summary>
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The name of the provider.
    /// </summary>
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Data model representing game information.
/// </summary>
public class Game
{
    /// <summary>
    /// The unique identifier of the game.
    /// </summary>
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The name of the game.
    /// </summary>
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The minimum percentage for the game, if applicable.
    /// </summary>
    [JsonProperty("min_percent")]
    [JsonPropertyName("min_percent")]
    public int MinPercent { get; set; }

    /// <summary>
    /// The maximum percentage for the game, if applicable.
    /// </summary>
    [JsonProperty("max_percent")]
    [JsonPropertyName("max_percent")]
    public int MaxPercent { get; set; }
}

/// <summary>
/// Data model representing wagering games from a specific provider.
/// </summary>
public class WageringProviderGames
{
    /// <summary>
    /// Provider information.
    /// </summary>
    [JsonProperty("provider")]
    [JsonPropertyName("provider")]
    public Provider Provider { get; set; } = new();

    /// <summary>
    /// List of games from the provider with wagering percent.
    /// </summary>
    [JsonProperty("games")]
    [JsonPropertyName("games")]
    public List<WageringGame?>? Games { get; set; } = new();
}

/// <summary>
/// Data model representing game information with wagering percentage.
/// </summary>
public class WageringGame
{
    /// <summary>
    /// The unique identifier of the game.
    /// </summary>
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The name of the game.
    /// </summary>
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The wagering contribution percentage for the game.
    /// </summary>
    [JsonProperty("percent")]
    [JsonPropertyName("percent")]
    public int Percent { get; set; }
}

/// <summary>
/// Data model representing a payment provider.
/// </summary>
public class PaymentProvider
{
    /// <summary>
    /// The unique identifier of the payment provider.
    /// </summary>
    [JsonProperty("unique_id")]
    [JsonPropertyName("unique_id")]
    public string UniqueId { get; set; } = string.Empty;

    /// <summary>
    /// The name of the payment provider.
    /// </summary>
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Data model representing sport hierarchy information including sport, category, league and event.
/// </summary>
public class SportItem
{
    /// <summary>
    /// Information about the sport.
    /// </summary>
    [JsonProperty("sport")]
    [JsonPropertyName("sport")]
    public SportInfo? Sport { get; set; }

    /// <summary>
    /// Information about the category.
    /// </summary>
    [JsonProperty("category")]
    [JsonPropertyName("category")]
    public SportInfo? Category { get; set; }

    /// <summary>
    /// Information about the league.
    /// </summary>
    [JsonProperty("league")]
    [JsonPropertyName("league")]
    public SportInfo? League { get; set; }

    /// <summary>
    /// Information about the event.
    /// </summary>
    [JsonProperty("event")]
    [JsonPropertyName("event")]
    public SportInfo? Event { get; set; }
}

/// <summary>
/// Data model representing sport category information.
/// </summary>
public class SportInfo
{
    /// <summary>
    /// The unique identifier of the sport item.
    /// </summary>
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// The name of the sport item.
    /// </summary>
    [JsonProperty("name")]
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
