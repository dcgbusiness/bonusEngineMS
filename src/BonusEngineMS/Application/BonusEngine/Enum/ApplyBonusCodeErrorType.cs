namespace BonusEngineMS.Application.BonusEngine.Enum;

/// <summary>
/// Enum representing the different types of bonus code errors that can occur.
/// </summary>
public enum ApplyBonusCodeErrorType
{
    /// <summary>
    /// The bonus code is invalid or does expired.
    /// </summary>
    CAMPAIGN_CODE_INVALID_OR_EXPIRED,

    /// <summary>
    /// The bonus code has already applied.
    /// </summary>
    CAMPAIGN_ALREADY_APPLIED,

    /// <summary>
    /// The bonus code is missing.
    /// </summary>
    CAMPAIGN_CODE_MISSING,

    /// <summary>
    /// An unknown error occurred.
    /// </summary>
    UNKNOWN_ERROR
}
