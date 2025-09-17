using BonusEngineMS.Application.Cache.Contract;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace BonusEngineMS.Infrastructure.Persistance.Repository;

/// <summary>
///   A repository implementation for caching data in Redis.
///   This class is responsible for adding, checking, clearing and retrieving cache items.
/// </summary>
/// <remarks>
///  Initializes a new instance of the <see cref="RedisCacheRepository"/> class.
/// </remarks>
/// <param name="redisConnection">The Redis connection multiplexer.</param>
/// <param name="logger">The logger instance.</param>
/// <param name="redisCacheOptions">The Redis cache options.</param>
public class RedisCacheRepository(
    IConnectionMultiplexer redisConnection,
    ILogger<RedisCacheRepository> logger,
    IOptions<RedisCacheOptions> redisCacheOptions
) : ICacheRepository
{
    private readonly IConnectionMultiplexer _redisConnection = redisConnection;
    private readonly ILogger<RedisCacheRepository> _logger = logger;
    private readonly IDatabase _redisDatabase = redisConnection.GetDatabase();
    private readonly string _instanceName =
        redisCacheOptions.Value.InstanceName ?? "BonusEngineMS_";

    /// <summary>
    /// Adds a prefix to the key to avoid conflicts with other cache items.
    /// </summary>
    /// <param name="key">The key to add the prefix to.</param>
    /// <returns></returns>
    private string AddPrefix(string key) =>
        string.IsNullOrEmpty(_instanceName) ? key : $"{_instanceName}{key}";

    /// <inheritdoc />
    public async Task<bool> Add(string key, string value, TimeSpan? expiryTime)
    {
        key = AddPrefix(key);
        bool isNewMessage = await _redisDatabase.StringSetAsync(key, value, expiryTime);

        return isNewMessage;
    }

    /// <inheritdoc />
    public async Task<bool> IsPresent(string key)
    {
        key = AddPrefix(key);
        bool isNewMessage = await _redisDatabase.KeyExistsAsync(key);

        return isNewMessage;
    }

    /// <inheritdoc />
    public async Task<bool> Clear(string key)
    {
        key = AddPrefix(key);
        bool isNewMessage = await _redisDatabase.KeyDeleteAsync(key);

        return isNewMessage;
    }

    /// <inheritdoc />
    public async Task<string?> Get(string key)
    {
        key = AddPrefix(key);
        RedisValue? value = await _redisDatabase.StringGetAsync(key);

        return value;
    }
}
