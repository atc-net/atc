namespace Atc.Helpers;

/// <summary>
/// Shared calendar arithmetic for the date and time extensions.
/// </summary>
internal static class CalendarMath
{
    /// <summary>
    /// Returns how many days a day of the week lies after the start of its week.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week of a date.</param>
    /// <param name="firstDayOfWeek">The day a week starts on.</param>
    /// <returns>A number from 0 (the date is the first day of its week) to 6.</returns>
    internal static int DaysSinceStartOfWeek(
        DayOfWeek dayOfWeek,
        DayOfWeek firstDayOfWeek)
        => ((int)dayOfWeek - (int)firstDayOfWeek + 7) % 7;

    /// <summary>
    /// Returns the length of an interval in ticks, after checking that it is positive.
    /// </summary>
    /// <param name="interval">The interval to check.</param>
    /// <param name="paramName">The name of the caller's parameter, for the exception.</param>
    /// <returns>The number of ticks in <paramref name="interval"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
    internal static long GetPositiveTicks(
        TimeSpan interval,
        string paramName)
    {
        if (interval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(paramName, interval, "The interval must be greater than zero.");
        }

        return interval.Ticks;
    }
}