namespace BonusEngineMS.Configuration;

/// <summary>
/// Configuration options for the Wallet microservice integration.
/// Contains URL endpoints for various bonus-related operations.
/// </summary>
public class WalletOptions
{
    /// <summary>
    /// Configuration key used for binding this options class from appsettings.json
    /// </summary>
    public const string Key = "Wallet";

    /// <summary>
    /// Base URL for the Wallet microservice
    /// </summary>
    public required string Url { get; set; }

    /// <summary>
    /// Endpoint URL for retrieving bonus engine balance information
    /// </summary>
    public required string BonusEngineBalanceUrl { get; set; }

    /// <summary>
    /// Endpoint URL for updating bonus status and information
    /// </summary>
    public required string BonusEngineUpdateBonusUrl { get; set; }

    /// <summary>
    /// Endpoint URL for allocating bonuses to users
    /// </summary>
    public required string BonusEngineAllocateBonusUrl { get; set; }

    /// <summary>
    /// Endpoint URL for retrieving bonus engine login information
    /// </summary>
    public required string GetBonusEngineLoginInfoEndpoint { get; set; }
}
