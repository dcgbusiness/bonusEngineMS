namespace BonusEngineMS.Application.Player.Response;

using System.Text.Json.Serialization;

public record InternalIdentityResponse
{
    [JsonPropertyName("playerId")]
    /// <summary>
    /// Identifier of the player.
    /// </summary>
    public Guid PlayerId { get; init; }

    [JsonPropertyName("firstName")]
    public string FirstName { get; init; }

    [JsonPropertyName("lastName")]
    public string LastName { get; init; }

    [JsonPropertyName("dateOfBirth")]
    public DateTime DateOfBirth { get; init; }

    [JsonPropertyName("city")]
    public string City { get; init; }

    [JsonPropertyName("postCode")]
    public string PostCode { get; init; }

    [JsonPropertyName("languageCode")]
    public string LanguageCode { get; init; }

    [JsonPropertyName("countryCode")]
    public string CountryCode { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; }

    [JsonPropertyName("cpfNumber")]
    /// <summary>
    /// Unique CPF number of the player.
    /// </summary>
    public string CpfNumber { get; init; }

    [JsonPropertyName("userName")]
    public string UserName { get; init; }

    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("isComplete")]
    public bool IsComplete { get; set; }

    [JsonPropertyName("affiliateId")]
    public string AffiliateId { get; set; }

    [JsonPropertyName("affiliatePartner")]
    public string AffiliatePartner { get; set; }

    [JsonPropertyName("cid")]
    public string Cid { get; set; }
}
