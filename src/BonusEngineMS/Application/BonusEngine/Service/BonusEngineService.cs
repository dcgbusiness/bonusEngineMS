using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BonusEngineMS.Application.Altenar.Contract;
using BonusEngineMS.Application.BonusEngine.BonusEngineEnum;
using BonusEngineMS.Application.BonusEngine.CallbackRequest;
using BonusEngineMS.Application.BonusEngine.CallbackResponse;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.BonusEngine.Extensions;
using BonusEngineMS.Application.BonusEngine.Model;
using BonusEngineMS.Application.BonusEngine.Request;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Application.Cache.Contract;
using BonusEngineMS.Application.Event.IntegrationEvent;
using BonusEngineMS.Application.Gamemanagement.Contract;
using BonusEngineMS.Application.Gamemanagement.Extensions;
using BonusEngineMS.Application.Gamemanagement.Response;
using BonusEngineMS.Application.Player.Contract;
using BonusEngineMS.Application.Sportsbook.Response;
using BonusEngineMS.Application.Utils;
using BonusEngineMS.Application.Wallet.Contract;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Application.BonusEngine.Service;

/// <inheritdoc/>
/// <summary>
/// Initializes a new instance of the <see cref="BonusEngineService"/> class.
/// </summary>
public class BonusEngineService(
    IPlayerRepository playerRepository,
    IWalletRepository walletRepository,
    IBonusEngineRepository bonusEngineRepository,
    ICacheRepository cacheRepository,
    ILogger<BonusEngineService> logger,
    IOptions<RedisOptions> redisOptions,
    IOptions<BonusEngineOptions> bonusEngineOptions,
    ISportsbookRepository sportsbookRepository,
    IGamemanagementRepository gamemanagementRepository
) : IBonusEngineService
{
    private readonly IGamemanagementRepository _gamemanagementRepository = gamemanagementRepository;
    private readonly IPlayerRepository _playerRepository = playerRepository;
    private readonly IWalletRepository _walletRepository = walletRepository;
    private readonly IBonusEngineRepository _bonusEngineRepository = bonusEngineRepository;
    private readonly ISportsbookRepository _sportsbookRepository = sportsbookRepository;
    private readonly ICacheRepository _cacheRepository = cacheRepository;
    private readonly IOptions<BonusEngineOptions> _bonusEngineOptions = bonusEngineOptions;
    private readonly IOptions<RedisOptions> _redisOptions = redisOptions;
    private readonly ILogger<BonusEngineService> _logger = logger;

    /// <inheritdoc/>
    public async Task<BonusEngineCallbackBalanceResponse> HandleBalanceCallback(
        JsonElement request,
        string signatureHeader
    )
    {
        await VerifySignature(request, signatureHeader);

        return await HandleBalanceCallbackInternal(request);
    }

    /// <inheritdoc/>
    public async Task<BonusEngineCallbackUpdateBonusResponse> HandleUpdateBonusCallback(
        JsonElement request,
        string signatureHeader
    )
    {
        await VerifySignature(request, signatureHeader);
        return await HandleUpdateBonusCallbackInternal(request);
    }

    /// <inheritdoc/>
    public async Task<BonusEngineCallbackAllocateBonusResponse> HandleAllocateBonusCallback(
        JsonElement request,
        string signatureHeader
    )
    {
        await VerifySignature(request, signatureHeader);
        return await HandleAllocateBonusCallbackInternal(request);
    }

    private Task VerifySignature(JsonElement request, string signatureHeader)
    {
        if (string.IsNullOrEmpty(signatureHeader))
        {
            _logger.LogError($"Undefined data obtained: {request}");
            throw new SecurityException.BadRequestException(ErrorCode.NOT_FOUND);
        }

        string jsonData = request.ToString();
        byte[] hash;
        hash = SHA256.HashData(Encoding.UTF8.GetBytes(jsonData));

        // Verify the signature
        bool isSignatureValid = SignatureVerifier.Verify(
            hash,
            signatureBase64: signatureHeader,
            publicKey: _bonusEngineOptions.Value.ExternalPublicKey
        );

        if (!isSignatureValid)
        {
            _logger.LogError($"Invalid signature: {signatureHeader}");
            throw new SecurityException.UnauthorizedAccessException(ErrorCode.ACCESS_UNAUTHORIZED);
        }

        return Task.CompletedTask;
    }

    private async Task<BonusEngineCallbackBalanceResponse> HandleBalanceCallbackInternal(
        JsonElement request
    )
    {
        string? serializedRequest = JsonSerializer.Serialize(request);

        BonusEngineBalanceRequest? bonusEngineBalanceRequest =
            JsonSerializer.Deserialize<BonusEngineBalanceRequest>(serializedRequest);

        MicroserviceResponse.WalletResponse.WalletMicroserviceBalanceResponse? walletResponse =
            await _walletRepository.GetBalance(userId: bonusEngineBalanceRequest.UserId);

        // Logic to handle balance callback
        return new BonusEngineCallbackBalanceResponse
        {
            Status = 200,
            Message = "BALANCE CALLBACK SUCCESS",
            Data = new BonusEngineCallbackDataResponse
            {
                UserId = bonusEngineBalanceRequest.UserId.ToString(),
                Username = walletResponse.Username,
                RealWalletBalance = walletResponse.RealWalletBalance,
                BonusWalletBalance = walletResponse.BonusWalletBalance,
                Timestamp = walletResponse.Timestamp
            }
        };
    }

    private async Task<BonusEngineCallbackUpdateBonusResponse> HandleUpdateBonusCallbackInternal(
        JsonElement request
    )
    {
        string? serializedRequest = JsonSerializer.Serialize(request);

        BonusEngineUpdateBonusCallbackRequest? updateBonusRequest =
            JsonSerializer.Deserialize<BonusEngineUpdateBonusCallbackRequest>(serializedRequest);

        MicroserviceResponse.WalletResponse.WalletMicroserviceUpdateBonusResponse? bonusEngineCallbackUpdateBonusResponse =
            await _walletRepository.BonusUpdated(
                new()
                {
                    UserId = updateBonusRequest.UserId,
                    BonusId = updateBonusRequest.BonusId,
                    BonusStatus = updateBonusRequest.BonusStatus.ToWalletBonusStatus(),
                    RealAmountChange = updateBonusRequest.RealAmountChange,
                    BonusAmountChange = updateBonusRequest.BonusAmountChange,
                    RealWalletBalance = updateBonusRequest.RealWalletBalance,
                    BonusWalletBalance = updateBonusRequest.BonusWalletBalance,
                }
            );

        return new BonusEngineCallbackUpdateBonusResponse
        {
            Status = 200,
            Message = "Bonus status updated successfully",
            Data = new BonusEngineCallbackDataResponse
            {
                UserId = updateBonusRequest.UserId,
                Username = bonusEngineCallbackUpdateBonusResponse.Username,
                RealWalletBalance = bonusEngineCallbackUpdateBonusResponse.RealWalletBalance,
                BonusWalletBalance = bonusEngineCallbackUpdateBonusResponse.BonusWalletBalance,
                Timestamp = bonusEngineCallbackUpdateBonusResponse.Timestamp
            }
        };
    }

    private async Task<BonusEngineCallbackAllocateBonusResponse> HandleAllocateBonusCallbackInternal(
        JsonElement request
    )
    {
        string? serializedRequest = JsonSerializer.Serialize(request);

        BonusEngineCallbackAllocateBonusRequest? bonusEngineAllocateBonusRequest =
            JsonSerializer.Deserialize<BonusEngineCallbackAllocateBonusRequest>(serializedRequest);

        await _walletRepository.AddBonus(bonusEngineAllocateBonusRequest);

        return new BonusEngineCallbackAllocateBonusResponse
        {
            Status = 200,
            Message = "ALLOCATE BONUS CALLBACK SUCCESS",
        };
    }

    /// <inheritdoc/>
    public async Task<PlayerInfo?> Login(PlayerLoggedIn playerLoggedInEvent)
    {
        LoginResponse? loginResponse = await _bonusEngineRepository.Login(
            new LoginRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerLoggedInEvent.PlayerId,
                Username = playerLoggedInEvent.UserName,
                RealWalletBalance = playerLoggedInEvent.RealWalletBalance,
                BonusWalletBalance = playerLoggedInEvent.BonusWalletBalance,
                Deposit = playerLoggedInEvent.DepositAmount,
                Currency = playerLoggedInEvent.Currency,
                Sport = "all", // TODO: check with bonus team, (Sent skype msg, waiting for response)
                DeviceType = playerLoggedInEvent.DeviceType.ToBonusEngineContract(),
                PaymentProvider = "all" // TODO: check with bonus team, (Sent skype msg, waiting for response)
            }
        );

        PlayerInfo? playerInfo =
            new()
            {
                PlayerId = loginResponse.Data.UserId,
                Currency = playerLoggedInEvent.Currency,
                Username = playerLoggedInEvent.UserName
            };

        await _cacheRepository.Add(
            loginResponse.Data.UserId.ToString(),
            JsonSerializer.Serialize(playerInfo),
            TimeSpan.FromDays(_redisOptions.Value.JwtTokenExpiresInDays)
        );

        return playerInfo;
    }

    /// <inheritdoc/>
    public async Task<DepositResponse?> FirstDeposit(
        FirstTimeDepositOfPlayer firstTimeDepositOfPlayer
    )
    {
        PlayerInfo? playerInfo = await GetLoginInfo(firstTimeDepositOfPlayer.PlayerId);

        DepositResponse? depositResponse = await _bonusEngineRepository.Deposit(
            new DepositRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                Currency = playerInfo.Currency,
                PaymentProvider = _bonusEngineOptions.Value.PaymentProviderId,
                Deposit = firstTimeDepositOfPlayer.Amount,
                CampaignCode = firstTimeDepositOfPlayer.CampaignCode,
                RealWalletBalance = firstTimeDepositOfPlayer.RealWalletBalance,
                BonusWalletBalance = firstTimeDepositOfPlayer.BonusWalletBalance
            }
        );

        return depositResponse;
    }

    /// <inheritdoc/>
    public async Task<DepositResponse?> SubsequentDeposit(
        SubsequentDepositOfPlayer subsequentDeposit
    )
    {
        PlayerInfo? playerInfo = await GetLoginInfo(subsequentDeposit.PlayerId);

        DepositResponse? depositResponse = await _bonusEngineRepository.Deposit(
            new DepositRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                Currency = playerInfo.Currency,
                PaymentProvider = _bonusEngineOptions.Value.PaymentProviderId,
                Deposit = subsequentDeposit.Amount,
                RealWalletBalance = subsequentDeposit.RealWalletBalance,
                BonusWalletBalance = subsequentDeposit.BonusWalletBalance,
                CampaignCode = subsequentDeposit.CampaignCode
            }
        );

        return depositResponse;
    }

    /// <inheritdoc/>
    public async Task<BetResponse?> CasinoBet(CasinoBet payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        var betResponse = await _bonusEngineRepository.Bet(
            new BetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                ProductType = BonusEngineProductType.Casino,
                BetType = BonusEngineBetType.Normal,
                InternalBetId = payload.InternalId,
                BetId = payload.BetId,
                BonusBetAmount = payload.BonusMoneyAmountWagered,
                RealBetAmount = payload.RealMoneyAmountWagered,
                ProviderId = payload.GameProviderSlug,
                GameId = payload.GameId.ToString(),
                EventId = string.Empty,
                MarketId = string.Empty,
                Odds = string.Empty,
                Ticket = string.Empty,
                LeagueId = string.Empty,
                SportId = string.Empty,
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount,
            }
        );

        return betResponse;
    }

    /// <inheritdoc/>
    public async Task<BetResponse?> CasinoLiveBet(CasinoLiveBet payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        BetResponse? liveBetResponse = await _bonusEngineRepository.Bet(
            new BetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                ProductType = BonusEngineProductType.LiveCasino,
                BetType = BonusEngineBetType.Normal,
                InternalBetId = payload.InternalId,
                BetId = payload.BetId,
                BonusBetAmount = payload.BonusMoneyAmountWagered,
                RealBetAmount = payload.RealMoneyAmountWagered,
                ProviderId = payload.GameProviderSlug,
                GameId = payload.GameId.ToString(),
                EventId = string.Empty,
                MarketId = string.Empty,
                Odds = string.Empty,
                Ticket = string.Empty,
                LeagueId = string.Empty,
                SportId = string.Empty,
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount,
            }
        );

        return liveBetResponse;
    }

    /// <inheritdoc/>
    public async Task<BetResponse?> SportBet(SportBet? payload)
    {
        if (payload == null)
        {
            throw new SecurityException.BadRequestException(ErrorCode.BAD_REQUEST);
        }

        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        BetResponse? sportBetResponse = await _bonusEngineRepository.Bet(
            new BetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                ProductType = BonusEngineProductType.Sport,
                BetType = BonusEngineBetType.Normal,
                InternalBetId = payload.InternalId,
                BetId = payload.BetId,
                BonusBetAmount = payload.BonusMoneyAmount,
                RealBetAmount = payload.RealMoneyAmount,
                ProviderId = payload.SportsbookProviderType,
                GameId = string.Empty,
                EventId = payload.SportsbookProviderEventIds?.FirstOrDefault() ?? "0",
                MarketId = payload.SportsbookProviderMarketIds?.FirstOrDefault() ?? "0",
                Odds = payload.Odds?.ToString() ?? "0",
                Ticket = payload.Ticket,
                LeagueId = payload.SportsbookProviderChampionshipIds?.FirstOrDefault() ?? "0",
                SportId = payload.SportsbookProviderSportsId,
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount,
            }
        );

        return sportBetResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> SportSettle(SportSettle? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 1,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 0,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> SportReSettle(SportReSettle? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 0,
                IsResettle = 1,
                IsUnsettle = 0,
                IsRollback = 0,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> SportRollback(SportRollback? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 0,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 1,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> SportUnSettle(SportUnSettle? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 0,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 1,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> CasinoWin(CasinoWin? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? casinoWinResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 1,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 0,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return casinoWinResponse;
    }

    public async Task<UpdateBetResponse?> CasinoLiveWin(CasinoLiveWin? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? liveCasinoWinResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 1,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 0,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return liveCasinoWinResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> CasinoLiveRollback(CasinoLiveRollback? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 0,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 1,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<UpdateBetResponse?> CasinoRollback(CasinoRollback? payload)
    {
        PlayerInfo? playerInfo = await GetLoginInfo(payload.UserId);

        UpdateBetResponse? engineCallbackBalanceResponse = await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = playerInfo.PlayerId,
                BetId = payload.BetId,
                InternalBetId = payload.InternalId,
                TotalWinAmount = payload.Amount,
                ActualWinAmount = payload.Amount,
                RealWinAmount = payload.RealMoneyAmount,
                BonusWinAmount = payload.BonusMoneyAmount,
                IsWin = 0,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 1,
                ResultTime = payload.Created.ToString(),
                RealWalletBalance = payload.RealBalanceAmount,
                BonusWalletBalance = payload.BonusBalanceAmount
            }
        );

        return engineCallbackBalanceResponse;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<AvailableSportsResponse>> GetSportsbookSports()
    {
        IEnumerable<AvailableSportsResponse>? availableSportsResponses =
            await _sportsbookRepository.RetrieveSports();

        return availableSportsResponses;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<MicroserviceCategoryResponse>> GetSportsbookCategories(
        string sportId,
        string? categoryId
    )
    {
        IEnumerable<MicroserviceCategoryResponse>? categoriesResponses =
            await _sportsbookRepository.RetrieveCategoryDetails(sportId, categoryId);

        return categoriesResponses;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<MicroserviceChampionshipResponse>> GetSportsbookChampionships(
        string sportsId,
        string? categoryId,
        string? championShipId
    )
    {
        IEnumerable<MicroserviceChampionshipResponse>? championshipsResponse =
            await _sportsbookRepository.RetrieveChampionShipDetails(
                sportsId,
                categoryId,
                championShipId
            );

        return championshipsResponse;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<MicroserviceEventsResponse>> GetSportsbookEvents(
        string sportsId,
        string categoryId,
        string championShipId
    )
    {
        IEnumerable<MicroserviceEventsResponse>? eventsResponse =
            await _sportsbookRepository.RetrieveEvents(sportsId, categoryId, championShipId);

        return eventsResponse;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<GameDTO>> GetGames(string? gameProvider)
    {
        IEnumerable<Gamemanagement.Model.Game>? games = await _gamemanagementRepository.GetGames(
            gameProvider
        );

        return games.Select(x => x.ToGameDTO());
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<GameProviderDTO>> GetGameProviders()
    {
        IEnumerable<Gamemanagement.Model.GameProvider>? gamesProviders =
            await _gamemanagementRepository.GetListOfGamesProviders();

        return gamesProviders.Select(x => x.ToGameProviderDTO());
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<JsonElement>> GetEventMarkets(string eventId)
    {
        IEnumerable<JsonElement>? eventsResponse = await _sportsbookRepository.RetrieveEventMarkets(
            eventId
        );

        return eventsResponse;
    }

    /// <inheritdoc/>
    private async Task<PlayerInfo> GetLoginInfo(Guid userId)
    {
        string? cashedBonusEngineCallbackBalanceResponse = await _cacheRepository.Get(
            userId.ToString()
        );

        if (cashedBonusEngineCallbackBalanceResponse is null)
        {
            PlayerInfo? loginResponse =
                await ForceLogin(userId)
                ?? throw new SecurityException.NotFoundException(ErrorCode.ACCESS_DENIED);
            return loginResponse;
        }

        PlayerInfo? playerInfo = JsonSerializer.Deserialize<PlayerInfo>(
            cashedBonusEngineCallbackBalanceResponse
        );

        return playerInfo ?? throw new SecurityException.NotFoundException(ErrorCode.ACCESS_DENIED);
    }

    private async Task<PlayerInfo>? ForceLogin(Guid userId)
    {
        Player.Response.InternalIdentityResponse? userIdentity =
            await _playerRepository.RetrievePlayerIdentity(userId);
        MicroserviceResponse.WalletResponse.WalletMicroserviceLoginInfoResponse? walletInfo =
            await _walletRepository.GetBonusEngineLoginInfo(userId);

        LoginResponse? loginResponse = await _bonusEngineRepository.Login(
            new LoginRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = userIdentity.PlayerId,
                Username = userIdentity.UserName,
                RealWalletBalance = walletInfo.RealWalletBalance,
                BonusWalletBalance = walletInfo.BonusWalletBalance,
                Deposit = walletInfo.DepositAmount,
                Currency = walletInfo.Currency,
                Sport = BonusEngineSportCategory.All,
                DeviceType = BonusEngineDeviceType.Desktop,
                PaymentProvider = BonusEnginePaymentProvider.All
            }
        );

        PlayerInfo? playerInfo =
            new()
            {
                PlayerId = loginResponse.Data.UserId,
                Currency = walletInfo.Currency,
                Username = userIdentity.UserName
            };

        await _cacheRepository.Add(
            loginResponse.Data.UserId.ToString(),
            JsonSerializer.Serialize(playerInfo),
            TimeSpan.FromDays(_redisOptions.Value.JwtTokenExpiresInDays)
        );

        return playerInfo;
    }
}
