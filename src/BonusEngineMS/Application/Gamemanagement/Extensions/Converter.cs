using BonusEngineMS.Application.Gamemanagement.Model;
using BonusEngineMS.Application.Gamemanagement.Response;

namespace BonusEngineMS.Application.Gamemanagement.Extensions;

public static class Converter
{
    public static GameDTO ToGameDTO(this Game game)
    {
        return new GameDTO
        {
            ProviderUniqueId = game.GameProviderId.Value.ToString(),
            Name = game.Name,
            UniqueId = game.Id.Value.ToString(),
            FreeSpin = game.FreebetSupport ? 1 : 0
        };
    }

    public static GameProviderDTO ToGameProviderDTO(this GameProvider gameProvider)
    {
        return new GameProviderDTO
        {
            Name = gameProvider.Name,
            UniqueId = gameProvider.Id.Value.ToString(),
            IsLiveGame = 0
        };
    }
}
