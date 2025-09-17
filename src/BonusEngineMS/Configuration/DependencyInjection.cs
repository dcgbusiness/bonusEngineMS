namespace BonusEngineMS.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddConfigurationResolution(
        this IServiceCollection serviceCollection,
        IConfigurationRoot? configuration
    )
    {
        serviceCollection.Configure<GamemanagementMsOptions>(
            configuration?.GetSection(GamemanagementMsOptions.Key)
        );
        serviceCollection.Configure<RateLimitOptions>(
            configuration?.GetSection(RateLimitOptions.Key)
        );
        serviceCollection.Configure<ExceptionOptions>(
            configuration?.GetSection(ExceptionOptions.Key)
        );
        serviceCollection.Configure<SwaggerOptions>(configuration?.GetSection(SwaggerOptions.Key));
        serviceCollection.Configure<BonusEngineOptions>(
            configuration?.GetSection(BonusEngineOptions.Key)
        );
        serviceCollection.Configure<OutboxOptions>(configuration?.GetSection(OutboxOptions.Key));
        serviceCollection.Configure<KafkaOptions>(configuration?.GetSection(KafkaOptions.Key));
        serviceCollection.Configure<RedisOptions>(configuration?.GetSection(RedisOptions.Key));
        serviceCollection.Configure<PlayerOptions>(configuration?.GetSection(PlayerOptions.Key));
        serviceCollection.Configure<WalletOptions>(configuration?.GetSection(WalletOptions.Key));
        serviceCollection.Configure<SportsbookManagementOptions>(
            configuration?.GetSection(SportsbookManagementOptions.Key)
        );
        return serviceCollection;
    }
}
