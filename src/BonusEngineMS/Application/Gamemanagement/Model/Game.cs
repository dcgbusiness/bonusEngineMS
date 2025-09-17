using System.Text.Json.Serialization;

namespace BonusEngineMS.Application.Gamemanagement.Model;

public class Game
{
    [JsonPropertyName("id")]
    public GameId Id { get; set; }

    [JsonPropertyName("gameSlug")]
    public string GameSlug { get; set; }

    [JsonPropertyName("gameCode")]
    public string GameCode { get; set; }

    [JsonPropertyName("gameProviderId")]
    public GameProviderId GameProviderId { get; set; }

    [JsonPropertyName("gameProvider")]
    public GameProvider GameProvider { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("images")]
    public string? Images { get; set; }

    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }

    [JsonPropertyName("category")]
    public ICollection<string> Category { get; set; }

    [JsonPropertyName("subCategory")]
    public ICollection<string>? SubCategory { get; set; }

    [JsonPropertyName("extra")]
    public string Extra { get; set; }

    [JsonPropertyName("demoUrl")]
    public string? DemoUrl { get; set; }

    [JsonPropertyName("freebetSupport")]
    public bool FreebetSupport { get; set; }

    [JsonPropertyName("demoSupport")]
    public bool DemoSupport { get; set; }

    [JsonPropertyName("volatility")]
    public int? Volatility { get; set; }

    [JsonPropertyName("rtp")]
    public decimal? RTP { get; set; }

    [JsonPropertyName("hitRatio")]
    public decimal? HitRatio { get; set; }
}
