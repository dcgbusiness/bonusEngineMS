using BonusEngineMS.Application.BonusEngine.MicroserviceRequest;
using BonusEngineMS.Application.BonusEngine.MicroserviceResponse;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Application.BonusEngine.SharedContract;

namespace BonusEngineMS.Application.Microservice.Contract;

/// <summary>
/// Defines operations for interacting with the microservice.
/// </summary>
public interface IMicroServiceOperation
{
    /// <summary>
    /// Retrieves the available bonuses for a specific player.
    /// </summary>
    /// <param name="playerId">The unique identifier of the player.</param>
    /// <returns>A response containing the available bonuses for the player.</returns>
    Task<List<Campaign?>?> GetBonuses(Guid playerId);

    /// <summary>
    /// Activates a bonus for a player.
    /// </summary>
    /// <param name="request">The request containing details for activating the bonus.</param>
    /// <returns>The request object after processing.</returns>
    Task<BonusEngineActivateBonusData?> ActivateBonus(MicroserviceActivateBonusRequest request);

    /// <summary>
    /// Cancels a bonus for a player.
    /// </summary>
    /// <param name="request">The request containing details for canceling the bonus.</param>
    /// <returns>Data related to the canceled bonus.</returns>
    Task<BonusEngineCancelBonusData?> CancelBonus(MicroserviceCancelBonusRequest request);

    /// <summary>
    /// Performs risk assessment for a withdrawal request.
    /// </summary>
    /// <param name="request">The request containing withdrawal details for risk assessment.</param>
    /// <returns>A response containing the risk assessment results.</returns>
    Task<MicroserviceWithdrawRiskAssessmentResponse?> WithdrawRiskAssessment(
        MicroserviceWithdrawRiskAssessmentRequest request
    );

    /// <summary>
    /// Processes a withdrawal operation after risk assessment.
    /// </summary>
    /// <param name="request">The request containing withdrawal details for processing.</param>
    /// <returns>A response containing the withdrawal results and updated balances.</returns>
    Task<MicroserviceWithdrawResponse?> Withdraw(MicroserviceWithdrawRequest request);

    /// <summary>
    /// Processes a bet operation.
    /// </summary>
    /// <param name="request">The request containing bet details for processing.</param>
    /// <returns>A response containing the bet results and updated balances.</returns>
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    Task Bet(MicroserviceBetRequest request);

    /// <summary>
    /// Processes a bet operation.
    /// </summary>
    /// <param name="request">The request containing bet details for processing.</param>
    /// <returns>A response containing the bet results and updated balances.</returns>
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    Task BetResult(MicroserviceBetResultRequest request);

    /// <summary>
    /// Apply a bonus code for a player.
    /// </summary>
    /// <param name="request">The request containing the bonus code and player details.</param>
    /// <returns>A response containing the result of the bonus code application.</returns>
    Task<ApplyCodeResponse> ApplyBonusCode(ApplyCodeRequest request);

    /// <summary>
    /// Directly allocates a bonus to a user based on the provided request.
    /// </summary>
    /// <param name="request">The request containing the bonus code and player details.</param>
    /// <returns>A response containing the result of the bonus code application.</returns>
    Task<DirectBonusAllocationResponse> DirectBonusAllocation(DirectBonusAllocationRequest request);
}
