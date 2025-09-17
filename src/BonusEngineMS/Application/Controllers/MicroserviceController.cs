using System;
using BonusEngineMS.Application.BonusEngine.MicroserviceRequest;
using BonusEngineMS.Application.BonusEngine.MicroserviceResponse;
using BonusEngineMS.Application.BonusEngine.Request;
using BonusEngineMS.Application.Controllers.Shared;
using BonusEngineMS.Application.Microservice.Contract;
using Microsoft.AspNetCore.Mvc;
using ApplyCodeRequest = BonusEngineMS.Application.BonusEngine.MicroserviceRequest.ApplyCodeRequest;

namespace BonusEngineMS.Application.Controllers;

/// <summary>
/// Controller for managing bonus-related operations through microservice interactions
/// </summary>
public class MicroserviceController(IMicroServiceOperation microServiceOperation) : BaseController
{
    private readonly IMicroServiceOperation _microServiceOperation = microServiceOperation;

    /// <summary>
    /// Retrieves available bonuses for a player
    /// </summary>
    /// <param name="request">Request containing the player ID</param>
    /// <returns>List of available bonuses for the player</returns>
    /// <response code="200">Returns the list of bonuses</response>
    /// <response code="400">If the request is invalid</response>
    [HttpPost("Bonuses")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Bonuses([FromBody] GetBonusesRequest request)
    {
        return Ok(await _microServiceOperation.GetBonuses(request.PlayerId));
    }

    /// <summary>
    /// Activates a specific bonus for a player
    /// </summary>
    /// <param name="request">Request containing bonus activation details</param>
    /// <returns>Result of the bonus activation operation</returns>
    /// <response code="200">Bonus successfully activated</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the bonus is not found</response>
    [HttpPost("Bonuses/Activate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BonusesActivate(
        [FromBody] MicroserviceActivateBonusRequest request
    )
    {
        return Ok(await _microServiceOperation.ActivateBonus(request));
    }

    /// <summary>
    /// Cancels an active bonus for a player
    /// </summary>
    /// <param name="request">Request containing bonus cancellation details</param>
    /// <returns>Result of the bonus cancellation operation</returns>
    /// <response code="200">Bonus successfully cancelled</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the bonus is not found</response>
    [HttpPost("Bonuses/Cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BonusesCancel(
        [FromBody] MicroserviceCancelBonusRequest request
    )
    {
        return Ok(await _microServiceOperation.CancelBonus(request));
    }

    /// <summary>
    /// Performs risk assessment for a withdrawal request
    /// </summary>
    /// <param name="request">Request containing withdrawal risk assessment details</param>
    /// <returns>Result of the withdrawal risk assessment</returns>
    /// <response code="200">Risk assessment completed successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the player or related data is not found</response>
    [HttpPost("Withdraws/RiskAssessment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<MicroserviceWithdrawRiskAssessmentResponse?> WithdrawRiskAssessment(
        [FromBody] MicroserviceWithdrawRiskAssessmentRequest request
    )
    {
        return await _microServiceOperation.WithdrawRiskAssessment(request);
    }

    /// <summary>
    /// Processes a withdrawal after risk assessment
    /// </summary>
    /// <param name="request">Request containing withdrawal processing details</param>
    /// <returns>Result of the withdrawal operation with updated balances</returns>
    /// <response code="200">Withdrawal processed successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the player or related data is not found</response>
    [HttpPost("Withdraws/Approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<MicroserviceWithdrawResponse?> Withdraw(
        [FromBody] MicroserviceWithdrawRequest request
    )
    {
        return await _microServiceOperation.Withdraw(request);
    }

    /// <summary>
    /// Processes a bet transaction for a player
    /// </summary>
    /// <param name="request">Request containing bet transaction details</param>
    /// <returns>Result of the bet processing operation</returns>
    /// <response code="200">Bet processed successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the player or related data is not found</response>
    [HttpPost("Bet")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    public async Task Bet([FromBody] MicroserviceBetRequest request)
    {
        await _microServiceOperation.Bet(request);
    }

    /// <summary>
    /// Processes the result of a previously placed bet
    /// </summary>
    /// <param name="request">Request containing bet result details</param>
    /// <returns>Result of the bet result processing operation</returns>
    /// <response code="200">Bet result processed successfully</response>
    /// <response code="400">If the request is invalid</response>
    /// <response code="404">If the bet or related data is not found</response>
    [HttpPost("Bet/Result")]
    [ProducesResponseType(statusCode: StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    public async Task Bet([FromBody] MicroserviceBetResultRequest request)
    {
        await _microServiceOperation.BetResult(request);
    }

    /// <summary>
    /// Applies a bonus code for a player
    /// </summary>
    /// <param name="request">Request containing the bonus code and player ID</param>
    /// <returns>Result of the bonus code application</returns>
    /// <response code="200">Bonus code processed successfully</response>
    /// <response code="400">If the request is invalid or bonus code is invalid</response>
    /// <response code="404">If the player or bonus code is not found</response>
    [HttpPost("Bonuses/ApplyCode")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApplyCodeResponse>> ApplyCode(
        [FromBody] ApplyCodeRequest request
    )
    {
        var result = await _microServiceOperation.ApplyBonusCode(request);
        return Ok(result);
    }

    /// <summary>
    /// Applies a bonus code for a player
    /// </summary>
    /// <param name="request">Request containing the bonus code and player ID</param>
    /// <returns>Result of the bonus code application</returns>
    /// <response code="200">Bonus code processed successfully</response>
    /// <response code="400">If the request is invalid or bonus code is invalid</response>
    /// <response code="404">If the player or bonus code is not found</response>
    [HttpPost("Bonuses/DirectAllocation")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DirectBonusAllocationResponse>> DirectBonusAllocation(
        [FromBody] DirectBonusAllocationRequest request
    )
    {
        DirectBonusAllocationResponse? result = await _microServiceOperation.DirectBonusAllocation(
            request
        );

        return Ok(result);
    }
}
