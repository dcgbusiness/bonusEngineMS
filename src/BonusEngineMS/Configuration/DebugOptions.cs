namespace BonusEngineMS.Configuration;

/// <summary>
/// Contains configuration options for debugging purposes.
/// </summary>
public class DebugOptions
{
    /// <summary>
    /// The configuration key used to identify the debug section in the configuration.
    /// </summary>
    public const string Key = "Debug";

    /// <summary>
    /// Gets or sets a value indicating whether the Kafka bus should be run.
    /// When set to true, the Kafka bus will be initialized and started.
    /// </summary>
    public bool IsKafkaBusEnabled { get; set; }

    /// <summary>
    /// Gets or sets the Redis connection string to use for debugging.
    /// This allows for connecting to different Redis instances during development.
    /// </summary>
    public string? RedisConnectionString { get; set; }
}
