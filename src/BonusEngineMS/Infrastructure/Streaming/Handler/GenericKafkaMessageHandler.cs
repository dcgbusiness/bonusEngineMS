using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Infrastructure.Streaming.Model;

namespace BonusEngineMS.Infrastructure.Streaming.Handler;

using System.Text.Json;
using KafkaFlow;

public class GenericKafkaMessageHandler : IMessageHandler<GenericKafkaMessageModel>
{
    private readonly string OPERATION_UPDATED = "_Updated";
    private readonly string OPERATION_CREATED = "_Created";

    private readonly ILogger<GenericKafkaMessageHandler> _logger;
    private readonly IServiceProvider _serviceProvider;

    public GenericKafkaMessageHandler(
        ILogger<GenericKafkaMessageHandler> logger,
        IServiceProvider serviceProvider
    )
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task Handle(IMessageContext context, GenericKafkaMessageModel message)
    {
        context.ConsumerContext.AutoMessageCompletion = false;

        _logger.LogInformation(
            "The following {message} is being consumed, with table {name}",
            message.Payload,
            message.TableName
        );

        if (!message.TableName.Contains("EventOutbox"))
            await Task.CompletedTask;

        _logger.LogInformation("{Payload} being consumed of {type}", message.Payload, message.Type);

        using (var scope = _serviceProvider.CreateScope())
        {
            var bonusEngineOrchestrator =
                scope.ServiceProvider.GetRequiredService<IBonusEngineOrchestrator>();

            await bonusEngineOrchestrator.OrchestratesBonusEngineNotification(
                message.Payload,
                message.Type
            );
        }

        await Task.CompletedTask;
    }
}
