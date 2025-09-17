using System.Net;
using System.Net.Http.Headers;
using System.Text;
using BonusEngineMS.Configuration;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Middleware.Swagger;

public class SwaggerBasicAuthMiddleware
{
    #region ctor & services
    private readonly RequestDelegate next;
    private IOptions<SwaggerOptions> swaggerSettings;

    public SwaggerBasicAuthMiddleware(
        RequestDelegate next,
        IOptions<SwaggerOptions> swaggerSettings
    )
    {
        this.next = next;
        this.swaggerSettings = swaggerSettings;
    }
    #endregion

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/bem/swagger"))
        {
            string authHeader = context.Request.Headers["Authorization"];
            if (authHeader != null && authHeader.StartsWith("Basic "))
            {
                // Get the credentials from request header
                var header = AuthenticationHeaderValue.Parse(authHeader);
                var inBytes = Convert.FromBase64String(header.Parameter);
                var credentials = Encoding.UTF8.GetString(inBytes).Split(':');
                var username = credentials[0];
                var password = credentials[1];
                // validate credentials
                if (
                    username.Equals(swaggerSettings.Value.SwaggerUsername)
                    && password.Equals(swaggerSettings.Value.SwaggerPassword)
                )
                {
                    await next.Invoke(context).ConfigureAwait(false);
                    return;
                }
            }
            context.Response.Headers["WWW-Authenticate"] = "Basic";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
        }
        else
        {
            await next.Invoke(context).ConfigureAwait(false);
        }
    }
}
