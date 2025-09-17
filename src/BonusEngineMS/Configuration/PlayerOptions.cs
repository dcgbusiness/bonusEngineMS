namespace BonusEngineMS.Configuration;

public class PlayerOptions
{
    public const string Key = "Player";

    public string Url { get; set; }

    public string GetIdentityInfo { get; set; } = null!;
}
