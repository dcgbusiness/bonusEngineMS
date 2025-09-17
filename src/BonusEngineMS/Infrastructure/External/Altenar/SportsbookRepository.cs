using System.Text.Json;
using BonusEngineMS.Application.Altenar.Contract;
using BonusEngineMS.Application.Player.Response;
using BonusEngineMS.Application.Sportsbook.Response;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using BonusEngineMS.Infrastructure.Shared;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Infrastructure.External.Altenar;

public class SportsbookRepository : ISportsbookRepository
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SportsbookRepository> _logger;
    private readonly IOptions<SportsbookManagementOptions> _altenarOptions;

    public SportsbookRepository(
        HttpClient httpClient,
        ILogger<SportsbookRepository> logger,
        IOptions<SportsbookManagementOptions> altenarOptions
    )
    {
        _httpClient = httpClient;
        _logger = logger;
        _altenarOptions = altenarOptions;
    }

    public async Task<IEnumerable<AvailableSportsResponse>> RetrieveSports()
    {
        var sportsUrl = _altenarOptions.Value.Url + _altenarOptions.Value.SportsUrl;

        var request = new HttpRequestMessage(HttpMethod.Get, sportsUrl);

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<IEnumerable<AvailableSportsResponse>>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on get sports");
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }

    public async Task<IEnumerable<MicroserviceCategoryResponse>> RetrieveCategoryDetails(
        string sportId,
        string? categoryId
    )
    {
        var categoriesUrl =
            _altenarOptions.Value.Url
            + _altenarOptions
                .Value.CategoriesUrl.Replace("{{sportId}}", sportId)
                .Replace("{{categoryId}}", categoryId ?? string.Empty);

        var request = new HttpRequestMessage(HttpMethod.Get, categoriesUrl);

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<IEnumerable<MicroserviceCategoryResponse>>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on get categories");
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }

    public async Task<IEnumerable<MicroserviceChampionshipResponse>> RetrieveChampionShipDetails(
        string sportsId,
        string? categoryId,
        string? championShipId
    )
    {
        var championshipsUrls =
            _altenarOptions.Value.Url
            + _altenarOptions
                .Value.ChampionshipsUrl.Replace("{{sportId}}", sportsId)
                .Replace("{{categoryId}}", categoryId ?? string.Empty)
                .Replace("{{championshipId}}", championShipId ?? string.Empty);

        var request = new HttpRequestMessage(HttpMethod.Get, championshipsUrls);

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<IEnumerable<MicroserviceChampionshipResponse>>(
                    response
                ) ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on get championships");
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }

    public async Task<IEnumerable<MicroserviceEventsResponse>> RetrieveEvents(
        string sportsId,
        string categoryId,
        string championShipId
    )
    {
        var eventsUrls =
            _altenarOptions.Value.Url
            + _altenarOptions
                .Value.EventsUrl.Replace("{{sportId}}", sportsId)
                .Replace("{{categoryId}}", categoryId)
                .Replace("{{championshipId}}", championShipId);

        var request = new HttpRequestMessage(HttpMethod.Get, eventsUrls);

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<IEnumerable<MicroserviceEventsResponse>>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on get championships");
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }

    public async Task<IEnumerable<JsonElement>> RetrieveEventMarkets(string eventId)
    {
        var eventsUrls =
            _altenarOptions.Value.Url
            + _altenarOptions.Value.EventMarketsUrl.Replace("{{eventId}}", string.Empty);

        var request = new HttpRequestMessage(HttpMethod.Get, eventsUrls);

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<IEnumerable<JsonElement>>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on get markets; eventId: {eventId}");
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }
}
