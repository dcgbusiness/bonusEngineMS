using BonusEngineMS.Infrastructure.Streaming.Handler;
using BonusEngineMS.Infrastructure.Streaming.Middleware;
using BonusEngineMS.Infrastructure.Streaming.Resolver;

namespace BonusEngineMS.Infrastructure.Streaming.Configuration;

using KafkaFlow;
using KafkaFlow.Serializer;
using Serilog.Core;

public static class KafkaConfigurations
{
    public static void AddKafkaConfigurations(
        this IServiceCollection services,
        IConfigurationRoot config,
        Logger logger
    )
    {
        // Added testing

        // ==> Use for local testing <==
        // const string topicName = "postgres.public.Players";

        // /!\ => The order of the middleware is important, the retry mechanism should be first <= /!\

        services.AddKafka(kafka =>
            kafka
                .UseConsoleLog()
                .AddCluster(cluster =>
                    cluster
                        .WithBrokers(new[] { config.GetSection("Kafka:BrokerUrl").Value })
                        .CreateTopicIfNotExists(
                            config.GetSection("Kafka:DeadLetterQueueName").Value,
                            config.GetSection("Kafka:DefaultTopicNumberOfPartitions").Get<int>(),
                            config.GetSection("Kafka:DefaultTopicReplicationFactor").Get<short>()
                        )
                        .AddProducer(
                            ConsumerDeadLetterQueueMiddleware.DeadLetterQueueProducerName,
                            producer =>
                                producer
                                    .DefaultTopic(
                                        config.GetSection("Kafka:DeadLetterQueueName").Value
                                    )
                                    .AddMiddlewares(m =>
                                        m.AddSerializer<
                                            JsonCoreSerializer,
                                            DeadLetterMessageTypeResolver
                                        >()
                                    )
                        )
                        .AddConsumer(consumer =>
                            consumer
                                .Topic($"^{config.GetSection("Kafka:PlayerTopicPrefix").Value}*")
                                .WithGroupId(config.GetSection("Kafka:ConsumerGroupId").Value)
                                .WithBufferSize(2)
                                .WithWorkersCount(1)
                                .WithManualMessageCompletion()
                                .WithAutoOffsetReset(AutoOffsetReset.Earliest)
                                .AddMiddlewares(middlewares =>
                                    middlewares
                                        .Add<ConsumerIdemponentCheckMiddleware>()
                                        .Add<ConsumerDeadLetterQueueMiddleware>()
                                        .AddDeserializer<
                                            JsonCoreDeserializer,
                                            GenericKafkaMessageTypeResolver
                                        >()
                                        .AddTypedHandlers(h =>
                                            h.AddHandler<GenericKafkaMessageHandler>()
                                                .WhenNoHandlerFound(context =>
                                                {
                                                    logger.Warning(
                                                        "No handler found. {Topic} | {Partition} | {Offset} ",
                                                        context.ConsumerContext.Topic,
                                                        context.ConsumerContext.Partition,
                                                        context.ConsumerContext.Offset
                                                    );
                                                })
                                        )
                                )
                        )
                        .AddConsumer(consumer =>
                            consumer
                                .Topic($"^{config.GetSection("Kafka:WalletTopicPrefix").Value}*")
                                .WithGroupId(config.GetSection("Kafka:ConsumerGroupId").Value)
                                .WithBufferSize(2)
                                .WithWorkersCount(1)
                                .WithManualMessageCompletion()
                                .WithAutoOffsetReset(AutoOffsetReset.Earliest)
                                .AddMiddlewares(middlewares =>
                                    middlewares
                                        .Add<ConsumerIdemponentCheckMiddleware>()
                                        .Add<ConsumerDeadLetterQueueMiddleware>()
                                        .AddDeserializer<
                                            JsonCoreDeserializer,
                                            GenericKafkaMessageTypeResolver
                                        >()
                                        .AddTypedHandlers(h =>
                                            h.AddHandler<GenericKafkaMessageHandler>()
                                                .WhenNoHandlerFound(context =>
                                                {
                                                    logger.Warning(
                                                        "No handler found. {Topic} | {Partition} | {Offset} ",
                                                        context.ConsumerContext.Topic,
                                                        context.ConsumerContext.Partition,
                                                        context.ConsumerContext.Offset
                                                    );
                                                })
                                        )
                                )
                        )
                )
                .SubscribeGlobalEvents(observers =>
                {
                    observers.MessageProduceCompleted.Subscribe(eventContext =>
                    {
                        logger.Information(
                            "Message is consumed, for the {Topic} | {Partition} | {Offset}",
                            eventContext.MessageContext.ProducerContext.Topic,
                            eventContext.MessageContext.ProducerContext.Partition,
                            eventContext.MessageContext.ProducerContext.Offset
                        );

                        return Task.CompletedTask;
                    });

                    observers.MessageProduceError.Subscribe(eventContext =>
                    {
                        logger.Error(
                            "Message is consume error, for the {Topic} | {Partition} | {Offset} | {Exception}",
                            eventContext.MessageContext.ProducerContext.Topic,
                            eventContext.MessageContext.ProducerContext.Partition,
                            eventContext.MessageContext.ProducerContext.Offset,
                            eventContext.Exception
                        );

                        return Task.CompletedTask;
                    });

                    observers.MessageConsumeStarted.Subscribe(eventContext =>
                    {
                        logger.Information(
                            "Message is being consumed, for the {Topic} | {Partition} | {Offset} | {GroupId}",
                            eventContext.MessageContext.ConsumerContext.Topic,
                            eventContext.MessageContext.ConsumerContext.Partition,
                            eventContext.MessageContext.ConsumerContext.Offset,
                            eventContext.MessageContext.ConsumerContext.GroupId
                        );
                        return Task.CompletedTask;
                    });

                    observers.MessageConsumeCompleted.Subscribe(eventContext =>
                    {
                        logger.Warning(
                            "Message consumed, for the {Topic} | {Partition} | {Offset} | {GroupId}",
                            eventContext.MessageContext.ConsumerContext.Topic,
                            eventContext.MessageContext.ConsumerContext.Partition,
                            eventContext.MessageContext.ConsumerContext.Offset,
                            eventContext.MessageContext.ConsumerContext.GroupId
                        );
                        return Task.CompletedTask;
                    });

                    observers.MessageConsumeError.Subscribe(eventContext =>
                    {
                        logger.Error(
                            "Message is consume error, for the {Topic} | {GroupId} | {Partition} | {Offset} | {Exception}",
                            eventContext.MessageContext.ConsumerContext.Topic,
                            eventContext.MessageContext.ConsumerContext.GroupId,
                            eventContext.MessageContext.ConsumerContext.Partition,
                            eventContext.MessageContext.ConsumerContext.Offset,
                            eventContext.Exception
                        );

                        return Task.CompletedTask;
                    });
                })
        );
    }
}
