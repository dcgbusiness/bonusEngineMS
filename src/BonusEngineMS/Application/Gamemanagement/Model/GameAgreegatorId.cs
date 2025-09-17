namespace BonusEngineMS.Application.Gamemanagement.Model;

public record GameAgreegatorId : BaseIdentity
{
    public GameAgreegatorId(string value)
    {
        Value = new Guid(value);
    }

    public static new GameAgreegatorId Create()
    {
        return new GameAgreegatorId(BaseIdentity.Create().ToString());
    }

    public static explicit operator Guid(GameAgreegatorId gameAgreegatorId) =>
        gameAgreegatorId.Value;
}
