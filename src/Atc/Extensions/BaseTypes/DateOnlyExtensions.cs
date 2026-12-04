#if NET
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="DateOnly"/> struct.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class DateOnlyExtensions
{
    /// <param name="date">The date to calculate from.</param>
    extension(DateOnly date)
    {
        /// <summary>
        /// Returns the first day of the week that contains the date.
        /// </summary>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>The most recent <paramref name="firstDayOfWeek"/> on or before <paramref name="date"/>.</returns>
        public DateOnly StartOfWeek(DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => date.AddDays(-CalendarMath.DaysSinceStartOfWeek(date.DayOfWeek, firstDayOfWeek));

        /// <summary>
        /// Returns the last day of the week that contains the date.
        /// </summary>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>The day six days after <see cref="StartOfWeek(DateOnly, DayOfWeek)"/>.</returns>
        public DateOnly EndOfWeek(DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => date.StartOfWeek(firstDayOfWeek).AddDays(6);

        /// <summary>
        /// Returns the first day of the month that contains the date.
        /// </summary>
        /// <returns>The 1st of the month of <paramref name="date"/>.</returns>
        public DateOnly StartOfMonth()
            => new(date.Year, date.Month, 1);

        /// <summary>
        /// Returns the last day of the month that contains the date.
        /// </summary>
        /// <returns>The last day of the month of <paramref name="date"/>.</returns>
        public DateOnly EndOfMonth()
            => new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

        /// <summary>
        /// Returns the first day of the year that contains the date.
        /// </summary>
        /// <returns>1 January of the year of <paramref name="date"/>.</returns>
        public DateOnly StartOfYear()
            => new(date.Year, 1, 1);

        /// <summary>
        /// Returns the last day of the year that contains the date.
        /// </summary>
        /// <returns>31 December of the year of <paramref name="date"/>.</returns>
        public DateOnly EndOfYear()
            => new(date.Year, 12, 31);

        /// <summary>
        /// Splits the range from the date up to <paramref name="to"/> into consecutive periods of at most
        /// <paramref name="maxMonths"/> months, for example to stay within an API's maximum request period.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Each period is half-open: it includes its <c>From</c> and excludes its <c>To</c>, which is the
        /// next period's <c>From</c>. The last period ends at <paramref name="to"/>.
        /// </para>
        /// <para>
        /// Period boundaries are counted from the date itself, so a month-end start keeps landing on
        /// month ends: from 31 January in one-month periods, the boundaries are 28 (or 29) February,
        /// 31 March, 30 April, and so on.
        /// </para>
        /// </remarks>
        /// <param name="to">The end of the range (exclusive).</param>
        /// <param name="maxMonths">The longest period, in months.</param>
        /// <returns>The periods in order; empty when <paramref name="to"/> is not after the date.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxMonths"/> is less than 1.</exception>
        public IReadOnlyList<(DateOnly From, DateOnly To)> SplitIntoPeriods(
            DateOnly to,
            int maxMonths)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(maxMonths, 1);

            var periods = new List<(DateOnly From, DateOnly To)>();
            var monthsUntilEnd = ((to.Year - date.Year) * 12) + to.Month - date.Month;
            var periodStart = date;
            var months = 0;

            while (periodStart < to)
            {
                months += maxMonths;
                var periodEnd = months > monthsUntilEnd
                    ? to
                    : date.AddMonths(months);
                if (periodEnd > to)
                {
                    periodEnd = to;
                }

                periods.Add((periodStart, periodEnd));
                periodStart = periodEnd;
            }

            return periods;
        }
    }
}
#endif