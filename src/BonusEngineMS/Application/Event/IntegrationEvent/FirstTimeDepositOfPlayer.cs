namespace BonusEngineMS.Application.Event.IntegrationEvent;

using System.Text.Json;

/// <summary>
/// Represents an integration event for a player's first deposit.
/// This event is triggered when a player makes their initial deposit in the system.
/// </summary>
/// <param name="PlayerId">The unique identifier of the player making the deposit.</param>
/// <param name="Amount">The amount of the first deposit.</param>
/// <param name="RealWalletBalance">The player's real wallet balance after the deposit.</param>
/// <param name="BonusWalletBalance">The player's bonus wallet balance after the deposit.</param>
/// <param name="CampaignCode">The campaign code associated with this first deposit, if any.</param>
public record FirstTimeDepositOfPlayer(
    Guid PlayerId,
    decimal Amount,
    decimal RealWalletBalance,
    decimal BonusWalletBalance,
    string CampaignCode
) : IntegrationEvent(EVENT_NAME)
{
    /// <summary>
    /// The name identifier for the FirstTimeDepositOfPlayer integration event.
    /// Used for event routing and identification in the message broker.
    /// </summary>
    public const string EVENT_NAME = "PlayerDepositedFirstTime";

    /// <summary>
    /// Retrieves the serialized event body as a JSON string.
    /// </summary>
    /// <param name="e">The integration event to serialize.</param>
    /// <returns>A JSON string representation of the FirstTimeDepositOfPlayer event.</returns>
    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((FirstTimeDepositOfPlayer)e);
    }
}
