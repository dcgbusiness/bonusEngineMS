using BonusEngineMS.Infrastructure.Streaming.Model;
using KafkaFlow;
using IMessageTypeResolver = KafkaFlow.Middlewares.Serializer.Resolvers.IMessageTypeResolver;

namespace BonusEngineMS.Infrastructure.Streaming.Resolver;

public class GenericKafkaMessageTypeResolver : IMessageTypeResolver
{
    private const string MessageType = "MessageType";

    /// <inheritdoc />
    public async ValueTask<Type> OnConsumeAsync(IMessageContext context)
    {
        await ValueTask.CompletedTask;

        return typeof(GenericKafkaMessageModel);
    }

    /// <inheritdoc />
    public async ValueTask OnProduceAsync(IMessageContext context)
    {
        await ValueTask.CompletedTask;

        context.Headers.SetString(
            MessageType,
            $"{context.Message.GetType().FullName}, {context.Message.GetType().Assembly.GetName().Name}"
        );
    }
}
