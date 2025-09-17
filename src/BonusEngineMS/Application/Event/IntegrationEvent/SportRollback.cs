using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents an integration event for rolling back sports bets.
/// This event is triggered when a sport bet needs to be rolled back in the system.
/// </summary>
/// <param name="UserId">The unique identifier of the user who placed the bet.</param>
/// <param name="InternalId">The internal identifier for this rollback transaction.</param>
/// <param name="BetId">The unique identifier of the bet being rolled back.</param>
/// <param name="Amount">The total amount being rolled back.</param>
/// <param name="RealMoneyAmount">The amount rolled back to the user's real money.</param>
/// <param name="BonusMoneyAmount">The amount rolled back to the user's bonus money.</param>
/// <param name="RealBalanceAmount">The amount rolled back to the user's real money balance.</param>
/// <param name="BonusBalanceAmount">The amount rolled back to the user's bonus money balance.</param>
/// <param name="SystemClock">The system clock used for timestamping the event.</param>
public record SportRollback(
    Guid UserId,
    Guid InternalId,
    string BetId,
    decimal Amount,
    decimal RealMoneyAmount,
    decimal BonusMoneyAmount,
    decimal RealBalanceAmount,
    decimal BonusBalanceAmount,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME, SystemClock)
{
    /// <summary>
    /// The name identifier for the SportRollback integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "SportRollback";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the SportRollback event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((SportRollback)e);
    }
}
