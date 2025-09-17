using Microsoft.AspNetCore.RateLimiting;

namespace BonusEngineMS.Middleware.RateLimit;

public class RateLimitingLoggingMiddleware : IMiddleware
{
    private readonly ILogger<RateLimitingLoggingMiddleware> _logger;

    public RateLimitingLoggingMiddleware(ILogger<RateLimitingLoggingMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var endpoint = context.GetEndpoint();
        if (
            endpoint != null
            && endpoint.Metadata.GetMetadata<EnableRateLimitingAttribute>() != null
        )
        {
            await next(context);

            if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
            {
                _logger.LogWarning(
                    "Request for {Path} was rate limited (429 Too Many Requests)",
                    context.Request.Path
                );
            }

            return;
        }

        await next(context);
    }
}
