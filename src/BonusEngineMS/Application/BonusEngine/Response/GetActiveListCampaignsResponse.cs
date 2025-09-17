using System.Text.Json.Serialization;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for retrieving bonus campaign information.
/// Used with the /list_active_campaign endpoint to list all active bonus campaigns.
/// </summary>
public class GetActiveListCampaignsResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// A message describing the result of the campaign retrieval operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// List of active bonus campaigns with detailed information.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required List<Campaign?>? Data { get; set; }
}
