namespace BonusEngineMS.Configuration;

public class GamemanagementMsOptions
{
    public const string Key = "GameManagement";

    public string Url { get; set; } = null!;

    public string GamesUrl { get; set; } = null!;

    public string GamesByProviderUrl { get; set; } = null!;

    public string GameProvidersUrl { get; set; } = null!;
}
