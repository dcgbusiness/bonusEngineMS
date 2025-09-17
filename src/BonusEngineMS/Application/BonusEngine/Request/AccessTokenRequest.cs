using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Request model for generating an access token for API authentication.
/// Used with the /access_token endpoint.
/// </summary>
public class AccessTokenRequest
{
    /// <summary>
    /// Client identifier used for authentication.
    /// </summary>
    [JsonProperty("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// Project identifier to distinguish between different projects of the same client.
    /// </summary>
    [JsonProperty("project_id")]
    public required string ProjectId { get; set; }

    /// <summary>
    /// Secret key associated with the client for secure authentication.
    /// </summary>
    [JsonProperty("client_secret")]
    public required string ClientSecret { get; set; }
}
