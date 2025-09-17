using System.Text.Json;
using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

public record PlayerRegistered : IntegrationEvent
{
    public const string EVENT_NAME = "PlayerRegistered";

    [JsonPropertyName("PlayerId")]
    public Guid PlayerId { get; set; }

    public PlayerRegistered()
        : base(EVENT_NAME) { }

    /// <inheritdoc />
    public override string RetrieveEventBody(IntegrationEvent e)
    {
        return JsonSerializer.Serialize((PlayerRegistered)e);
    }
}
