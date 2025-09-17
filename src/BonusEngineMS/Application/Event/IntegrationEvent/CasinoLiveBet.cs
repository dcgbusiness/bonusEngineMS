using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents a live casino bet integration event containing bet details and balance information
/// </summary>
/// <param name="UserId">The unique identifier of the user placing the bet</param>
/// <param name="InternalId">Internal identifier for the bet transaction</param>
/// <param name="BetId">External bet identifier from the live casino provider</param>
/// <param name="AmountWagered">Total amount wagered in the bet</param>
/// <param name="RealMoneyAmountWagered">Amount wagered from real money balance</param>
/// <param name="BonusMoneyAmountWagered">Amount wagered from bonus money balance</param>
/// <param name="GameId">The unique identifier of the game being played</param>
/// <param name="GameProviderSlug">Identifier slug for the game provider</param>
/// <param name="RealBalanceAmount">Current real money balance after the bet</param>
/// <param name="BonusBalanceAmount">Current bonus money balance after the bet</param>
/// <param name="SystemClock">System clock instance for event timing</param>
public record CasinoLiveBet(
    Guid UserId,
    Guid InternalId,
    string BetId,
    decimal AmountWagered,
    decimal RealMoneyAmountWagered,
    decimal BonusMoneyAmountWagered,
    Guid GameId,
    string GameProviderSlug,
    decimal RealBalanceAmount,
    decimal BonusBalanceAmount,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME, SystemClock)
{
    /// <summary>
    /// The name of the integration event for live casino bets
    /// </summary>
    public const string EVENT_NAME = "CasinoLiveBet";

    /// <summary>
    /// Serializes the live casino bet event to JSON format
    /// </summary>
    /// <param name="e">The integration event to serialize</param>
    /// <returns>A JSON string representation of the live casino bet event</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((CasinoLiveBet)e);
    }
}
