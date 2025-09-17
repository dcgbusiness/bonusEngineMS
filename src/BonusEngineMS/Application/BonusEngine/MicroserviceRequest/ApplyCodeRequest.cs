using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceRequest;

/// <summary>
/// Request model for applying a bonus code to a user
/// </summary>
public class ApplyCodeRequest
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
}