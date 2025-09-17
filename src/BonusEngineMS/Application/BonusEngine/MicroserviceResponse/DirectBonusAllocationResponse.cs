using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse;

/// <summary>
/// Response model for direct bonus allocation
/// </summary>
public class DirectBonusAllocationResponse
{
    /// <summary>
    /// Indicates if the bonus allocation was successful
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Error message if the bonus code application failed
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Error code if the bonus code application failed
    /// </summary>
    [JsonPropertyName("errorCode")]
    public int? ErrorCode { get; set; }
}
