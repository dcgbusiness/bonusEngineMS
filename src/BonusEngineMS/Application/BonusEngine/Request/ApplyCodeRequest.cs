using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for applying a campaign code for a user.
/// Used with the /applyCode endpoint to validate and apply bonus campaign codes.
/// </summary>
public class ApplyCodeRequest : BaseRequest // TODO: ADD FUNCTIONALITY TO BONUS BY CODE FEATURE
{
    /// <summary>
    /// The campaign code to apply to the user's account.
    /// </summary>
    [JsonProperty("campaign_code")]
    public required string CampaignCode { get; set; }
}
