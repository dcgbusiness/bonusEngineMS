using System.Net;
using System.Text.Json;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Middleware.Exception;

public class GlobalExceptionMiddleware : IMiddleware
{
    #region Variable

    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IOptions<ExceptionOptions> _settings;

    #endregion

    #region Constructor

    /// <summary>
    /// Constructor of the class
    /// </summary>
    /// <param name="logger">Handler used for logging.</param>
    public GlobalExceptionMiddleware(
        ILogger<GlobalExceptionMiddleware> logger,
        IOptions<ExceptionOptions> settings
    )
    {
        _logger = logger;
        _settings = settings;
    }

    #endregion

    /// <summary>
    /// Delegate to asynchronously handle the request pipeline.
    /// </summary>
    /// <param name="context">Http context of the application.</param>
    /// <param name="next">Delegate of the next handler.</param>
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (BaseException ex)
        {
            await HandleExceptionAsync(context, ex);
        }
        catch (System.Exception e)
        {
            string? message =
                $"Unknown error handled by middleware, with status code : {(int)HttpStatusCode.InternalServerError}, and error message {e.Message}";
            _logger.LogCritical(e, message);
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        }
    }

    private Task HandleExceptionAsync(HttpContext context, BaseException exception)
    {
        HttpStatusCode status;

        var exceptionType = exception.GetType();
        switch (exceptionType.Name)
        {
            case nameof(SecurityException.BadRequestException):
                status = HttpStatusCode.BadRequest;
                break;
            case nameof(SecurityException.NotFoundException):
            case nameof(SecurityException.KeyNotFoundException):
                status = HttpStatusCode.NotFound;
                break;
            case nameof(NotImplementedException):
                status = HttpStatusCode.NotImplemented;
                break;
            case nameof(UnauthorizedAccessException):
                status = HttpStatusCode.Unauthorized;
                break;
            case nameof(SecurityException.RecordExistException):
                status = HttpStatusCode.Conflict;
                break;
            case nameof(SecurityException.ForbiddenException):
                status = HttpStatusCode.Forbidden;
                break;
            default:
                status = HttpStatusCode.InternalServerError;
                break;
        }

        var exceptionResult = JsonSerializer.Serialize(
            new
            {
                errorcode = exception.ErrorCode,
                error = exception.Message,
                stacktrace = _settings.Value.ShowStacktrace.ToLower().Equals("true")
                    ? exception.StackTrace
                    : "StackTrace not enabled!"
            }
        );

        _logger.LogCritical(exception, exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        return context.Response.WriteAsync(exceptionResult);
    }
}
