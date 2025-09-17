using BonusEngineMS.Infrastructure.Streaming.Model;

namespace BonusEngineMS.Infrastructure.Streaming.Resolver;

using KafkaFlow;
using IMessageTypeResolver = KafkaFlow.Middlewares.Serializer.Resolvers.IMessageTypeResolver;

public class DeadLetterMessageTypeResolver : IMessageTypeResolver
{
    private const string MessageType = "MessageType";

    public DeadLetterMessageTypeResolver() { }

    public async ValueTask<Type> OnConsumeAsync(IMessageContext context)
    {
        var typeName = context.Headers.GetString(MessageType);

        return await Task.FromResult(typeof(DeadLetterMessageModel));
    }

    public async ValueTask OnProduceAsync(IMessageContext context)
    {
        context.Headers.SetString(
            MessageType,
            $"{typeof(DeadLetterMessageModel)}, "
                + $"{context.Message.GetType().FullName}, "
                + $"{context.Message.GetType().Assembly.GetName().Name}"
        );

        await Task.CompletedTask;
    }
}
