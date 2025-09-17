using System.Text.Json;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.Event.IntegrationEvent;
using BonusEngineMS.Domain.Shared.Exception;

namespace BonusEngineMS.Application.BonusEngine.Orchestrator;

/// <summary>
/// Orchestrates the processing of bonus engine notifications based on event types.
/// </summary>
public class BonusEngineOrchestrator : IBonusEngineOrchestrator
{
    private readonly IBonusEngineService _bonusEngineService;
    private readonly ILogger<BonusEngineOrchestrator> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="BonusEngineOrchestrator"/> class.
    /// </summary>
    public BonusEngineOrchestrator(
        ILogger<BonusEngineOrchestrator> logger,
        IBonusEngineService bonusEngineService
    )
    {
        _logger = logger;
        _bonusEngineService = bonusEngineService;
    }

    /// <summary>
    /// Processes bonus engine notifications by delegating to appropriate service methods based on event type.
    /// </summary>
    /// <param name="message">The JSON message containing event data.</param>
    /// <param name="type">The type of event to process.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <exception cref="SecurityException.NotFoundException">Thrown when the event type is not supported.</exception>
    public Task OrchestratesBonusEngineNotification(string message, string type)
    {
        _logger.LogInformation("Orchestrates event based on the {message}", message);

        return type switch
        {
            var t when t.Contains(PlayerRegistered.EVENT_NAME) => Task.CompletedTask,
            var t when t.Contains(PlayerLoggedIn.EVENT_NAME)
                => _bonusEngineService.Login(JsonSerializer.Deserialize<PlayerLoggedIn>(message)),
            var t when t.Contains(FirstTimeDepositOfPlayer.EVENT_NAME)
                => _bonusEngineService.FirstDeposit(
                    JsonSerializer.Deserialize<FirstTimeDepositOfPlayer>(message)
                ),
            var t when t.Contains(SubsequentDepositOfPlayer.EVENT_NAME)
                => _bonusEngineService.SubsequentDeposit(
                    JsonSerializer.Deserialize<SubsequentDepositOfPlayer>(message)
                ),
            var t when t.Contains(CasinoBet.EVENT_NAME)
                => _bonusEngineService.CasinoBet(JsonSerializer.Deserialize<CasinoBet>(message)),
            var t when t.Contains(CasinoLiveBet.EVENT_NAME)
                => _bonusEngineService.CasinoLiveBet(
                    JsonSerializer.Deserialize<CasinoLiveBet>(message)
                ),
            var t when t.Contains(SportBet.EVENT_NAME)
                => _bonusEngineService.SportBet(JsonSerializer.Deserialize<SportBet>(message)),
            var t when t.Contains(CasinoWin.EVENT_NAME)
                => _bonusEngineService.CasinoWin(JsonSerializer.Deserialize<CasinoWin>(message)),
            var t when t.Contains(CasinoLiveWin.EVENT_NAME)
                => _bonusEngineService.CasinoLiveWin(
                    JsonSerializer.Deserialize<CasinoLiveWin>(message)
                ),
            var t when t.Contains(CasinoLiveRollback.EVENT_NAME)
                => _bonusEngineService.CasinoLiveRollback(
                    JsonSerializer.Deserialize<CasinoLiveRollback>(message)
                ),
            var t when t.Contains(CasinoRollback.EVENT_NAME)
                => _bonusEngineService.CasinoRollback(
                    JsonSerializer.Deserialize<CasinoRollback>(message)
                ),
            var t when t.Contains(SportSettle.EVENT_NAME)
                => _bonusEngineService.SportSettle(
                    JsonSerializer.Deserialize<SportSettle>(message)
                ),
            var t when t.Contains(SportReSettle.EVENT_NAME)
                => _bonusEngineService.SportReSettle(
                    JsonSerializer.Deserialize<SportReSettle>(message)
                ),
            var t when t.Contains(SportUnSettle.EVENT_NAME)
                => _bonusEngineService.SportUnSettle(
                    JsonSerializer.Deserialize<SportUnSettle>(message)
                ),
            var t when t.Contains(SportRollback.EVENT_NAME)
                => _bonusEngineService.SportRollback(
                    JsonSerializer.Deserialize<SportRollback>(message)
                ),
            _
                => throw new SecurityException.NotFoundException(
                    ErrorCode.UNSUPPORTED_OPERATION_ERROR
                )
        };
    }
}
