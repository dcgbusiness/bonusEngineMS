using System.Text.Json;
using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Represents an integration event for live casino wins.
/// This event is triggered when a player wins in a live casino game.
/// </summary>
/// <param name="UserId">The unique identifier of the user who won the bet.</param>
/// <param name="InternalId">The internal identifier for this win transaction.</param>
/// <param name="BetId">The unique identifier of the bet that was won.</param>
/// <param name="Amount">The total amount won by the player.</param>
/// <param name="RealMoneyAmount">The amount won in real money.</param>
/// <param name="BonusMoneyAmount">The amount won in bonus money.</param>
/// <param name="GameId">The identifier of the game that was played.</param>
/// <param name="GameProviderSlug">The identifier of the game provider.</param>
/// <param name="RealBalanceAmount">The player's real money balance after the win.</param>
/// <param name="BonusBalanceAmount">The player's bonus money balance after the win.</param>
/// <param name="SystemClock">The system clock used for timestamping the event.</param>
public record CasinoLiveWin(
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
) : IntegrationEvent(EVENT_NAME, SystemClock)
{
    /// <summary>
    /// The name identifier for the CasinoLiveWin integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "CasinoLiveWin";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the CasinoLiveWin event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((CasinoLiveWin)e);
    }
}
