using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.BonusEngine.Response
{
    /// <summary>
    /// Actual response model from the bonus engine API
    /// </summary>
    public class BonusEngineApiResponse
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
        public object? Data { get; set; }
    }

    /// <summary>
    /// Response model for applying a bonus code through the bonus engine
    /// </summary>
    public class ApplyBonusCodeResponse
    {
        /// <summary>
        /// Status code of the response
        /// </summary>
        [JsonPropertyName("status_code")]
        public int StatusCode { get; set; }

        /// <summary>
        /// Status message of the response
        /// </summary>
        [JsonPropertyName("status_message")]
        public string StatusMessage { get; set; } = string.Empty;

        /// <summary>
        /// Data returned from the bonus engine
        /// </summary>
        [JsonPropertyName("data")]
        public ApplyBonusCodeData? Data { get; set; }
    }

    /// <summary>
    /// Data returned from applying a bonus code
    /// </summary>
    public class ApplyBonusCodeData
    {
        /// <summary>
        /// Indicates if the bonus code application was successful
        /// </summary>
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        /// <summary>
        /// The ID of the bonus that was applied, if successful
        /// </summary>
        [JsonPropertyName("bonus_id")]
        public Guid? BonusId { get; set; }

        /// <summary>
        /// Error message if the bonus code application failed
        /// </summary>
        [JsonPropertyName("error_message")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Error code if the bonus code application failed
        /// </summary>
        [JsonPropertyName("error_code")]
        public int? ErrorCode { get; set; }
    }

    /// <summary>
    /// Success data from the bonus engine
    /// </summary>
    public class BonusEngineSuccessData
    {
        [JsonPropertyName("user_id")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("campaign_id")]
        public string CampaignId { get; set; } = string.Empty;
    }
}