using System.Text;

namespace BonusEngineMS.Middleware.Logging;

/// <summary>
/// Class representing the global logging middleware of the application.
/// </summary>
public class GlobalRequestLogMiddleware : IMiddleware
{
    #region Variable

    private readonly ILogger<GlobalRequestLogMiddleware> _logger;

    #endregion

    #region Constructor

    /// <summary>
    /// Constructor of the class.
    /// </summary>
    /// <param name="logger">Handler used for logging.</param>
    public GlobalRequestLogMiddleware(ILogger<GlobalRequestLogMiddleware> logger)
    {
        _logger = logger;
    }

    #endregion

    #region Public

    /// <inheritdoc />
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await LogRequest(context);

            // Capture the response
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;

                // Continue processing the request
                await next(context);

                // Log the response data
                responseBody.Seek(0, SeekOrigin.Begin);

                var responseBodyText = new StreamReader(responseBody).ReadToEnd();
                LogResponse(context, responseBodyText);

                // Copy the response data back to the original response stream
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, ex.Message);
            throw;
        }
    }

    #endregion

    #region Private

    /// <summary>
    /// Log incoming request.
    /// </summary>
    /// <param name="httpContext">Http information of the request.</param>
    private async Task LogRequest(HttpContext httpContext)
    {
        string requestBody = string.Empty;

        var request = httpContext.Request;

        if (httpContext.Request.Path.ToString().Contains("health"))
        {
            return;
        }

        if (
            !string.IsNullOrEmpty(request.ContentType)
            && request.ContentType.StartsWith("application/json")
        )
        {
            request.EnableBuffering();
            using var reader = new StreamReader(request.Body, Encoding.UTF8, true, 4096, true);
            requestBody = await reader.ReadToEndAsync();

            // rewind for next middleware.
            request.Body.Position = 0;
        }

        _logger.LogInformation(
            "INCOMING REQUEST - {uri} - {querystring} - {remoteIpAddress} - {headers} - {content}",
            httpContext.Request.Path.ToString(),
            httpContext.Request.QueryString.ToString(),
            httpContext.Connection?.RemoteIpAddress?.ToString(),
            httpContext.Request.Headers,
            requestBody
        );
    }

    /// <summary>
    /// Log outgoing response.
    /// </summary>
    /// <param name="httpContext">Http information of the request.</param>
    /// <param name="responseBodyText">Response sent.</param>
    private void LogResponse(HttpContext httpContext, string responseBodyText)
    {
        if (httpContext.Request.Path.ToString().Contains("health"))
        {
            return;
        }

        var responseHeaders = string.Join(", ", httpContext.Response.Headers);

        _logger.LogInformation(
            "OUTGOING RESPONSE - {uri} - {querystring} - {remoteIpAddress} - {headers} - {statusCode} - {contentLength} - {content}",
            httpContext.Request.Path.ToString(),
            httpContext.Request.QueryString.ToString(),
            httpContext.Connection.RemoteIpAddress?.ToString(),
            responseHeaders,
            httpContext.Response.StatusCode,
            responseBodyText.Length,
            responseBodyText.Length > 3000 ? responseBodyText[..3000] : responseBodyText
        );
    }

    /// <summary>
    /// Retrieve the response from the body.
    /// </summary>
    /// <param name="response">Outgoing response.</param>
    /// <returns>Logged response with status code.</returns>
    private async Task<string> FormatResponse(HttpResponse response)
    {
        //We need to read the response stream from the beginning...
        response.Body.Seek(0, SeekOrigin.Begin);

        //...and copy it into a string
        string text = await new StreamReader(response.Body).ReadToEndAsync();

        //We need to reset the reader for the response so that the client can read it.
        response.Body.Seek(0, SeekOrigin.Begin);

        //Return the string for the response, including the status code (e.g. 200, 404, 401, etc.)
        return $"{response.StatusCode}: {text}";
    }

    #endregion
}
