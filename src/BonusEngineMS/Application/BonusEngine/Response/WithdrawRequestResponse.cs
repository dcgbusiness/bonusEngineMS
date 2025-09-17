using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Response model for withdrawal request operations.
/// Used to provide detailed information about a withdrawal request and its impact on bonuses.
/// Associated endpoint: POST /withdraw_request
/// </summary>
public class WithdrawRequestResponse
{
    /// <summary>
    /// HTTP status code of the response.
    /// </summary>
    [JsonPropertyName("status")]
    [JsonProperty("status")]
    public required int Status { get; set; }

    /// <summary>
    /// The detailed data about the withdrawal request result.
    /// </summary>
    [JsonPropertyName("data")]
    [JsonProperty("data")]
    public required WithdrawRequestData Data { get; set; }

    /// <summary>
    /// A message describing the result of the withdrawal request operation.
    /// </summary>
    [JsonPropertyName("message")]
    [JsonProperty("message")]
    public required string Message { get; set; }
}

/// <summary>
/// Data model containing detailed information about a withdrawal request.
/// </summary>
public class WithdrawRequestData
{
    /// <summary>
    /// The unique identifier of the user making the withdrawal request.
    /// </summary>
    [JsonPropertyName("user_id")]
    [JsonProperty("user_id")]
    public required string UserId { get; set; }

    /// <summary>
    /// The amount requested for withdrawal.
    /// </summary>
    [JsonPropertyName("requested_amount")]
    [JsonProperty("requested_amount")]
    public required decimal RequestedAmount { get; set; }

    /// <summary>
    /// The maximum amount that can be withdrawn without cancelling bonuses.
    /// </summary>
    [JsonPropertyName("max_withdraw_without_cancel_bonus")]
    [JsonProperty("max_withdraw_without_cancel_bonus")]
    public required decimal MaxWithdrawWithoutCancelBonus { get; set; }

    /// <summary>
    /// Flag indicating whether bonus cancellation is required for this withdrawal (0 = No, 1 = Yes).
    /// </summary>
    [JsonPropertyName("require_bonus_cancel")]
    [JsonProperty("require_bonus_cancel")]
    public required int RequireBonusCancel { get; set; }

    /// <summary>
    /// Amount of real money that would be lost if the withdrawal proceeds.
    /// </summary>
    [JsonPropertyName("real_lost_amount")]
    [JsonProperty("real_lost_amount")]
    public required decimal RealLostAmount { get; set; }

    /// <summary>
    /// Amount of bonus money that would be lost if the withdrawal proceeds.
    /// </summary>
    [JsonPropertyName("bonus_lost_amount")]
    [JsonProperty("bonus_lost_amount")]
    public required decimal BonusLostAmount { get; set; }

    /// <summary>
    /// Timestamp of the withdrawal request.
    /// </summary>
    [JsonPropertyName("timestamp")]
    [JsonProperty("timestamp")]
    public required string Timestamp { get; set; }
}
