using BonusEngineMS.Middleware.Swagger;

namespace BonusEngineMS.Middleware.Logging;

public static class SwaggerBasicAuthMiddlewareExtensions
{
    public static IApplicationBuilder UseSwaggerBasicAuth(this IApplicationBuilder app)
    {
        return app.UseMiddleware<SwaggerBasicAuthMiddleware>();
    }
}
