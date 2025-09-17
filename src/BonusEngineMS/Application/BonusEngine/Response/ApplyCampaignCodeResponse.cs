using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for campaign code application.
/// Used to return the result of applying a campaign code to a user account.
/// Associated endpoint: POST /applyCode
/// </summary>
public class ApplyCampaignCodeResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the campaign code application operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// The detailed data about the successful campaign code application.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required ApplyCampaignCodeData Data { get; set; }
}

/// <summary>
/// Data model containing user and campaign information after successful campaign code application.
/// </summary>
public class ApplyCampaignCodeData
{
    /// <summary>
    /// The unique identifier of the user who applied the campaign code.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The unique identifier of the campaign that was successfully applied.
    /// </summary>
    [JsonPropertyName("campaign_id")]
    [JsonProperty("campaign_id")]
    public required string CampaignId { get; set; }
}
