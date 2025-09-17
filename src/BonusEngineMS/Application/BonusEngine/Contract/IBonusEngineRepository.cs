using BonusEngineMS.Application.BonusEngine.Request;
using BonusEngineMS.Application.BonusEngine.Response;
using DepositRequest = BonusEngineMS.Application.BonusEngine.Request.DepositRequest;

namespace BonusEngineMS.Application.BonusEngine.Contract;

/// <summary>
/// Interface for the Bonus Engine repository.
/// </summary>
public interface IBonusEngineRepository
{
    /// <summary>
    /// Login event for a player.
    /// This event is triggered when a player logs in to the bonus engine system.
    /// </summary>
    Task<LoginResponse?> Login(LoginRequest request);

    /// <summary>
    /// Deposit event for a player.
    /// This event is triggered when a player deposits money into their account.
    /// </summary>
    Task<DepositResponse?> Deposit(DepositRequest request);

    /// <summary>
    ///  Withdraw event for a player.
    /// </summary>
    Task<WithdrawResponse?> Withdraw(WithdrawRequest request);

    /// <summary>
    /// Withdraw request event for a player.
    /// This event is triggered when a player requests a withdrawal.
    /// </summary>
    Task<WithdrawRequestResponse?> WithdrawRequest(WithdrawRequestRequest request);

    /// <summary>
    /// Activate a bonus for a player.
    /// This event is triggered when a player activates a bonus.
    /// </summary>
    Task<BonusEngineActivateBonusResponse?> ActivateBonus(ActivateBonusRequest request);

    /// <summary>
    /// Get the list of available bonuses for a player.
    /// This event is triggered when a player requests the list of bonuses.
    /// </summary>
    Task<GetActiveListCampaignsResponse?> GetAvailableCampaigns(
        BonusEngineGetListOfCampaignsRequest request
    );

    /// <summary>
    /// Get the list of available bonuses for a player.
    /// </summary>
    Task<GetAvailableBonusesForPlayerResponse?> GetAvailableBonusesForPlayer(
        GetAvailableBonusesForPlayerRequest request
    );

    /// <summary>
    /// Cancel a bonus for a player.
    /// This event is triggered when a player cancels a bonus.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    Task<BonusEngineCancelBonusResponse?> CancelBonus(CancelBonusRequest request);

    /// <summary>
    /// Get the list of available bonuses for a player.
    /// This event is triggered when a player requests the list of bonuses.
    /// </summary>
    Task<BetResponse?> Bet(BetRequest request);

    /// <summary>
    /// Update a bet for a player.
    /// This event is triggered when a player updates a bet status (as win or rollback).
    /// </summary>
    Task<UpdateBetResponse?> UpdateBet(UpdateBetRequest request);

    /// <summary>
    /// Apply a bonus code for a player.
    /// This event is triggered when a player submits a bonus code.
    /// </summary>
    /// <param name="request">The request containing the bonus code and player details</param>
    /// <returns>Response with the result of the bonus code application</returns>
    Task<ApplyBonusCodeResponse?> ApplyBonusCode(ApplyBonusCodeRequest request);

    /// <summary>
    /// Directly allocate a bonus for a player.
    /// This event is triggered when a bonus is allocated directly to a player.
    /// </summary>
    /// <param name="request">The request containing the bonus code and player details</param>
    /// <returns>Response with the result of the bonus allocation</returns>
    Task<BonusEngineDirectBonusAllocationResponse?> DirectBonusAllocation(
        BonusEngineDirectBonusAllocationRequest request
    );
}
