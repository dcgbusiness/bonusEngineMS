using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.MicroserviceResponse;

/// <summary>
/// Response model for applying a bonus code
/// </summary>
public class ApplyCodeResponse
{
    /// <summary>
    /// Indicates if the bonus code application was successful
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    /// <summary>
    /// The ID of the bonus that was applied, if successful
    /// </summary>
    [JsonPropertyName("bonusId")]
    public Guid? BonusId { get; set; }
    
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
