namespace BonusEngineMS.Domain.Shared.Identity;

using System.Text.Json.Serialization;

public sealed class InternalIdentity
{
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
}
