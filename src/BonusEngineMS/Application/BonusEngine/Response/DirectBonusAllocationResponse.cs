using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.Response;

/// <summary>
/// Actual response model from the bonus engine API
/// </summary>
public class BonusEngineDirectBonusAllocationResponse
{
    /// <summary>
    /// Status code of the response
    /// </summary>
    [JsonPropertyName("status")]
    public int Status { get; set; }

    /// <summary>
    /// Status message of the response
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Data returned from the bonus engine
    /// </summary>
    [JsonPropertyName("data")]
    public BonusEngineDirectBonusAllocationData? Data { get; set; }
}

/// <summary>
/// Data returned from direct bonus allocation
/// </summary>
public class BonusEngineDirectBonusAllocationData
{
    /// <summary>
    /// The user ID for whom the bonus was allocated
    /// </summary>
    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The unique identifier for the bonus allocation
    /// </summary>
    [JsonPropertyName("allocation_id")]
    public string AllocationId { get; set; } = string.Empty;
}
