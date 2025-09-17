namespace BonusEngineMS.Configuration;

public class RateLimitOptions
{
    public const string Key = "RateLimit";

    public int GamesPermitLimit { get; set; }

    public int GamesWindowInSeconds { get; set; }

    public int GamesQueueLimit { get; set; }

    public int SportsPermitLimit { get; set; }

    public int SportsWindowInSeconds { get; set; }

    public int SportsQueueLimit { get; set; }

    public int BalancePermitLimit { get; set; }

    public int BalanceWindowInSeconds { get; set; }

    public int BalanceQueueLimit { get; set; }
}
