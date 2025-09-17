using BonusEngineMS.Application.BonusEngine.CallbackRequest;
using BonusEngineMS.Application.BonusEngine.MicroserviceResponse.WalletResponse;
using BonusEngineMS.Application.Wallet.WalletMicroserviceRequest;

namespace BonusEngineMS.Application.Wallet.Contract;

/// <summary>
/// Interface for the Wallet repository.
/// This interface defines methods for interacting with the wallet system.
/// </summary>
public interface IWalletRepository
{
    /// <summary>
    /// Retrieves the balance for a specific user.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result contains the wallet balance response.</returns>
    Task<WalletMicroserviceBalanceResponse> GetBalance(Guid userId);

    /// <summary>
    /// Adds a bonus to the user's wallet.
    /// </summary>
    /// <param name="request">The bonus allocation request containing bonus details.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result indicates whether the bonus was successfully added.</returns>
    Task<bool> AddBonus(BonusEngineCallbackAllocateBonusRequest request);

    /// <summary>
    /// Updates an existing bonus in the user's wallet.
    /// </summary>
    /// <param name="request">The bonus update request containing the updated bonus details.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result contains the wallet update response.</returns>
    Task<WalletMicroserviceUpdateBonusResponse> BonusUpdated(
        WalletMicroserviceUpdateBonusCallbackRequest request
    );

    /// <summary>
    /// Retrieves the bonus engine login information for a specific player.
    /// </summary>
    /// <param name="playerId">The unique identifier of the player.</param>
    /// <returns>A task that represents the asynchronous operation.
    /// The task result contains the login information response.</returns>
    Task<WalletMicroserviceLoginInfoResponse> GetBonusEngineLoginInfo(Guid playerId);
}
