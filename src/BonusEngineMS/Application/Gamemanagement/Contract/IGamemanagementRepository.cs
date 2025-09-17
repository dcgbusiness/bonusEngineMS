using BonusEngineMS.Application.Gamemanagement.Model;

namespace BonusEngineMS.Application.Gamemanagement.Contract;

public interface IGamemanagementRepository
{
    Task<IEnumerable<Game>> GetGames(string? gameProvider);

    Task<IEnumerable<GameProvider>> GetListOfGamesProviders();
}
