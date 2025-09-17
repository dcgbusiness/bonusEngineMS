namespace BonusEngineMS.Application.BonusEngine.Enum;

/// <summary>
/// Enumeration representing the type of device. ( Used from MS to BonusEngine, use mapper to convert to 3rd party BonusEngine )
/// </summary>
public enum DeviceType
{
    /// <summary>
    /// Represents a desktop device.
    /// </summary>
    DESKTOP = 0,

    /// <summary>
    /// Represents a mobile device.
    /// </summary>
    MOBILE = 1,
}
