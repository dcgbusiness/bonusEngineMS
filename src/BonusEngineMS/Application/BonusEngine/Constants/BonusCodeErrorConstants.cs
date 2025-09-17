namespace BonusEngineMS.Application.BonusEngine.Constants;

/// <summary>
/// Constants for bonus code error types
/// </summary>
public static class BonusCodeErrorConstants
{
    /// <summary>
    /// Error indicating that the campaign code is invalid or has expired.
    /// </summary>
    public const string CAMPAIGN_CODE_INVALID_OR_EXPIRED = "CAMPAIGN_CODE_INVALID_OR_EXPIRED";

    /// <summary>
    /// Error indicating that the campaign has already been applied.
    /// </summary>
    public const string CAMPAIGN_ALREADY_APPLIED = "CAMPAIGN_ALREADY_APPLIED";

    /// <summary>
    /// Error indicating that the campaign code is missing.
    /// </summary>
    public const string CAMPAIGN_CODE_MISSING = "CAMPAIGN_CODE_MISSING";
}
