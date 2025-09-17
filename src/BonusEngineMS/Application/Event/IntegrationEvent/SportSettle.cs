using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents an integration event for settling sports bets.
/// This event is triggered when a sport bet is settled in the system.
/// </summary>
/// <param name="UserId">The unique identifier of the user who placed the bet.</param>
/// <param name="InternalId">The internal identifier for this settlement transaction.</param>
/// <param name="BetId">The unique identifier of the bet being settled.</param>
/// <param name="Amount">The total amount being settled.</param>
/// <param name="RealBalanceAmount">The amount settled using the user's real money balance.</param>
/// <param name="RealMoneyAmount">The amount settled using the user's real money.</param>
/// <param name="BonusMoneyAmount">The amount settled using the user's bonus money.</param>
/// <param name="BonusBalanceAmount">The amount settled using the user's bonus money balance.</param>
/// <param name="SystemClock">The system clock used for timestamping the event.</param>
public record SportSettle(
    Guid UserId,
    Guid InternalId,
    string BetId,
    decimal Amount,
    decimal RealMoneyAmount,
    decimal BonusMoneyAmount,
    decimal RealBalanceAmount,
    decimal BonusBalanceAmount,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME)
{
    /// <summary>
    /// The name identifier for the SportSettle integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "SportSettle";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the SportSettle event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((SportSettle)e);
    }
}
