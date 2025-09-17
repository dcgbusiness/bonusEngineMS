namespace BonusEngineMS.Application.Gamemanagement.Model;

public enum GameProviderStatus
{
    //Game Provider which is still available by the aggregator
    PUBLISHED,

    //If the Game Provider is not found on the game aggregator side, but was present at some point in time.
    ARCHIVED
}
