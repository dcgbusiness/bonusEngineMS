using System.Text.Json;
using System.Text.Json.Serialization;
using BonusEngineMS.Domain.Shared;
using MassTransit;

namespace BonusEngineMS.Application.Event.IntegrationEvent;

/// <summary>
/// Class representing an integration event which happened at application level.
/// </summary>
/// <remarks>
/// Such event happens only after we commit our change in database.
/// </remarks>
public abstract record IntegrationEvent
{
    private readonly SystemClock _systemClock;

    protected IntegrationEvent(string eventName, SystemClock systemClock)
    {
        _systemClock = systemClock;
        EventName = eventName;
        Created = _systemClock.UtcNow.DateTime;
    }

    /// <summary>
    /// Identifier of the integration event.
    /// </summary>
    public Guid Id { get; init; } = NewId.NextSequentialGuid();

    /// <summary>
    /// Creation date.
    /// </summary>
    public DateTime Created { get; init; }

    /// <summary>
    /// Event name of what happened.
    /// </summary>
    public string EventName { get; private set; } = string.Empty;

    /// <summary>
    /// Constructor for the integration event creation.
    /// </summary>
    /// <param name="eventName">Name of the event.</param>
    protected IntegrationEvent(string eventName)
    {
        EventName = eventName;
    }

    /// <summary>
    /// Overload
    /// </summary>
    /// <param name="integrationEvent"></param>
    /// <returns></returns>
    public virtual string RetrieveEventBody(IntegrationEvent integrationEvent)
    {
        return JsonSerializer.Serialize(integrationEvent);
    }
}
