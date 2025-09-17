using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Wallet.WalletEnum;

/// <summary>
/// Represents the various states a bonus can be in within the bonus engine.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum WalletBonusStatus
{
    /// <summary>
    /// The bonus is currently active and available for use.
    /// </summary>
    [EnumMember(Value = "ACTIVE")]
    ACTIVE = 0,

    /// <summary>
    /// The bonus has expired and is no longer valid.
    /// </summary>
    [EnumMember(Value = "EXPIRED")]
    EXPIRED = 1,

    /// <summary>
    /// The bonus has been manually or automatically cancelled.
    /// </summary>
    [EnumMember(Value = "CANCELLED")]
    CANCELED = 2,

    /// <summary>
    /// The bonus has been lost due to specific conditions not being met.
    /// </summary>
    [EnumMember(Value = "LOST")]
    LOST = 3,

    /// <summary>
    /// The bonus has been fully utilized and completed successfully.
    /// </summary>
    [EnumMember(Value = "COMPLETED")]
    COMPLETED = 4,
}
