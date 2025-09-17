using BonusEngineMS.Application.Altenar.Contract;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.Cache.Contract;
using BonusEngineMS.Application.Gamemanagement.Contract;
using BonusEngineMS.Application.Player.Contract;
using BonusEngineMS.Application.Wallet.Contract;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared;
using BonusEngineMS.Infrastructure.External.Altenar;
using BonusEngineMS.Infrastructure.External.BonusEngine;
using BonusEngineMS.Infrastructure.External.Gamemanagement.Repository;
using BonusEngineMS.Infrastructure.External.Player;
using BonusEngineMS.Infrastructure.External.Wallet;
using BonusEngineMS.Infrastructure.Persistance.Repository;
using BonusEngineMS.Infrastructure.Shared;
using BonusEngineMS.Infrastructure.Streaming.Configuration;

namespace BonusEngineMS.Infrastructure;

using Microsoft.Extensions.Options;
using Serilog.Core;
using StackExchange.Redis;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection serviceCollection,
        IConfigurationRoot configurationRoot,
        Logger logger
    )
    {
        serviceCollection.AddScoped<SystemClockProvider>();

        serviceCollection.AddScoped<SystemClock>(sp =>
            sp.GetRequiredService<SystemClockProvider>().GetClock()
        );

        serviceCollection.AddPersistence(configurationRoot);
        serviceCollection.AddCache(configurationRoot);
        serviceCollection.AddExternal(configurationRoot);
        serviceCollection.AddKafkaConfigurations(configurationRoot, logger);
        return serviceCollection;
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection serviceCollection,
        IConfigurationRoot? configurationRoot
    )
    {
        return serviceCollection;
    }

    public static IServiceCollection AddCache(
        this IServiceCollection serviceCollection,
        IConfigurationRoot configurationRoot
    )
    {
        var redisConnectionString = configurationRoot
            .GetSection("RedisSettings:ConnectionString")
            .Value;

#if DEBUG
        DebugOptions? debugOptions = configurationRoot
            .GetSection(DebugOptions.Key)
            .Get<DebugOptions>();
        if (debugOptions != null && !string.IsNullOrEmpty(debugOptions.RedisConnectionString))
        {
            redisConnectionString = debugOptions.RedisConnectionString;
            Console.WriteLine(
                $"Running in DEBUG mode with custom Redis connection: {redisConnectionString}"
            );
        }
#endif

        // Register Redis ConnectionMultiplexer as a singleton
        serviceCollection.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(ConfigurationOptions.Parse(redisConnectionString))
        );

        serviceCollection.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnectionString;
            options.InstanceName = configurationRoot.GetSection("RedisSettings:KeyPrefix").Value;
        });

        serviceCollection.AddScoped<ICacheRepository, RedisCacheRepository>();

        return serviceCollection;
    }

    private static IServiceCollection AddExternal(
        this IServiceCollection serviceCollection,
        IConfigurationRoot? configurationRoot
    )
    {
        serviceCollection.AddHttpClient<IGamemanagementRepository, GamemanagementRepository>(
            (IServiceProvider serviceProvider, HttpClient client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<GamemanagementMsOptions>>()
                    .Value;

                client.BaseAddress = new Uri($"{options.Url}");
            }
        );

        serviceCollection.AddHttpClient<IBonusEngineRepository, BonusEngineRepository>(
            (IServiceProvider serviceProvider, HttpClient client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<BonusEngineOptions>>()
                    .Value;

                client.BaseAddress = new Uri($"{options.Url}");
            }
        );

        serviceCollection.AddHttpClient<IPlayerRepository, PlayerRepository>(
            (IServiceProvider serviceProvider, HttpClient client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<PlayerOptions>>().Value;

                client.BaseAddress = new Uri($"{options.Url}");
            }
        );

        serviceCollection.AddHttpClient<IWalletRepository, WalletRepository>(
            (IServiceProvider serviceProvider, HttpClient client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<WalletOptions>>().Value;

                client.BaseAddress = new Uri($"{options.Url}");
            }
        );

        serviceCollection.AddHttpClient<ISportsbookRepository, SportsbookRepository>(
            (IServiceProvider serviceProvider, HttpClient client) =>
            {
                var options = serviceProvider
                    .GetRequiredService<IOptions<SportsbookManagementOptions>>()
                    .Value;

                client.BaseAddress = new Uri($"{options.Url}");
            }
        );

        return serviceCollection;
    }
}
