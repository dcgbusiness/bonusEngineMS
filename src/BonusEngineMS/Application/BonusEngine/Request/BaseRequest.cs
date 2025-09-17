using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Request;

/// <summary>
/// Base request model that provides common properties for most API requests.
/// Contains client identification and user information.
/// </summary>
public class BaseRequest
{
    /// <summary>
    /// Client identifier used for authentication and tracking.
    /// </summary>
    [JsonProperty("client_id")]
    public required string ClientId { get; set; }

    /// <summary>
    /// Project identifier to distinguish between different projects of the same client.
    /// </summary>
    [JsonProperty("project_id")]
    public required string ProjectId { get; set; }

    /// <summary>
    /// Unique identifier of the user/player associated with the request.
    /// </summary>
    [JsonProperty("user_id")]
    public required Guid UserId { get; set; }
}
