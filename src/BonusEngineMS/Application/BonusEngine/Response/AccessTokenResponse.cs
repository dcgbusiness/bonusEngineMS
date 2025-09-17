using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for access token generation.
/// Used to return token information after a successful authentication request.
/// </summary>
public class AccessTokenResponse
{
    /// <summary>
    /// Status message describing the result of the token generation request.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }

    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The access token used for authenticating subsequent requests.
    /// May be null if token generation failed.
    /// </summary>
    [JsonPropertyName("accessToken")]
    [JsonProperty("accessToken")]
    public string? AccessToken { get; set; }
}
