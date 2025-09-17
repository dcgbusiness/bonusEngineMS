using BonusEngineMS.Domain.Shared;

namespace BonusEngineMS.Infrastructure.Shared;

/// <summary>
/// Provides current system clock instances
/// </summary>
public class SystemClockProvider
{
    /// <summary>
    /// Gets a SystemClock instance with the current time
    /// </summary>
    /// <returns>A new SystemClock with current time values</returns>
    public SystemClock GetClock() =>
        new(DateTimeOffset.UtcNow, DateTime.Today, DateTimeOffset.UtcNow.DayOfWeek);

    /// <summary>
    /// Gets the current UTC time
    /// </summary>
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets today's date
    /// </summary>
    public DateTime Today => DateTime.Today;

    /// <summary>
    /// Gets the current day of week
    /// </summary>
    public DayOfWeek DayOfWeek => DateTimeOffset.UtcNow.DayOfWeek;
}
