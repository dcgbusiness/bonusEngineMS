using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.BonusEngine.Orchestrator;
using BonusEngineMS.Application.BonusEngine.Service;
using BonusEngineMS.Application.Microservice.Contract;
using BonusEngineMS.Application.Microservice.Service;

namespace BonusEngineMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection serviceCollection,
        IConfigurationRoot configurationRoot
    )
    {
        serviceCollection.AddScoped<IMicroServiceOperation, MicroServiceOperation>();
        serviceCollection.AddScoped<IBonusEngineService, BonusEngineService>();
        serviceCollection.AddScoped<IBonusEngineOrchestrator, BonusEngineOrchestrator>();
        return serviceCollection;
    }
}
