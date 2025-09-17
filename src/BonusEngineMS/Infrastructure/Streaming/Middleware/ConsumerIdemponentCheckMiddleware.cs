using BonusEngineMS.Configuration;
using BonusEngineMS.Infrastructure.Streaming.Model;

namespace BonusEngineMS.Infrastructure.Streaming.Middleware;

using System.Text;
using System.Text.Json;
using KafkaFlow;
using Microsoft.Extensions.Options;
using Serilog.Context;
using StackExchange.Redis;

public class ConsumerIdemponentCheckMiddleware : IMessageMiddleware
{
    private readonly IConnectionMultiplexer _redisConnection;
    private readonly RedisOptions _redisOptions;
    private readonly KafkaOptions _kafkaOptions;
    private readonly ILogger<ConsumerIdemponentCheckMiddleware> _logger;

    public ConsumerIdemponentCheckMiddleware(
        IConnectionMultiplexer redisConnection,
        IOptions<RedisOptions> redisOptions,
        IOptions<KafkaOptions> kafkaOptions,
        ILogger<ConsumerIdemponentCheckMiddleware> logger
    )
    {
        _redisConnection = redisConnection;
        _redisOptions = redisOptions.Value;
        _logger = logger;
        _kafkaOptions = kafkaOptions.Value;
    }

    public async Task Invoke(IMessageContext context, MiddlewareDelegate next)
    {
        var correlationId = Guid.NewGuid();
        using (
            _logger.BeginScope(
                new[] { new KeyValuePair<string, object>("CorrelationId", correlationId) }
            )
        )
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await HandleCustomerIdempotency(context, next);
        }
    }

    private async Task HandleCustomerIdempotency(IMessageContext context, MiddlewareDelegate next)
    {
        try
        {
            var eventId = context.Headers.GetString(_kafkaOptions.XCasinoEventId);

            var messageModel = ConvertMessageAsModel(context);

            if (_kafkaOptions.ProcessableTopics.Contains(messageModel.Type))
            {
                var processedKey =
                    $"{_redisOptions.KeyPrefix}:{_redisOptions.ProcessedMessagesKeyName}:{eventId}:processed";

                var processingKey =
                    $"{_redisOptions.KeyPrefix}:{_redisOptions.ProcessedMessagesKeyName}:{eventId}:processing";

                var isNewMessage = await MarkMessageAsProcessing(processingKey);

                if (isNewMessage)
                {
                    await next(context);

                    await MarkMessageAsProcessed(processedKey);

                    context.ConsumerContext.Complete();
                }
                else
                {
                    var isProcessed = await _redisConnection
                        .GetDatabase()
                        .KeyExistsAsync(processedKey);

                    if (isProcessed)
                    {
                        context.ConsumerContext.Complete();
                    }

                    var isProcessing = await _redisConnection
                        .GetDatabase()
                        .KeyExistsAsync(processingKey);

                    if (isProcessing)
                    {
                        _logger.LogWarning(
                            "Ignored a duplicate message, for the {Topic} | {Partition} | {Offset} | {message}",
                            context.ConsumerContext.Topic,
                            context.ConsumerContext.Partition,
                            context.ConsumerContext.Offset,
                            messageModel
                        );
                        // throw new SecurityException.ForbiddenException(ErrorCode.IDEMPOTENCY_ERROR);
                    }
                    else
                    {
                        isNewMessage = await MarkMessageAsProcessing(processingKey);

                        if (isNewMessage)
                        {
                            await next(context);

                            await MarkMessageAsProcessed(processedKey);

                            context.ConsumerContext.Complete();
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception at ConsumerIdemponentMiddleware");
            throw;
        }
    }

    private GenericKafkaMessageModel? ConvertMessageAsModel(IMessageContext context)
    {
        if (context.Message.Value is string messageValue)
        {
            return JsonSerializer.Deserialize<GenericKafkaMessageModel>(messageValue);
        }

        if (context.Message.Value is GenericKafkaMessageModel messageModel)
        {
            return messageModel;
        }

        if (context.Message.Value is byte[] byteArray)
        {
            // Convert byte array to string using UTF-8 encoding
            string result = Encoding.UTF8.GetString(byteArray);

            return JsonSerializer.Deserialize<GenericKafkaMessageModel>(result);
        }

        _logger.LogWarning(
            "ConvertMessageAsModel => Invalid message type: {typeofMessage} | {message}",
            context.Message.Value?.GetType(),
            context.Message.Value
        );

        return null;
    }

    private async Task<bool> MarkMessageAsProcessing(string key)
    {
        return await _redisConnection
            .GetDatabase()
            .StringSetAsync(
                key,
                $"{DateTime.UtcNow}",
                new TimeSpan(0, 0, _redisOptions.ProcessingExpireInSeconds),
                false,
                When.NotExists
            );
    }

    private async Task<bool> MarkMessageAsProcessed(string key)
    {
        return await _redisConnection
            .GetDatabase()
            .StringSetAsync(
                key,
                $"{DateTime.UtcNow}",
                new TimeSpan(0, 0, _redisOptions.ProcessedExpireInSeconds),
                false,
                When.NotExists
            );
    }
}
