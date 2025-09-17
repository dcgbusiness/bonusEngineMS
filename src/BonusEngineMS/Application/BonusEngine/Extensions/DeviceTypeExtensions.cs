namespace BonusEngineMS.Application.BonusEngine.Extensions;

using BonusEngineMS.Application.BonusEngine.BonusEngineEnum;
using BonusEngineMS.Application.BonusEngine.Enum;

/// <summary>
/// Extension methods for the DeviceType enum.
/// </summary>
public static class DeviceTypeExtensions
{
    /// <summary>
    /// Converts the DeviceType enum to the string representation expected by the BonusEngine third-party integration.
    /// </summary>
    /// <param name="deviceType">The DeviceType enum value to convert.</param>
    /// <returns>A string representation ("desktop" or "mobile") for BonusEngine integration.</returns>
    public static string ToBonusEngineContract(this DeviceType deviceType)
    {
        return deviceType switch
        {
            DeviceType.DESKTOP => BonusEngineDeviceType.Desktop,
            DeviceType.MOBILE => BonusEngineDeviceType.Mobile,
            _ => BonusEngineDeviceType.Desktop // Default to desktop if unknown value
        };
    }
}
