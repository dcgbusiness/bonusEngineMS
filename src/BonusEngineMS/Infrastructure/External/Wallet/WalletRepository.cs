using System.Text;
using System.Text.Json;
using BonusEngineMS.Application.BonusEngine.CallbackRequest;
using BonusEngineMS.Application.BonusEngine.MicroserviceResponse.WalletResponse;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using BonusEngineMS.Application.Wallet.Contract;
using BonusEngineMS.Application.Wallet.WalletMicroserviceRequest;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using BonusEngineMS.Infrastructure.Shared;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Infrastructure.External.Wallet;

/// <summary>
/// WalletRepository is a class that implements the IWalletRepository interface.
/// </summary>
public class WalletRepository(
    HttpClient httpClient,
    ILogger<WalletRepository> logger,
    IOptions<WalletOptions> walletOptions
) : IWalletRepository
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<WalletRepository> _logger = logger;
    private readonly IOptions<WalletOptions> _walletOptions = walletOptions;

    ///<inheritdoc/>
    public async Task<WalletMicroserviceBalanceResponse> GetBalance(Guid userId)
    {
        string? url =
            $"{_walletOptions.Value.Url}{_walletOptions.Value.BonusEngineBalanceUrl}".Replace(
                "{{userId}}",
                userId.ToString()
            );

        HttpRequestMessage? httpRequest = new(HttpMethod.Get, url);

        try
        {
            string? response = await _httpClient.SendAsyncData(
                httpRequest,
                _logger,
                Guid.Empty,
                false
            );

            return JsonSerializer.Deserialize<WalletMicroserviceBalanceResponse>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(
                e,
                $"Error: {e.Message}; on get balance request; user id: {userId.ToString()}"
            );

            throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
    }

    ///<inheritdoc/>
    public async Task<bool> AddBonus(BonusEngineCallbackAllocateBonusRequest request)
    {
        HttpRequestMessage? httpRequest =
            new(
                HttpMethod.Post,
                $"{_walletOptions.Value.Url}{_walletOptions.Value.BonusEngineAllocateBonusUrl}"
            );

        string json = JsonSerializer.Serialize<Bonus>(request.BonusData);

        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            await _httpClient.SendAsyncData(httpRequest, _logger, Guid.Empty, false);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on add bonus request; request: {json}");

            throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }

        return true;
    }

    ///<inheritdoc/>
    public async Task<WalletMicroserviceUpdateBonusResponse> BonusUpdated(
        WalletMicroserviceUpdateBonusCallbackRequest request
    )
    {
        HttpRequestMessage? httpRequest =
            new(
                HttpMethod.Put,
                $"{_walletOptions.Value.Url}{_walletOptions.Value.BonusEngineUpdateBonusUrl}"
            );

        string json = JsonSerializer.Serialize(request);

        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            string? response = await _httpClient.SendAsyncData(
                httpRequest,
                _logger,
                Guid.Empty,
                false
            );

            return JsonSerializer.Deserialize<WalletMicroserviceUpdateBonusResponse>(response)
                ?? throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
        catch (Exception e)
        {
            _logger.LogError(e, $"Error: {e.Message}; on bonus expired request; request: {json}");

            throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }
    }

    ///<inheritdoc/>
    public async Task<WalletMicroserviceLoginInfoResponse?> GetBonusEngineLoginInfo(Guid playerId)
    {
        HttpRequestMessage? requestToSend =
            new(
                HttpMethod.Get,
                $"{_walletOptions.Value.GetBonusEngineLoginInfoEndpoint.Replace("{{playerId}}", playerId.ToString())}"
            );

        string? content = await _httpClient.SendAsyncData(requestToSend, _logger);

        WalletMicroserviceLoginInfoResponse? bonusEnginePlayerLoginInfoData = null;

        try
        {
            bonusEnginePlayerLoginInfoData =
                JsonSerializer.Deserialize<WalletMicroserviceLoginInfoResponse>(content);
        }
        catch (Exception e)
        {
            _logger.LogWarning(
                $"Player {playerId} did not get wallet information; Error: {e.Message}"
            );

            throw new SecurityException.NotFoundException(ErrorCode.NOT_FOUND);
        }

        return bonusEnginePlayerLoginInfoData;
    }
}
