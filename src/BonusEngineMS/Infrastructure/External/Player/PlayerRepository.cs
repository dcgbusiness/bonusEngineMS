using System.Text.Json;
using BonusEngineMS.Application.Player.Contract;
using BonusEngineMS.Application.Player.Response;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using BonusEngineMS.Domain.Shared.Identity;
using BonusEngineMS.Infrastructure.Shared;

namespace BonusEngineMS.Infrastructure.External.Player;

using Microsoft.Extensions.Options;

public class PlayerRepository : IPlayerRepository
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PlayerRepository> _logger;
    private readonly IOptions<PlayerOptions> _playerOptions;

    public PlayerRepository(
        HttpClient httpClient,
        ILogger<PlayerRepository> logger,
        IOptions<PlayerOptions> playerOptions
    )
    {
        _httpClient = httpClient;
        _logger = logger;
        _playerOptions = playerOptions;
    }

    /// <inheritdoc />
    public async Task<InternalIdentityResponse> RetrievePlayerIdentity(Guid playerId)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_playerOptions.Value.Url}{_playerOptions.Value.GetIdentityInfo}"
        );
        request.Headers.Add(
            "X-User-Json",
            JsonSerializer.Serialize(new InternalIdentity { PlayerId = playerId })
        );

        try
        {
            var response = await _httpClient.SendAsyncData(request, _logger);

            return JsonSerializer.Deserialize<InternalIdentityResponse>(
                    response,
                    new JsonSerializerOptions() { PropertyNameCaseInsensitive = true }
                ) ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(
                e,
                $"Error: {e.Message}; on send get identity info request; actorId: {playerId}"
            );
            throw new SecurityException.InternalException(ErrorCode.NOT_FOUND);
        }
    }
}
