using System.Text.Json;
using BonusEngineMS.Application.BonusEngine.CallbackResponse;
using BonusEngineMS.Application.BonusEngine.Model;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Application.Event.IntegrationEvent;
using BonusEngineMS.Application.Gamemanagement.Response;
using BonusEngineMS.Application.Sportsbook.Response;

namespace BonusEngineMS.Application.BonusEngine.Contract;

/// <summary>
/// Service interface for handling bonus engine operations and integrations
/// </summary>
public interface IBonusEngineService
{
    /// <summary>
    /// Handles balance callback requests from external bonus systems
    /// </summary>
    /// <param name="request">The JSON request payload</param>
    /// <param name="signatureHeader">Security signature for request verification</param>
    /// <returns>Balance callback response with current balance information</returns>
    Task<BonusEngineCallbackBalanceResponse> HandleBalanceCallback(
        JsonElement request,
        string signatureHeader
    );

    /// <summary>
    /// Handles bonus update callback requests from external systems
    /// </summary>
    /// <param name="request">The JSON request payload</param>
    /// <param name="signatureHeader">Security signature for request verification</param>
    /// <returns>Update bonus callback response indicating the operation result</returns>
    Task<BonusEngineCallbackUpdateBonusResponse> HandleUpdateBonusCallback(
        JsonElement request,
        string signatureHeader
    );

    /// <summary>
    /// Handles bonus allocation callback requests from external systems
    /// </summary>
    /// <param name="request">The JSON request payload</param>
    /// <param name="signatureHeader">Security signature for request verification</param>
    /// <returns>Allocate bonus callback response indicating the allocation result</returns>
    Task<BonusEngineCallbackAllocateBonusResponse> HandleAllocateBonusCallback(
        JsonElement request,
        string signatureHeader
    );

    /// <summary>
    /// Processes player login events and retrieves player information
    /// </summary>
    /// <param name="playerLoggedIn">Player login event data</param>
    /// <returns>Player information if login is successful, null otherwise</returns>
    Task<PlayerInfo?> Login(PlayerLoggedIn playerLoggedIn);

    /// <summary>
    /// Handles first-time deposit events for players
    /// </summary>
    /// <param name="firstTimeDepositOfPlayer">First deposit event data</param>
    /// <returns>Deposit response containing the operation result</returns>
    Task<DepositResponse?> FirstDeposit(FirstTimeDepositOfPlayer firstTimeDepositOfPlayer);

    /// <summary>
    /// Processes subsequent deposit events for players
    /// </summary>
    /// <param name="subsequentDeposit">Subsequent deposit event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<DepositResponse?> SubsequentDeposit(SubsequentDepositOfPlayer subsequentDeposit);

    /// <summary>
    /// Processes casino bet events
    /// </summary>
    /// <param name="payload">Casino bet event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<BetResponse?> CasinoBet(CasinoBet payload);

    /// <summary>
    /// Processes live casino bet events
    /// </summary>
    /// <param name="payload">Live casino bet event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<BetResponse?> CasinoLiveBet(CasinoLiveBet payload);

    /// <summary>
    /// Processes sport bet events
    /// </summary>
    /// <param name="payload">Sport bet event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<BetResponse?> SportBet(SportBet? payload);

    /// <summary>
    /// Processes sport settle events
    /// </summary>
    /// <param name="payload">Sport settle event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> SportSettle(SportSettle? payload);

    /// <summary>
    /// Processes sport re-settle events
    /// </summary>
    /// <param name="payload">Sport re-settle event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> SportReSettle(SportReSettle? payload);

    /// <summary>
    /// Processes sport rollback events
    /// </summary>
    /// <param name="payload">Sport rollback event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> SportRollback(SportRollback? payload);

    /// <summary>
    /// Processes sport un-settle events
    /// </summary>
    /// <param name="payload">Sport un-settle event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> SportUnSettle(SportUnSettle? payload);

    /// <summary>
    /// Processes casino win events
    /// </summary>
    /// <param name="payload">Casino win event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> CasinoWin(CasinoWin? payload);

    /// <summary>
    /// Processes live casino win events
    /// </summary>
    /// <param name="payload">Live casino win event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> CasinoLiveWin(CasinoLiveWin? payload);

    /// <summary>
    /// Processes live casino rollback events
    /// </summary>
    /// <param name="payload">Live casino rollback event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> CasinoLiveRollback(CasinoLiveRollback? payload);

    /// <summary>
    /// Processes casino rollback events
    /// </summary>
    /// <param name="payload">Casino rollback event data</param>
    /// <returns>Balance callback response with updated balance information</returns>
    Task<UpdateBetResponse?> CasinoRollback(CasinoRollback? payload);

    /// <summary>
    /// Retrieves available sports from the sportsbook
    /// </summary>
    /// <returns>List of available sports</returns>
    Task<IEnumerable<AvailableSportsResponse>> GetSportsbookSports();

    /// <summary>
    /// Retrieves categories for a specific sport from the sportsbook
    /// </summary>
    /// <param name="sportId">The sport ID</param>
    /// <param name="categoryId">The category ID (optional)</param>
    /// <returns>List of categories for the specified sport</returns>
    Task<IEnumerable<MicroserviceCategoryResponse>> GetSportsbookCategories(
        string sportId,
        string? categoryId
    );

    /// <summary>
    /// Retrieves championships for a specific sport and category from the sportsbook
    /// </summary>
    /// <param name="sportsId">The sport ID</param>
    /// <param name="categoryId">The category ID (optional)</param>
    /// <param name="championShipId">The championship ID (optional)</param>
    /// <returns>List of championships for the specified sport and category</returns>
    Task<IEnumerable<MicroserviceChampionshipResponse>> GetSportsbookChampionships(
        string sportsId,
        string? categoryId,
        string? championShipId
    );

    /// <summary>
    /// Retrieves events for a specific sport, category, and championship from the sportsbook
    /// </summary>
    /// <param name="sportsId">The sport ID</param>
    /// <param name="categoryId">The category ID</param>
    /// <param name="championShipId">The championship ID</param>
    /// <returns>List of events for the specified sport, category, and championship</returns>
    Task<IEnumerable<MicroserviceEventsResponse>> GetSportsbookEvents(
        string sportsId,
        string categoryId,
        string championShipId
    );

    /// <summary>
    /// Retrieves games from the game provider
    /// </summary>
    /// <param name="gameProvider">The game provider (optional)</param>
    /// <returns>List of games from the specified game provider</returns>
    Task<IEnumerable<GameDTO>> GetGames(string? gameProvider);

    /// <summary>
    /// Retrieves game providers
    /// </summary>
    /// <returns>List of game providers</returns>
    Task<IEnumerable<GameProviderDTO>> GetGameProviders();

    /// <summary>
    /// Retrieves event markets for a specific event
    /// </summary>
    /// <param name="eventId">The event ID</param>
    /// <returns>List of event markets for the specified event</returns>
    Task<IEnumerable<JsonElement>> GetEventMarkets(string eventId);
}
