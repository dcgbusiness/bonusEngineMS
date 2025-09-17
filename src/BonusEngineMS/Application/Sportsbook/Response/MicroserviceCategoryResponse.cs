using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Sportsbook.Response;

public record MicroserviceCategoryResponse
{
    [JsonPropertyName("categoryId")]
    public int CategoryId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}
