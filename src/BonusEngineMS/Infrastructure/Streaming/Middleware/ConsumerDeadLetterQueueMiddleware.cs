using BonusEngineMS.Configuration;
using BonusEngineMS.Infrastructure.Streaming.Model;

namespace BonusEngineMS.Infrastructure.Streaming.Middleware;

using System.Text;
using Amazon.Auth.AccessControlPolicy;
using KafkaFlow;
using KafkaFlow.Consumers;
using KafkaFlow.Producers;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;
using Policy = Polly.Policy;

public class ConsumerDeadLetterQueueMiddleware : IMessageMiddleware
{
    public const string DeadLetterQueueProducerName = "deadletter-queue-producer";

    private readonly ILogger<ConsumerDeadLetterQueueMiddleware> _logger;
    private readonly IProducerAccessor _producerAccessor;
    private readonly IConsumerAccessor _consumerAccessor;
    private readonly IDistributedCache _distributedCache;
    private readonly KafkaOptions _kafkaSettings;

    public ConsumerDeadLetterQueueMiddleware(
        ILogger<ConsumerDeadLetterQueueMiddleware> logger,
        IProducerAccessor producerAccessor,
        IConsumerAccessor consumerAccessor,
        IOptions<KafkaOptions> kafkaSettings,
        IDistributedCache distributedCache
    )
    {
        _logger = logger;
        _producerAccessor = producerAccessor;
        _consumerAccessor = consumerAccessor;
        _distributedCache = distributedCache;
        _kafkaSettings = kafkaSettings.Value;
    }

    public async Task Invoke(IMessageContext context, MiddlewareDelegate next)
    {
        int retriedCount = 1;

        int maxRetryForDeadLetter =
            _kafkaSettings.MaxRetryForDeadLetter > 0 ? _kafkaSettings.MaxRetryForDeadLetter : 10;

        AsyncRetryPolicy retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                _kafkaSettings.MaxRetryForDeadLetter,
                sleepDurationProvider: numberOfTry => TimeSpan.FromSeconds(numberOfTry * 2),
                onRetryAsync: (ex, timeSpan, context) =>
                {
                    retriedCount++;
                    _logger.LogInformation(
                        "Retrying {numberOfTry}/{MaxRetries} | {timeSpan}",
                        retriedCount,
                        _kafkaSettings.MaxRetryForDeadLetter,
                        timeSpan
                    );

                    return Task.CompletedTask;
                }
            );
        try
        {
            await retryPolicy.ExecuteAsync(async () =>
            {
                await next(context);
            });
        }
        catch (OperationCanceledException)
        {
            if (context.ConsumerContext.WorkerStopped.IsCancellationRequested)
            {
                context.ConsumerContext.ShouldStoreOffset = false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Max Retry({MaxRetries}) Failed! Adding to dead letter queue",
                maxRetryForDeadLetter
            );

            await AddToDeadLetterQueue(context, retriedCount);
        }
    }

    /// <summary>
    /// https://github.com/Farfetch/kafkaflow/blob/master/samples/KafkaFlow.Sample.PauseConsumerOnError/PauseConsumerOnExceptionMiddleware.cs
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    private async Task AddToDeadLetterQueue(IMessageContext context, int retriedCount)
    {
        var decodedMessage = GetMessageKeyAsString(context.Message.Value);

        var deadLetterMessage = new DeadLetterMessageModel
        {
            TopicName = context.ConsumerContext.Topic,
            Offset = context.ConsumerContext.Offset,
            Partition = context.ConsumerContext.Partition,
            MessageKey = GetMessageKeyAsString(context.Message.Key),
            MessageBody = decodedMessage ?? context.Message.Value,
            IsRawMessage = decodedMessage == null,
            RetriedCount = retriedCount,
        };

        try
        {
            await _producerAccessor
                .GetProducer(DeadLetterQueueProducerName)
                .ProduceAsync(context.Message.Key, deadLetterMessage);
        }
        catch (Exception ex)
        {
            // if message not added to dead letter queue then set completed ACK as false
            context.ConsumerContext.AutoMessageCompletion = false;

            _logger.LogError(
                ex,
                "Exception while adding failed message to dead letter queue | {deadLetterMessage}",
                deadLetterMessage
            );

            throw;
        }
    }

    private static string? GetMessageKeyAsString(object messageKey)
    {
        // Check if the object is a byte array
        if (messageKey is byte[] byteArray)
        {
            // Convert byte array to string using UTF-8 encoding
            string result = Encoding.UTF8.GetString(byteArray);

            return result;
        }

        return null;
    }
}
