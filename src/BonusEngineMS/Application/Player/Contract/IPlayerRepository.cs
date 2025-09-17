using BonusEngineMS.Application.Player.Response;

namespace BonusEngineMS.Application.Player.Contract;

public interface IPlayerRepository
{
    public Task<InternalIdentityResponse> RetrievePlayerIdentity(Guid playerId);
}
