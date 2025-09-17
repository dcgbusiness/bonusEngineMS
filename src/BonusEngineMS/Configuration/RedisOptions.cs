namespace BonusEngineMS.Configuration;

public class RedisOptions
{
    public const string Key = "RedisSettings";

    public string ConnectionString { get; set; }

    public string KeyPrefix { get; set; }

    public string ProcessedMessagesKeyName { get; set; }

    public int ProcessingExpireInSeconds { get; set; }

    public int ProcessedExpireInSeconds { get; set; }

    public int JwtTokenExpiresInDays { get; set; }
}
