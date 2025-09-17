using System.Text.Json.Serialization;

namespace BonusEngineMS.Domain.Shared;

/// <summary>
/// Provides system clock operations and time-related functionality
/// </summary>
/// <param name="UtcNow">Current UTC date and time</param>
/// <param name="Today">Current date without time component</param>
/// <param name="DayOfWeek">Current day of week</param>
public record SystemClock(
    [property: JsonPropertyName("utcNow")] DateTimeOffset UtcNow,
    [property: JsonPropertyName("today")] DateTime Today,
    [property: JsonPropertyName("dayOfWeek")] DayOfWeek DayOfWeek
)
{
    /// <summary>
    /// Default parameterless constructor for deserialization
    /// </summary>
    [JsonConstructor]
    public SystemClock()
        : this(DateTimeOffset.UtcNow, DateTime.Today, DateTime.Today.DayOfWeek) { }

    /// <summary>
    /// Creates a SystemClock instance with the current system time
    /// </summary>
    /// <returns>A new SystemClock with current time values</returns>
    public static SystemClock Now() =>
        new(DateTimeOffset.UtcNow, DateTime.Today, DateTime.Today.DayOfWeek);
}
