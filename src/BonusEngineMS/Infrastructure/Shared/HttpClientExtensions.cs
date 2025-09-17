namespace BonusEngineMS.Infrastructure.Shared;

using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;

public static class HttpClientExtensions
{
    public static async Task<string> SendAsyncData<TType>(
        this HttpClient httpClient,
        HttpRequestMessage message,
        ILogger<TType> loggerService
    )
        where TType : class
    {
        HttpResponseMessage? responseMessage = null;

        try
        {
            var messageBody = string.Empty;

            if (message.Content is not null)
            {
                messageBody = await message.Content.ReadAsStringAsync();
            }

            // Outgoing request
            loggerService.LogInformation(
                "OUTGOING REQUEST - {requestMethod} - {uri} - {content} - {headers}",
                message.Method,
                message.RequestUri,
                messageBody,
                httpClient.DefaultRequestHeaders
            );

            responseMessage = await httpClient.SendAsync(message);

            responseMessage.EnsureSuccessStatusCode();

            // read the response
            var content = await responseMessage.Content.ReadAsStringAsync();

            // Log the response
            loggerService.LogInformation(
                "INCOMING RESPONSE - {statusCode} - {response} - {responseMessage}",
                responseMessage?.StatusCode,
                ApplyLogDataLimit(content),
                JsonSerializer.Serialize(responseMessage)
            );

            return content;
        }
        catch (Exception ex)
        {
            string? errorContent = null;
            if (responseMessage != null)
            {
                // read the response
                errorContent = await responseMessage.Content.ReadAsStringAsync();
            }

            loggerService.LogCritical(
                ex,
                "OUTGOING REQUEST ERROR - {requestMethod} - {requestURI} - {statusCode} - {response} - {responseMessage}",
                message.Method,
                message.RequestUri,
                responseMessage?.StatusCode,
                ApplyLogDataLimit(errorContent),
                ApplyLogDataLimit(JsonSerializer.Serialize(responseMessage))
            );
            throw;
        }
    }

    public static async Task<string> SendAsyncData<TType>(
        this HttpClient httpClient,
        HttpRequestMessage message,
        ILogger<TType> loggerService,
        Guid playerId = default,
        bool logRequestContent = true,
        bool logResponseContent = true
    )
        where TType : class
    {
        HttpResponseMessage? responseMessage = null;

        try
        {
            // Outgoing request
            loggerService.LogInformation(
                "OUTGOING REQUEST - {requestMethod} - {uri} - {content} - {headers} - {playerId}",
                message.Method,
                message.RequestUri,
                logRequestContent
                    ? WebUtility.UrlDecode(await message.Content.ReadAsStringAsync())
                    : "*secured*",
                logRequestContent ? httpClient.DefaultRequestHeaders : "*secured*",
                playerId
            );

            responseMessage = await httpClient.SendAsync(message);

            responseMessage.EnsureSuccessStatusCode();

            // read the response
            var content = await responseMessage.Content.ReadAsStringAsync();

            // Log the response
            loggerService.LogInformation(
                "INCOMING RESPONSE - {statusCode} - {response} - {responseMessage} - {playerId}",
                responseMessage?.StatusCode,
                logResponseContent ? ApplyLogDataLimit(content) : "*secured*",
                logResponseContent ? JsonSerializer.Serialize(responseMessage) : "*secured*",
                playerId
            );

            return content;
        }
        catch (Exception ex)
        {
            string? errorContent = null;
            if (responseMessage != null)
            {
                // read the response
                errorContent = await responseMessage.Content.ReadAsStringAsync();
            }

            loggerService.LogCritical(
                ex,
                "OUTGOING REQUEST ERROR - {requestMethod} - {requestURI} - {statusCode} - {response} - {responseMessage} - {playerId}",
                message.Method,
                message.RequestUri,
                responseMessage?.StatusCode,
                ApplyLogDataLimit(errorContent),
                ApplyLogDataLimit(JsonSerializer.Serialize(responseMessage)),
                playerId
            );
            throw;
        }
    }

    public static async Task<string> PostAsyncData<TType>(
        this HttpClient httpClient,
        string requestUri,
        StringContent message,
        ILogger<TType> loggerService
    )
        where TType : class
    {
        HttpResponseMessage? responseMessage = null;

        try
        {
            var outgoingMessageContent = await message.ReadAsStringAsync();

            // Outgoing request
            loggerService.LogInformation(
                "OUTGOING REQUEST - {requestUri} - {requestBaseAddress} - {content} - {headers}",
                requestUri,
                httpClient.BaseAddress,
                outgoingMessageContent,
                httpClient.DefaultRequestHeaders
            );

            responseMessage = await httpClient.PostAsync(requestUri, message);

            responseMessage.EnsureSuccessStatusCode();

            // read the response
            var content = await responseMessage.Content.ReadAsStringAsync();

            // Log the response
            loggerService.LogInformation(
                "INCOMING RESPONSE - {statusCode} - {response} - {responseMessage}",
                responseMessage?.StatusCode,
                ApplyLogDataLimit(content),
                JsonSerializer.Serialize(responseMessage)
            );

            return content;
        }
        catch (Exception ex)
        {
            string? errorContent = null;
            if (responseMessage != null)
            {
                // read the response
                errorContent = await responseMessage.Content.ReadAsStringAsync();
            }

            loggerService.LogCritical(
                ex,
                "OUTGOING REQUEST ERROR - {requestURI} - {statusCode} - {response} - {responseMessage}",
                requestUri,
                responseMessage?.StatusCode,
                ApplyLogDataLimit(errorContent),
                ApplyLogDataLimit(JsonSerializer.Serialize(responseMessage))
            );
            throw;
        }
    }

    public static async Task<string> PatchAsyncData<TType>(
        this HttpClient httpClient,
        string requestUri,
        StringContent message,
        ILogger<TType> loggerService
    )
        where TType : class
    {
        HttpResponseMessage? responseMessage = null;

        try
        {
            // Outgoing request
            loggerService.LogInformation(
                "OUTGOING REQUEST - {requestUri} - {requestBaseAddress} - {content} - {headers}",
                requestUri,
                httpClient.BaseAddress,
                JsonSerializer.Serialize(message),
                httpClient.DefaultRequestHeaders
            );

            responseMessage = await httpClient.PatchAsync(requestUri, message);

            responseMessage.EnsureSuccessStatusCode();

            // read the response
            var content = await responseMessage.Content.ReadAsStringAsync();

            // Log the response
            loggerService.LogInformation(
                "INCOMING RESPONSE - {statusCode} - {response} - {responseMessage}",
                responseMessage?.StatusCode,
                ApplyLogDataLimit(content),
                JsonSerializer.Serialize(responseMessage)
            );

            return content;
        }
        catch (Exception ex)
        {
            string? errorContent = null;
            if (responseMessage != null)
            {
                // read the response
                errorContent = await responseMessage.Content.ReadAsStringAsync();
            }

            loggerService.LogCritical(
                ex,
                "OUTGOING REQUEST ERROR - {requestURI} - {statusCode} - {response} - {responseMessage}",
                requestUri,
                responseMessage?.StatusCode,
                ApplyLogDataLimit(errorContent),
                ApplyLogDataLimit(JsonSerializer.Serialize(responseMessage))
            );
            throw;
        }
    }

    private static string? ApplyLogDataLimit(string? content)
    {
        if (content == null)
            return content;

        return content.Length > 3000 ? content[..3000] : content;
    }
}
