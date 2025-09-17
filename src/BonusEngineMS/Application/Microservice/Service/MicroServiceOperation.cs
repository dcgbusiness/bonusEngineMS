using System;
using BonusEngineMS.Application.BonusEngine.BonusEngineEnum;
using BonusEngineMS.Application.BonusEngine.Contract;
using BonusEngineMS.Application.BonusEngine.MicroserviceRequest;
using BonusEngineMS.Application.BonusEngine.MicroserviceResponse;
using BonusEngineMS.Application.BonusEngine.Request;
using BonusEngineMS.Application.BonusEngine.Response;
using BonusEngineMS.Application.BonusEngine.SharedContract;
using BonusEngineMS.Application.Microservice.Contract;
using BonusEngineMS.Configuration;
using BonusEngineMS.Domain.Shared.Exception;
using Microsoft.Extensions.Options;

namespace BonusEngineMS.Application.Microservice.Service;

/// <summary>
/// This class implements the IMicroServiceOperation interface and provides methods to interact with the Bonus Engine microservice.
/// </summary>
public class MicroServiceOperation(
    IBonusEngineRepository bonusEngineRepository,
    IOptions<BonusEngineOptions> bonusEngineOptions
) : IMicroServiceOperation
{
    private readonly IBonusEngineRepository _bonusEngineRepository = bonusEngineRepository;
    private readonly IOptions<BonusEngineOptions> _bonusEngineOptions = bonusEngineOptions;

    /// <inheritdoc />
    public async Task<List<Campaign?>?> GetBonuses(Guid playerId)
    {
        GetAvailableBonusesForPlayerResponse? availableBonuses =
            await _bonusEngineRepository.GetAvailableBonusesForPlayer(
                new GetAvailableBonusesForPlayerRequest
                {
                    ClientId = _bonusEngineOptions.Value.ClientId,
                    ProjectId = _bonusEngineOptions.Value.ProjectId,
                    BonusType = BonusEngineType.Deposit,
                    UserId = playerId,
                }
            );

        return availableBonuses?.Data;
    }

    /// <inheritdoc />
    public async Task<BonusEngineActivateBonusData?> ActivateBonus(
        MicroserviceActivateBonusRequest request
    )
    {
        BonusEngineActivateBonusResponse? bonusEngineActivateBonusResponse =
            await _bonusEngineRepository.ActivateBonus(
                new ActivateBonusRequest
                {
                    ClientId = _bonusEngineOptions.Value.ClientId,
                    ProjectId = _bonusEngineOptions.Value.ProjectId,
                    UserId = request.UserId,
                    UserBonusId = request.BonusId
                }
            );

        return bonusEngineActivateBonusResponse?.Data;
    }

    /// <inheritdoc />
    public async Task<BonusEngineCancelBonusData?> CancelBonus(
        MicroserviceCancelBonusRequest request
    )
    {
        BonusEngineCancelBonusResponse? bonusEngineCancelBonusResponse =
            await _bonusEngineRepository.CancelBonus(
                new CancelBonusRequest
                {
                    ClientId = _bonusEngineOptions.Value.ClientId,
                    ProjectId = _bonusEngineOptions.Value.ProjectId,
                    UserId = request.UserId,
                    UserBonusId = request.BonusId
                }
            );

        return bonusEngineCancelBonusResponse?.Data;
    }

    /// <inheritdoc />
    public async Task<MicroserviceWithdrawRiskAssessmentResponse?> WithdrawRiskAssessment(
        MicroserviceWithdrawRiskAssessmentRequest request
    )
    {
        WithdrawRequestResponse? bonusEngineResponse = await _bonusEngineRepository.WithdrawRequest(
            new WithdrawRequestRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = request.PlayerId,
                RequestedAmount = request.RequestedAmount,
                RealWalletBalance = request.RealWalletBalance,
                BonusWalletBalance = request.BonusWalletBalance
            }
        );

        if (bonusEngineResponse == null)
            return null;

        return new MicroserviceWithdrawRiskAssessmentResponse
        {
            RequestedAmount = bonusEngineResponse.Data.RequestedAmount,
            MaxWithdrawWithoutCancelBonus =
                bonusEngineResponse?.Data?.MaxWithdrawWithoutCancelBonus ?? 0,
            RequireBonusCancel = bonusEngineResponse?.Data?.RequireBonusCancel is 1,
            RealLostAmount = bonusEngineResponse?.Data?.RealLostAmount ?? 0,
            BonusLostAmount = bonusEngineResponse?.Data?.BonusLostAmount ?? 0
        };
    }

    /// <inheritdoc />
    public async Task<MicroserviceWithdrawResponse?> Withdraw(MicroserviceWithdrawRequest request)
    {
        WithdrawResponse? bonusEngineResponse = await _bonusEngineRepository.Withdraw(
            new WithdrawRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = request.PlayerId,
                WithdrawAmount = request.WithdrawAmount,
                RealWalletBalance = request.RealWalletBalance,
                BonusWalletBalance = request.BonusWalletBalance,
                CancelBonus = request.CancelBonus ? 1 : 0,
                CancelWithdraw = 0
            }
        );

        if (bonusEngineResponse == null)
            return null;

        return new MicroserviceWithdrawResponse
        {
            WithdrawAmount = request.WithdrawAmount,
            RealWalletBalance = bonusEngineResponse.Data.RealWalletBalance,
            BonusWalletBalance = bonusEngineResponse.Data.BonusWalletBalance,
            RealAmountChange = bonusEngineResponse.Data.RealAmountChange,
            BonusAmountChange = bonusEngineResponse.Data.BonusAmountChange
        };
    }

    /// <inheritdoc />
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    public async Task Bet(MicroserviceBetRequest request)
    {
        await _bonusEngineRepository.Bet(
            new BetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = request.UserId,
                InternalBetId = request.InternalId,
                BetId = request.BetId,
                ProductType = BonusEngineProductType.Casino, // Default value assuming casino product
                BetType = BonusEngineBetType.Normal, // Default bet type
                RealBetAmount = request.RealMoneyAmountWagered,
                BonusBetAmount = request.BonusMoneyAmountWagered,
                ProviderId = request.GameProviderSlug,
                GameId = request.GameId.ToString(),
                SportId = "", // Optional field
                EventId = "", // Optional field
                LeagueId = "", // Optional field
                MarketId = "", // Optional field
                Odds = "", // Optional field
                Ticket = "", // Optional field
                RealWalletBalance = request.RealBalanceAmount,
                BonusWalletBalance = request.BonusBalanceAmount
            }
        );
    }

    /// <inheritdoc />
    [Obsolete("This method is intended for debugging purposes only. Do not use in production")]
    public async Task BetResult(MicroserviceBetResultRequest request)
    {
        await _bonusEngineRepository.UpdateBet(
            new UpdateBetRequest
            {
                ClientId = _bonusEngineOptions.Value.ClientId,
                ProjectId = _bonusEngineOptions.Value.ProjectId,
                UserId = request.UserId,
                BetId = request.BetId,
                InternalBetId = request.InternalId,
                TotalWinAmount = request.Amount,
                ActualWinAmount = request.Amount,
                RealWinAmount = request.RealMoneyAmount,
                BonusWinAmount = request.BonusMoneyAmount,
                IsWin = 1,
                IsResettle = 0,
                IsUnsettle = 0,
                IsRollback = 0,
                ResultTime = request.Created.ToString(),
                RealWalletBalance = request.RealBalanceAmount,
                BonusWalletBalance = request.BonusBalanceAmount
            }
        );
    }

    /// <inheritdoc />
    public async Task<ApplyCodeResponse> ApplyBonusCode(
        BonusEngine.MicroserviceRequest.ApplyCodeRequest request
    )
    {
        try
        {
            // Validate request
            if (string.IsNullOrWhiteSpace(request.Code))
            {
                throw new SecurityException.BadRequestException(ErrorCode.APPLY_BONUS_CODE_INVALID);
            }

            ApplyBonusCodeResponse? bonusCodeResponse = await _bonusEngineRepository.ApplyBonusCode(
                new ApplyBonusCodeRequest
                {
                    ClientId = _bonusEngineOptions.Value.ClientId,
                    ProjectId = _bonusEngineOptions.Value.ProjectId,
                    UserId = request.UserId,
                    Code = request.Code
                }
            );

            if (bonusCodeResponse?.Data == null)
            {
                throw new SecurityException.BadRequestException(ErrorCode.INTERNAL_ERROR);
            }

            return new ApplyCodeResponse
            {
                Success = bonusCodeResponse.Data.Success,
                BonusId = bonusCodeResponse.Data.BonusId,
                ErrorMessage = bonusCodeResponse.Data.ErrorMessage,
                ErrorCode = bonusCodeResponse.Data.ErrorCode
            };
        }
        catch (BaseException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new SecurityException.BadRequestException(ErrorCode.BAD_REQUEST);
        }
    }

    /// <inheritdoc />
    public async Task<DirectBonusAllocationResponse> DirectBonusAllocation(
        DirectBonusAllocationRequest request
    )
    {
        try
        {
            if (
                string.IsNullOrWhiteSpace(request.Code)
                || request.UserId == Guid.Empty
                || request.Amount <= 0
            )
                throw new SecurityException.BadRequestException(ErrorCode.APPLY_BONUS_CODE_INVALID);

            BonusEngineDirectBonusAllocationResponse? bonusCodeResponse =
                await _bonusEngineRepository.DirectBonusAllocation(
                    new BonusEngineDirectBonusAllocationRequest
                    {
                        ClientId = _bonusEngineOptions.Value.ClientId,
                        ProjectId = _bonusEngineOptions.Value.ProjectId,
                        UserId = request.UserId,
                        Code = request.Code,
                        Amount = request.Amount
                    }
                );

            if (bonusCodeResponse?.Data == null)
            {
                throw new SecurityException.BadRequestException(ErrorCode.INTERNAL_ERROR);
            }

            return new DirectBonusAllocationResponse
            {
                Success = bonusCodeResponse.Status == StatusCodes.Status200OK,
                ErrorMessage = bonusCodeResponse.Message,
                ErrorCode = bonusCodeResponse.Status,
            };
        }
        catch (BaseException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new SecurityException.BadRequestException(ErrorCode.BAD_REQUEST);
        }
    }
}
