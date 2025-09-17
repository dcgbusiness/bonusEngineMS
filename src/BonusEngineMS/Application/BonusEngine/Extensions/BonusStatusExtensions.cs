using BonusEngineMS.Application.BonusEngine.BonusEngineEnum;
using BonusEngineMS.Application.Wallet.WalletEnum;

namespace BonusEngineMS.Application.BonusEngine.Extensions;

/// <summary>
/// Extension methods for mapping BonusEngine status values to Wallet status enum values.
/// </summary>
public static class BonusStatusExtensions
{
    /// <summary>
    /// Converts a string BonusEngine bonus status to the corresponding WalletBonusStatus enum value.
    /// </summary>
    /// <param name="bonusStatus">The string bonus status from BonusEngine.</param>
    /// <returns>The corresponding WalletBonusStatus enum value.</returns>
    public static WalletBonusStatus ToWalletBonusStatus(this string bonusStatus)
    {
        return bonusStatus switch
        {
            BonusEngineBonusStatus.Active => WalletBonusStatus.ACTIVE,
            BonusEngineBonusStatus.Expired => WalletBonusStatus.EXPIRED,
            BonusEngineBonusStatus.Cancelled => WalletBonusStatus.CANCELED,
            BonusEngineBonusStatus.Lost => WalletBonusStatus.LOST,
            BonusEngineBonusStatus.Completed => WalletBonusStatus.COMPLETED,
            _ => WalletBonusStatus.ACTIVE // Default to ACTIVE if the status is not recognized
        };
    }
}
