using System.Text.Json;
using BonusEngineMS.Application.Sportsbook.Response;

namespace BonusEngineMS.Application.Altenar.Contract;

public interface ISportsbookRepository
{
    public Task<IEnumerable<AvailableSportsResponse>> RetrieveSports();

    public Task<IEnumerable<MicroserviceCategoryResponse>> RetrieveCategoryDetails(
        string sportId,
        string? categoryId
    );

    public Task<IEnumerable<MicroserviceChampionshipResponse>> RetrieveChampionShipDetails(
        string sportsId,
        string? categoryId,
        string? championShipId
    );

    public Task<IEnumerable<MicroserviceEventsResponse>> RetrieveEvents(
        string sportsId,
        string categoryId,
        string championShipId
    );

    Task<IEnumerable<JsonElement>> RetrieveEventMarkets(string eventId);
}
