using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for retrieving all active bonus campaigns for a client and project.
/// Used with the /list_active_campaign endpoint to get available bonuses.
/// </summary>
public class BonusEngineGetListOfCampaignsRequest
{
    /// <summary>
    /// The client identifier for which to retrieve available bonuses.
    /// </summary>
    [JsonProperty("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// The project identifier for which to retrieve available bonuses.
    /// </summary>
    [JsonProperty("project_id")]
    public required string ProjectId { get; set; }
}
