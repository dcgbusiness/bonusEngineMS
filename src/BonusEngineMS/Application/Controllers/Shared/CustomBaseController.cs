using BonusEngineMS.Shared.Identity;

namespace BonusEngineMS.Application.Controllers.Shared;

using System.Text.Json;

public class CustomBaseController : BaseController
{
    /// <summary>
    /// Caution: Since Gateway is dependent on this key, any changes made to it must also be made to Gateway.
    /// </summary>
    public const string ResponseHeaderAuthInfoKey = "X-Contains-Auth-Token";

    public const string UserSessionJsonHeaderKey = "X-User-Json";

    /// <summary>
    /// Caution: Since Gateway is dependent on this key, any changes made to it must also be made to Gateway.
    /// </summary>
    public const string ResponseHeaderLogoutKey = "X-Contains-Logout-Token";

    internal AuthenticationIdentity? RetrieveAuthenticationIdentity()
    {
        var identityJson = HttpContext.Request.Headers[UserSessionJsonHeaderKey].FirstOrDefault();

        if (identityJson is null)
        {
            return null;
        }

        var player = JsonSerializer.Deserialize<AuthenticationIdentity>(
            identityJson,
            new JsonSerializerOptions() { PropertyNameCaseInsensitive = true }
        );

        return player;
    }

    /// <summary>
    /// Sets header flag which is used by Gateway to identify and
    /// parse the response content and set the session cookies
    ///
    /// Note: Response type must be "PlayerManagement.MS_API.Applications.Response.AuthenticationResponse"
    /// otherwise it will be ignored by gateway
    /// </summary>
    protected void SetAuthTokenHeader()
    {
        Response.Headers.Append(ResponseHeaderAuthInfoKey, "true");
    }

    /// <summary>
    /// Sets the header flag used by the Gateway to identify and parse the response content and set the session cookies for logout.
    /// </summary>
    protected void SetLogoutTokenHeader()
    {
        Response.Headers.Append(ResponseHeaderLogoutKey, "true");
    }
}
