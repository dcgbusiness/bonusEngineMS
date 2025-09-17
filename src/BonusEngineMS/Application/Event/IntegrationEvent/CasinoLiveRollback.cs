using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents an integration event for rolling back live casino bets.
/// This event is triggered when a live casino bet needs to be rolled back in the system.
/// </summary>
/// <param name="UserId">The unique identifier of the user who placed the bet.</param>
/// <param name="InternalId">The internal identifier for this rollback transaction.</param>
/// <param name="BetId">The unique identifier of the bet being rolled back.</param>
/// <param name="Amount">The total amount being rolled back.</param>
/// <param name="RealMoneyAmount">The amount rolled back to the user's real money.</param>
/// <param name="BonusMoneyAmount">The amount rolled back to the user's bonus money.</param>
/// <param name="GameId">The identifier of the game that was played.</param>
/// <param name="GameProviderSlug">The identifier of the game provider.</param>
/// <param name="RealBalanceAmount">The player's real money balance after the rollback.</param>
/// <param name="BonusBalanceAmount">The player's bonus money balance after the rollback.</param>
/// <param name="SystemClock">The system clock used for timestamping the event.</param>
public record CasinoLiveRollback(
    Guid UserId,
    Guid InternalId,
    string BetId,
    decimal Amount,
    decimal RealMoneyAmount,
    decimal BonusMoneyAmount,
    Guid GameId,
    string GameProviderSlug,
    decimal RealBalanceAmount,
    decimal BonusBalanceAmount,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME)
{
    /// <summary>
    /// The name identifier for the CasinoLiveRollback integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "CasinoLiveRollback";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the CasinoLiveRollback event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((CasinoLiveRollback)e);
    }
}
