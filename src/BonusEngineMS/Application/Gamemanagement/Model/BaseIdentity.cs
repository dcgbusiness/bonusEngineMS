using MassTransit;

namespace BonusEngineMS.Application.Gamemanagement.Model;

public record BaseIdentity
{
    public Guid Value { get; set; }

    public static Guid Create()
    {
        return NewId.NextSequentialGuid();
    }
}
