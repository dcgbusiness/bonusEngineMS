namespace BonusEngineMS.Application.BonusEngine.BonusEngineEnum;

/// <summary>
/// Constants representing the string values for bonus status enum when communicating with BonusEngine third-party integration.
/// </summary>
public static class BonusEngineBonusStatus
{
    /// <summary>
    /// Represents an active bonus.
    /// </summary>
    public const string Active = "ACTIVE";

    /// <summary>
    /// Represents an expired bonus.
    /// </summary>
    public const string Expired = "EXPIRED";

    /// <summary>
    /// Represents a cancelled bonus.
    /// </summary>
    public const string Cancelled = "CANCELLED";

    /// <summary>
    /// Represents a lost bonus.
    /// </summary>
    public const string Lost = "LOST";

    /// <summary>
    /// Represents a completed bonus.
    /// </summary>
    public const string Completed = "COMPLETED";
}
