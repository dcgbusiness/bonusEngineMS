using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for applying a bonus code through the bonus engine
/// </summary>
public class ApplyBonusCodeRequest : BaseRequest
{
    /// <summary>
    /// The bonus code to apply
    /// </summary>
    [JsonProperty("campaign_code")]
    public string Code { get; set; } = string.Empty;
}
