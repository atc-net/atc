namespace Atc.Helpers;

/// <summary>
/// Shared calendar arithmetic for the date and time extensions.
/// </summary>
internal static class CalendarMath
{
    private const int DaysPerWeek = 7;

    /// <summary>
    /// Returns how many days a day of the week lies after the start of its week.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week of a date.</param>
    /// <param name="firstDayOfWeek">The day a week starts on.</param>
    /// <returns>A number from 0 (the date is the first day of its week) to 6.</returns>
    internal static int DaysSinceStartOfWeek(
        DayOfWeek dayOfWeek,
        DayOfWeek firstDayOfWeek)
    {
        // Sunday is 0 in DayOfWeek, so the difference is negative when the day has a lower number than the first day of the week.
        // Example: Sunday (0) - Monday (1) = -1. Adding 7 and taking the remainder gives 6, the last day of the week.
        var difference = (int)dayOfWeek - (int)firstDayOfWeek;

        return (difference + DaysPerWeek) % DaysPerWeek;
    }

    /// <summary>
    /// Returns the Thursday of the ISO 8601 week a date is in. Its year is the year the week belongs to.
    /// </summary>
    /// <param name="date">A date in the week.</param>
    /// <returns>The Thursday, with the time of day of <paramref name="date"/>.</returns>
    internal static DateTime GetThursdayOfIsoWeek(DateTime date)
    {
        const int daysFromMondayToThursday = 3;

        // Example: Tuesday 30 December 2025 is 1 day after Monday, so its Thursday is 3 - 1 = 2 days later: 1 January 2026.
        var daysSinceMonday = DaysSinceStartOfWeek(date.DayOfWeek, DayOfWeek.Monday);

        return date.AddDays(daysFromMondayToThursday - daysSinceMonday);
    }

    /// <summary>
    /// Returns the ISO 8601 week number of a date: weeks start on Monday, and a week belongs to the
    /// Gregorian year that contains its Thursday.
    /// </summary>
    /// <param name="date">The date to get the week number of.</param>
    /// <returns>A number from 1 to 53.</returns>
    /// <remarks>
    /// This gives the same result as ISOWeek.GetWeekOfYear, which netstandard2.0 does not have.
    /// <see cref="Calendar.GetWeekOfYear"/> does not count the last days of December to week 1 of the next year.
    /// </remarks>
    internal static int GetIsoWeekNumber(DateTime date)
    {
        var thursday = GetThursdayOfIsoWeek(date);

        // DayOfYear starts at 1 (1 January), so subtract 1 to get the number of days before the Thursday.
        var daysBeforeThursday = thursday.DayOfYear - 1;

        // Every 7 days before it hold one earlier Thursday, and so one earlier week of the year.
        var weeksBefore = daysBeforeThursday / DaysPerWeek;

        // Week numbers start at 1: with no earlier weeks, this is week 1.
        return weeksBefore + 1;
    }

    /// <summary>
    /// Returns the Monday that starts an ISO 8601 week.
    /// </summary>
    /// <param name="year">The ISO week-numbering year, counted as in the Gregorian calendar.</param>
    /// <param name="weekNumber">The ISO week number.</param>
    /// <returns>The Monday of the week.</returns>
    internal static DateTime GetFirstDayOfIsoWeek(
        int year,
        int weekNumber)
    {
        // 4 January is always in week 1, because the first Thursday of a year is on 1 to 7 January
        // and the week of that Thursday always includes 4 January.
        var fourthOfJanuary = new DateTime(year, 1, 4);

        // Go back to the Monday that starts week 1. It can be in December of the year before.
        var daysSinceMonday = DaysSinceStartOfWeek(fourthOfJanuary.DayOfWeek, DayOfWeek.Monday);
        var mondayOfWeek1 = fourthOfJanuary.AddDays(-daysSinceMonday);

        // Week numbers start at 1, so week 1 is 0 weeks after week 1, week 2 is 1 week after it, and so on.
        var weeksAfterWeek1 = weekNumber - 1;

        return mondayOfWeek1.AddDays(weeksAfterWeek1 * DaysPerWeek);
    }

    /// <summary>
    /// Returns the number of ISO 8601 weeks in a year.
    /// </summary>
    /// <param name="year">The ISO week-numbering year, counted as in the Gregorian calendar.</param>
    /// <returns>52 or 53.</returns>
    internal static int GetNumberOfIsoWeeks(int year)
    {
        // 28 December is always in the last week of its year, because 4 January, which is always
        // in week 1 of the next year, is exactly 7 days later. The number of that week is the number of weeks.
        var dateInLastWeek = new DateTime(year, 12, 28);

        return GetIsoWeekNumber(dateInLastWeek);
    }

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