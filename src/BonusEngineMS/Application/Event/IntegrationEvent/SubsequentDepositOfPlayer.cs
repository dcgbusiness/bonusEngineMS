using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

using System.Text.Json;

/// <summary>
/// Represents an integration event for a player's subsequent deposit.
/// This event is triggered when a player makes any deposit after their first one.
/// </summary>
/// <param name="PlayerId">The unique identifier of the player making the deposit.</param>
/// <param name="Amount">The amount of the deposit.</param>
/// <param name="NumberOfDeposits">The current total number of deposits made by this player.</param>
/// <param name="RealWalletBalance">The player's real wallet balance after the deposit.</param>
/// <param name="BonusWalletBalance">The player's bonus wallet balance after the deposit.</param>
/// <param name="CampaignCode">The campaign code associated with this deposit, if any.</param>
/// <param name="SystemClock">The system clock used for timestamping the event.</param>
public record SubsequentDepositOfPlayer(
    Guid PlayerId,
    decimal Amount,
    int NumberOfDeposits,
    decimal RealWalletBalance,
    decimal BonusWalletBalance,
    string CampaignCode,
    SystemClock SystemClock
) : IntegrationEvent(EVENT_NAME, SystemClock)
{
    /// <summary>
    /// The name identifier for the SubsequentDepositOfPlayer integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "PlayerDepositedNthTime";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the SubsequentDepositOfPlayer event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((SubsequentDepositOfPlayer)e);
    }
}
