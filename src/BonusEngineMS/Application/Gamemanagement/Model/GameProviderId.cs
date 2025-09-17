namespace BonusEngineMS.Application.Gamemanagement.Model;

public record GameProviderId : BaseIdentity
{
    public GameProviderId(string value)
    {
        Value = new Guid(value);
    }

    public static new GameProviderId Create()
    {
        return new GameProviderId(BaseIdentity.Create().ToString());
    }

    public static explicit operator Guid(GameProviderId gameProviderId) => gameProviderId.Value;
};
