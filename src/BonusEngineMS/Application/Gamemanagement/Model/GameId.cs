namespace BonusEngineMS.Application.Gamemanagement.Model;

public record GameId : BaseIdentity
{
    public GameId(string value)
    {
        Value = new Guid(value);
    }

    public static new GameId Create()
    {
        return new GameId(BaseIdentity.Create().ToString());
    }

    public static explicit operator Guid(GameId gameId) => gameId.Value;
}
