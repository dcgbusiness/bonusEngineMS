using System.Text.Json;
using BonusEngineMS.Application.BonusEngine.Enum;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

public record PlayerLoggedIn(
    Guid PlayerId,
    string UserName,
    decimal RealWalletBalance,
    decimal BonusWalletBalance,
    decimal DepositAmount,
    string Currency,
    DeviceType DeviceType
) : IntegrationEvent(EVENT_NAME)
{
    public const string EVENT_NAME = "PlayerLoggedIn";

    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((PlayerLoggedIn)e);
    }
}
