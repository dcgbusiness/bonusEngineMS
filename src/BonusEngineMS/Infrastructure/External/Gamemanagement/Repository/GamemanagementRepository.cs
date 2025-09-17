using System.Text.Json;
using BonusEngineMS.Application.Gamemanagement.Contract;
using BonusEngineMS.Application.Gamemanagement.Model;
using BonusEngineMS.Configuration;
using BonusEngineMS.Infrastructure.External.Gamemanagement.Convertors;
using BonusEngineMS.Infrastructure.Shared;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Infrastructure.External.Gamemanagement.Repository;

public class GamemanagementRepository : IGamemanagementRepository
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<GamemanagementMsOptions> _gamemanagementMsOptions;
    private readonly ILogger<GamemanagementRepository> _logger;

    public GamemanagementRepository(
        IOptions<GamemanagementMsOptions> gamemanagementMsOptions,
        HttpClient httpClient,
        ILogger<GamemanagementRepository> logger
    )
    {
        _gamemanagementMsOptions = gamemanagementMsOptions;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<Game>> GetGames(string? gameProvider)
    {
        string requestUrl;

        if (string.IsNullOrEmpty(gameProvider))
        {
            requestUrl =
                $"{_gamemanagementMsOptions.Value.Url}{_gamemanagementMsOptions.Value.GamesUrl}";
        }
        else
        {
            requestUrl =
                $"{_gamemanagementMsOptions.Value.Url}{_gamemanagementMsOptions.Value.GamesByProviderUrl}".Replace(
                    "{{gameProvider}}",
                    gameProvider
                );
        }

        var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);

        var response = await _httpClient.SendAsyncData(request, _logger);

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new GameIdConverter(),
                new GameProviderIdConverter(),
                new GameAgreegatorIdConverter()
            }
        };

        var games = JsonSerializer.Deserialize<IEnumerable<Game>>(response, options);

        return games;
    }

    public async Task<IEnumerable<GameProvider>> GetListOfGamesProviders()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_gamemanagementMsOptions.Value.Url}{_gamemanagementMsOptions.Value.GameProvidersUrl}"
        );

        var response = await _httpClient.SendAsyncData(request, _logger);

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new GameIdConverter(),
                new GameProviderIdConverter(),
                new GameAgreegatorIdConverter()
            }
        };

        var gameProviders = JsonSerializer.Deserialize<IEnumerable<GameProvider>>(
            response,
            options
        );

        return gameProviders;
    }
}
