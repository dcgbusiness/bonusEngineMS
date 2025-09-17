using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.SharedContract;

/// <summary>
/// Data model representing campaign information for bonus management.
/// Used within responses for campaign-related operations to provide information about active campaigns.
/// Associated endpoints: GET /list_active_campaign
/// </summary>
public class Campaign
{
    /// <summary>
    /// The unique identifier of the campaign.
    /// </summary>
    [JsonProperty("_id")]
    [JsonPropertyName("_id")]
    public required string Id { get; set; }

    /// <summary>
    /// The currency associated with this campaign.
    /// </summary>
    [JsonProperty("currency")]
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The type of campaign (e.g., welcome, deposit, loyalty).
    /// </summary>
    [JsonProperty("type")]
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// The start date of the campaign.
    /// </summary>
    [JsonProperty("campaign_start_date")]
    [JsonPropertyName("campaign_start_date")]
    public required DateTime CampaignStartDate { get; set; }

    /// <summary>
    /// The end date of the campaign.
    /// </summary>
    [JsonProperty("campaign_end_date")]
    [JsonPropertyName("campaign_end_date")]
    public required DateTime CampaignEndDate { get; set; }

    /// <summary>
    /// The validity period of this bonus in days.
    /// </summary>
    [JsonProperty("validity")]
    [JsonPropertyName("validity")]
    public required int Validity { get; set; }

    /// <summary>
    /// The campaign code associated with this campaign.
    /// </summary>
    [JsonProperty("campaign_code")]
    [JsonPropertyName("campaign_code")]
    public required string CampaignCode { get; set; }

    /// <summary>
    /// The trigger condition for this campaign (e.g., first_login, deposit).
    /// </summary>
    [JsonProperty("trigger")]
    [JsonPropertyName("trigger")]
    public required string Trigger { get; set; }

    /// <summary>
    /// Additional description for the trigger condition.
    /// </summary>
    [JsonProperty("trigger_description")]
    [JsonPropertyName("trigger_description")]
    public string? TriggerDescription { get; set; }

    /// <summary>
    /// Usage limit per user for this campaign. -1 indicates unlimited.
    /// </summary>
    [JsonProperty("use_limit_per_user")]
    [JsonPropertyName("use_limit_per_user")]
    public required int UseLimitPerUser { get; set; }

    /// <summary>
    /// The product type associated with this campaign (e.g., all, casino, sports).
    /// </summary>
    [JsonProperty("product")]
    [JsonPropertyName("product")]
    public required string Product { get; set; }

    /// <summary>
    /// The type of bonus reward (e.g., fix, percentage).
    /// </summary>
    [JsonProperty("bonus_reward_type")]
    [JsonPropertyName("bonus_reward_type")]
    public required string BonusRewardType { get; set; }

    /// <summary>
    /// The amount of the bonus reward.
    /// </summary>
    [JsonProperty("bonus_reward_amount")]
    [JsonPropertyName("bonus_reward_amount")]
    public required int BonusRewardAmount { get; set; }

    /// <summary>
    /// The deposit rules for bonus rewards.
    /// </summary>
    [JsonProperty("bonus_reward_deposits")]
    [JsonPropertyName("bonus_reward_deposits")]
    public required List<DepositRule> BonusRewardDeposits { get; set; }

    /// <summary>
    /// The type of cash reward (e.g., fix, percentage).
    /// </summary>
    [JsonProperty("cash_reward_type")]
    [JsonPropertyName("cash_reward_type")]
    public required string CashRewardType { get; set; }

    /// <summary>
    /// The amount of the cash reward.
    /// </summary>
    [JsonProperty("cash_reward_amount")]
    [JsonPropertyName("cash_reward_amount")]
    public required int CashRewardAmount { get; set; }

    /// <summary>
    /// The deposit rules for cash rewards.
    /// </summary>
    [JsonProperty("cash_reward_deposits")]
    [JsonPropertyName("cash_reward_deposits")]
    public required List<DepositRule> CashRewardDeposits { get; set; }

    /// <summary>
    /// The number of free spins provided with this campaign.
    /// </summary>
    [JsonProperty("free_spins_reward")]
    [JsonPropertyName("free_spins_reward")]
    public required int FreeSpinsReward { get; set; }

    /// <summary>
    /// The provider games associated with free spins for this campaign.
    /// </summary>
    [JsonProperty("free_spins_provider_games")]
    [JsonPropertyName("free_spins_provider_games")]
    public required List<string> FreeSpinsProviderGames { get; set; }

    /// <summary>
    /// The maximum amount that can be won per free spin.
    /// </summary>
    [JsonProperty("max_amount_won_per_spin")]
    [JsonPropertyName("max_amount_won_per_spin")]
    public required int MaxAmountWonPerSpin { get; set; }

    /// <summary>
    /// The type of free bets reward (e.g., fix, percentage).
    /// </summary>
    [JsonProperty("free_bets_type")]
    [JsonPropertyName("free_bets_type")]
    public required string FreeBetsType { get; set; }

    /// <summary>
    /// The amount of free bets provided.
    /// </summary>
    [JsonProperty("free_bets_amount")]
    [JsonPropertyName("free_bets_amount")]
    public required int FreeBetsAmount { get; set; }

    /// <summary>
    /// The sports eligible for free bets in this campaign.
    /// </summary>
    [JsonProperty("free_bets_sports")]
    [JsonPropertyName("free_bets_sports")]
    public required List<string> FreeBetsSports { get; set; }

    /// <summary>
    /// The maximum stake allowed per free bet.
    /// </summary>
    [JsonProperty("max_stake_per_free_bet")]
    [JsonPropertyName("max_stake_per_free_bet")]
    public required int MaxStakePerFreeBet { get; set; }

    /// <summary>
    /// The minimum deposit amount required for this bonus.
    /// </summary>
    [JsonProperty("min_deposit_amount_for_bonus")]
    [JsonPropertyName("min_deposit_amount_for_bonus")]
    public required int MinDepositAmountForBonus { get; set; }

    /// <summary>
    /// The maximum deposit amount eligible for this bonus. 0 indicates no limit.
    /// </summary>
    [JsonProperty("max_bonus_per_deposit")]
    [JsonPropertyName("max_bonus_per_deposit")]
    public required int MaxDepositAmountForBonus { get; set; }

    /// <summary>
    /// The type of minimum bonus per deposit (e.g., fix, percentage).
    /// </summary>
    [JsonProperty("min_bonus_per_deposit_type")]
    [JsonPropertyName("min_bonus_per_deposit_type")]
    public required string MinBonusPerDepositType { get; set; }

    /// <summary>
    /// The minimum bonus amount per deposit.
    /// </summary>
    [JsonProperty("min_bonus_per_deposit")]
    [JsonPropertyName("min_bonus_per_deposit")]
    public required int MinBonusPerDeposit { get; set; }

    /// <summary>
    /// The type of maximum bonus per deposit (e.g., fix, percentage).
    /// </summary>
    [JsonProperty("max_bonus_per_deposit_type")]
    [JsonPropertyName("max_bonus_per_deposit_type")]
    public required string MaxBonusPerDepositType { get; set; }

    /// <summary>
    /// The minimum bet amount allowed for this campaign.
    /// </summary>
    [JsonProperty("min_bet_amount")]
    [JsonPropertyName("min_bet_amount")]
    public required int MinBetAmount { get; set; }

    /// <summary>
    /// The maximum bet amount allowed for this campaign.
    /// </summary>
    [JsonProperty("max_bet_amount")]
    [JsonPropertyName("max_bet_amount")]
    public required int MaxBetAmount { get; set; }

    /// <summary>
    /// The total budget allocated for this campaign.
    /// </summary>
    [JsonProperty("campaign_budget")]
    [JsonPropertyName("campaign_budget")]
    public required int CampaignBudget { get; set; }

    /// <summary>
    /// The type of wagering requirement (e.g., bonusOnly, bonusAndReal).
    /// </summary>
    [JsonProperty("wagering_type")]
    [JsonPropertyName("wagering_type")]
    public required string WageringType { get; set; }

    /// <summary>
    /// The multiplier for wagering requirements.
    /// </summary>
    [JsonProperty("wagering_count")]
    [JsonPropertyName("wagering_count")]
    public required int WageringCount { get; set; }

    /// <summary>
    /// The percentage contribution of wagering towards the requirement.
    /// </summary>
    [JsonProperty("wagering_contribute_percent")]
    [JsonPropertyName("wagering_contribute_percent")]
    public required int WageringContributePercent { get; set; }

    /// <summary>
    /// The games that contribute to the wagering requirement.
    /// </summary>
    [JsonProperty("wagering_games")]
    [JsonPropertyName("wagering_games")]
    public required List<string> WageringGames { get; set; }

    /// <summary>
    /// The sports that contribute to the wagering requirement.
    /// </summary>
    [JsonProperty("wagering_sports")]
    [JsonPropertyName("wagering_sports")]
    public required List<string> WageringSports { get; set; }

    /// <summary>
    /// The sports eligible for this campaign.
    /// </summary>
    [JsonProperty("sports")]
    [JsonPropertyName("sports")]
    public required List<string> Sports { get; set; }

    /// <summary>
    /// The market scope for this campaign (e.g., all, specific markets).
    /// </summary>
    [JsonProperty("market")]
    [JsonPropertyName("market")]
    public required string Market { get; set; }

    /// <summary>
    /// The ticket scope for this campaign (e.g., all, specific tickets).
    /// </summary>
    [JsonProperty("ticket")]
    [JsonPropertyName("ticket")]
    public required string Ticket { get; set; }

    /// <summary>
    /// The leagues eligible for this campaign.
    /// </summary>
    [JsonProperty("leagues")]
    [JsonPropertyName("leagues")]
    public required List<string> Leagues { get; set; }

    /// <summary>
    /// The payment providers eligible for this campaign.
    /// </summary>
    [JsonProperty("payment_providers")]
    [JsonPropertyName("payment_providers")]
    public required List<string> PaymentProviders { get; set; }

    /// <summary>
    /// The device types eligible for this campaign (e.g., all, mobile, desktop).
    /// </summary>
    [JsonProperty("device_type")]
    [JsonPropertyName("device_type")]
    public required string DeviceType { get; set; }

    /// <summary>
    /// The specific event ID associated with this campaign, if any.
    /// </summary>
    [JsonProperty("event_id")]
    [JsonPropertyName("event_id")]
    public string? EventId { get; set; }

    /// <summary>
    /// The minimum percentage of bet, spin, or hand value required.
    /// </summary>
    [JsonProperty("min_percent_bet_spin_hand")]
    [JsonPropertyName("min_percent_bet_spin_hand")]
    public required int MinPercentBetSpinHand { get; set; }

    /// <summary>
    /// The maximum percentage of bet, spin, or hand value allowed.
    /// </summary>
    [JsonProperty("max_percent_bet_spin_hand")]
    [JsonPropertyName("max_percent_bet_spin_hand")]
    public required int MaxPercentBetSpinHand { get; set; }

    /// <summary>
    /// The games associated with the bet, spin, or hand requirements.
    /// </summary>
    [JsonProperty("bet_spin_hand_games")]
    [JsonPropertyName("bet_spin_hand_games")]
    public required List<string> BetSpinHandGames { get; set; }

    /// <summary>
    /// The sports associated with the bet, spin, or hand requirements.
    /// </summary>
    [JsonProperty("bet_spin_hand_sports")]
    [JsonPropertyName("bet_spin_hand_sports")]
    public required List<string> BetSpinHandSports { get; set; }

    /// <summary>
    /// The type of odds comparison (e.g., >=, <=).
    /// </summary>
    [JsonProperty("odds_type")]
    [JsonPropertyName("odds_type")]
    public required string OddsType { get; set; }

    /// <summary>
    /// The odds requirement value.
    /// </summary>
    [JsonProperty("odds")]
    [JsonPropertyName("odds")]
    public required int Odds { get; set; }

    /// <summary>
    /// The player eligibility for this campaign (e.g., all, specific players).
    /// </summary>
    [JsonProperty("players")]
    [JsonPropertyName("players")]
    public required string Players { get; set; }

    /// <summary>
    /// The specific player IDs eligible for this campaign.
    /// </summary>
    [JsonProperty("players_array")]
    [JsonPropertyName("players_array")]
    public required List<string> PlayersArray { get; set; }

    /// <summary>
    /// The status of the campaign (e.g., ACTIVE, INACTIVE).
    /// </summary>
    [JsonProperty("campaign_status")]
    [JsonPropertyName("campaign_status")]
    public required string CampaignStatus { get; set; }

    /// <summary>
    /// The maximum bonus winnings limit for this campaign.
    /// </summary>
    [JsonProperty("bonus_win_limit")]
    [JsonPropertyName("bonus_win_limit")]
    public required int BonusWinLimit { get; set; }

    /// <summary>
    /// The remaining budget for this campaign. -1 indicates unlimited.
    /// </summary>
    [JsonProperty("budget_left")]
    [JsonPropertyName("budget_left")]
    public required int BudgetLeft { get; set; }

    /// <summary>
    /// The number of users who have joined this campaign.
    /// </summary>
    [JsonProperty("users_joined")]
    [JsonPropertyName("users_joined")]
    public required int UsersJoined { get; set; }

    /// <summary>
    /// The number of users who can still join this campaign. -1 indicates unlimited.
    /// </summary>
    [JsonProperty("users_left")]
    [JsonPropertyName("users_left")]
    public required int UsersLeft { get; set; }

    /// <summary>
    /// The rate at which bonus money can be used (percentage).
    /// </summary>
    [JsonProperty("bonus_money_usage_rate")]
    [JsonPropertyName("bonus_money_usage_rate")]
    public required int BonusMoneyUsageRate { get; set; }

    /// <summary>
    /// The array of user IDs who have joined this campaign.
    /// </summary>
    [JsonProperty("users_joined_array")]
    [JsonPropertyName("users_joined_array")]
    public required List<string> UsersJoinedArray { get; set; }

    /// <summary>
    /// The status code for this campaign.
    /// </summary>
    [JsonProperty("status")]
    [JsonPropertyName("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The type of reward provided by this campaign.
    /// </summary>
    [JsonProperty("reward_type")]
    [JsonPropertyName("reward_type")]
    public string? RewardType { get; set; }

    /// <summary>
    /// The number of bets required for this campaign.
    /// </summary>
    [JsonProperty("no_of_bets")]
    [JsonPropertyName("no_of_bets")]
    public required int NumberOfBets { get; set; }

    /// <summary>
    /// The casino game providers eligible for this campaign.
    /// </summary>
    [JsonProperty("casino_games_provider")]
    [JsonPropertyName("casino_games_provider")]
    public required List<string> CasinoGamesProvider { get; set; }

    /// <summary>
    /// The sports leagues and events eligible for this campaign.
    /// </summary>
    [JsonProperty("sports_league_events")]
    [JsonPropertyName("sports_league_events")]
    public required List<string> SportsLeagueEvents { get; set; }

    /// <summary>
    /// The sports leagues and events that contribute to wagering requirements.
    /// </summary>
    [JsonProperty("wagering_sports_league_events")]
    [JsonPropertyName("wagering_sports_league_events")]
    public required List<string> WageringSportsLeagueEvents { get; set; }

    /// <summary>
    /// The minimum odds required for this campaign.
    /// </summary>
    [JsonProperty("min_odds")]
    [JsonPropertyName("min_odds")]
    public required int MinOdds { get; set; }
}

/// <summary>
/// Data model representing deposit rules for bonus and cash rewards.
/// </summary>
public class DepositRule
{
    /// <summary>
    /// The deposit number or identifier.
    /// </summary>
    [JsonProperty("deposit")]
    [JsonPropertyName("deposit")]
    public required string Deposit { get; set; }

    /// <summary>
    /// The percentage of the deposit to be awarded.
    /// </summary>
    [JsonProperty("percent_of_deposit")]
    [JsonPropertyName("percent_of_deposit")]
    public required string PercentOfDeposit { get; set; }
}
