using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents a sports betting integration event containing bet details and related sports information
/// </summary>
/// <param name="UserId">The unique identifier of the user placing the bet</param>
/// <param name="InternalId">Internal identifier for the bet transaction</param>
/// <param name="BetId">External bet identifier from the sportsbook provider</param>
/// <param name="Amount">Amount wagered in the bet</param>
/// <param name="RealMoneyAmount">Amount of real money used in the bet</param>
/// <param name="BonusMoneyAmount">Amount of bonus money used in the bet</param>
/// <param name="Odds">The odds associated with the bet</param>
/// <param name="SportsbookProviderSportsId">Identifier for the sport type</param>
/// <param name="SportsbookProviderChampionshipIds">List of championship identifiers</param>
/// <param name="SportsbookProviderEventIds">List of event identifiers</param>
/// <param name="SportsbookProviderMarketIds">List of market identifiers</param>
/// <param name="Ticket">The ticket associated with the bet</param>
/// <param name="LeagueId">>Identifier for the league associated with the bet</param>
/// <param name="SportsbookProviderType">Type of sportsbook provider</param>
/// <param name="RealBalanceAmount">Current real money balance after the bet</param>
/// <param name="BonusBalanceAmount">Current bonus money balance after the bet</param>
/// <param name="SystemClock">System clock instance for event timing</param>
public record SportBet(
    Guid UserId,
    Guid InternalId,
    string BetId,
    decimal Amount,
    decimal RealMoneyAmount,
    decimal BonusMoneyAmount,
    decimal? Odds,
    string SportsbookProviderSportsId,
    List<string>? SportsbookProviderChampionshipIds,
    List<string>? SportsbookProviderEventIds,
    List<string>? SportsbookProviderMarketIds,
    string Ticket,
    string LeagueId,
    string SportsbookProviderType,
    decimal RealBalanceAmount,
    decimal BonusBalanceAmount,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME, SystemClock)
{
    /// <summary>
    /// The name of the integration event for sports bets
    /// </summary>
    public const string EVENT_NAME = "SportBet";

    /// <summary>
    /// Serializes the sports bet event to JSON format
    /// </summary>
    /// <param name="e">The integration event to serialize</param>
    /// <returns>A JSON string representation of the sports bet event</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((SportBet)e);
    }
}
