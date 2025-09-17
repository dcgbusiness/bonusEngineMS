using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model for direct allocation of a bonus to a user
/// </summary>
public class DirectBonusAllocationRequest
{
    /// <summary>
    /// The bonus code to apply
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// The user ID to apply the bonus code to
    /// </summary>
    [JsonPropertyName("userId")]
    public Guid UserId { get; set; }

    /// <summary>
    /// The amount of the bonus to allocate
    /// </summary>
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; } = 0;
}
