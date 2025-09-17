using BonusEngineMS.Application.Controllers.Filter;
using BonusEngineMS.Middleware.Exception;
using BonusEngineMS.Middleware.Logging;
using BonusEngineMS.Middleware.Pagination;
using BonusEngineMS.Middleware.RateLimit;
using CorrelationId.DependencyInjection;

namespace BonusEngineMS.Middleware;

public static class DependencyInjection
{
    public static IServiceCollection AddControllerVisibility(
        this IServiceCollection services,
        IConfigurationRoot? configurationRoot
    )
    {
        services.AddTransient<EndpointVisibilityFilter>();
        services.AddTransient<PaginationFilter>();
        return services;
    }

    public static IServiceCollection AddMiddlewares(
        this IServiceCollection services,
        IConfigurationRoot? configurationRoot
    )
    {
        services.AddTransient<RateLimitingLoggingMiddleware>();
        services.AddTransient<GlobalRequestLogMiddleware>();
        services.AddTransient<GlobalExceptionMiddleware>();
        return services;
    }

    public static IServiceCollection AddControllerFilters(
        this IServiceCollection services,
        IConfigurationRoot? configurationRoot
    )
    {
        services.AddScoped<ValidateBonusEngineAuthentication>();
        return services;
    }

    public static IApplicationBuilder UseMiddlewares(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseMiddleware<RateLimitingLoggingMiddleware>();
        applicationBuilder.UseMiddleware<GlobalRequestLogMiddleware>();
        applicationBuilder.UseMiddleware<GlobalExceptionMiddleware>();
        return applicationBuilder;
    }

    public static IServiceCollection AddCorrelationId(
        this IServiceCollection services,
        IConfigurationRoot? configuration
    )
    {
        services.AddDefaultCorrelationId(c =>
        {
            c.CorrelationIdGenerator = () => Guid.NewGuid().ToString("N");
            c.RequestHeader = configuration
                .GetSection("CorrelationIdSettings:NameCorrelationHeader")
                .Value;
            c.ResponseHeader = configuration
                .GetSection("CorrelationIdSettings:NameCorrelationHeader")
                .Value;
            c.AddToLoggingScope = true;
            c.LoggingScopeKey = configuration
                .GetSection("CorrelationIdSettings:NameCorrelationHeader")
                .Value;
        });

        return services;
    }
}
