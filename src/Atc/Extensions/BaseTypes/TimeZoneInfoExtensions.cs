// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="TimeZoneInfo"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class TimeZoneInfoExtensions
{
    /// <param name="timeZone">The time zone the local date and time belongs to.</param>
    extension(TimeZoneInfo timeZone)
    {
        /// <summary>
        /// Converts a local date and time in the time zone to the instant it names, also on days
        /// when daylight saving time starts or ends.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The <see cref="DateTime.Kind"/> of <paramref name="localDateTime"/> is ignored: its date and
        /// time are always read as a wall-clock time in the time zone.
        /// </para>
        /// <para>
        /// A time that does not exist, because the clocks moved forward over it, moves forward by the
        /// length of the gap (02:30 on a day the clocks jump from 02:00 to 03:00 becomes 03:30).
        /// A time that occurs twice, because the clocks moved back, resolves to its first occurrence.
        /// </para>
        /// </remarks>
        /// <param name="localDateTime">The wall-clock date and time in the time zone.</param>
        /// <returns>The instant, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset ToDateTimeOffset(DateTime localDateTime)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            // Only instant-to-offset lookups are used: IsInvalidTime, IsAmbiguousTime and GetUtcOffset(DateTime)
            // miss clock changes that the operating system's time zone data stores as a change of the base offset,
            // which is common with the IANA data on Linux and macOS.
            // Assumes the zone does not change its offset twice within a day of the local time.
            var local = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
            var offsetBefore = GetUtcOffsetAt(timeZone, local.Ticks - TimeSpan.TicksPerDay);
            var offsetAfter = GetUtcOffsetAt(timeZone, local.Ticks + TimeSpan.TicksPerDay);

            // The larger offset gives the earlier instant, so trying it first resolves a time that occurs twice
            // to its first occurrence.
            var largerOffset = offsetBefore >= offsetAfter ? offsetBefore : offsetAfter;
            var smallerOffset = offsetBefore >= offsetAfter ? offsetAfter : offsetBefore;

            if (IsOffsetOfLocalTime(timeZone, local, largerOffset))
            {
                return new DateTimeOffset(local, largerOffset);
            }

            if (IsOffsetOfLocalTime(timeZone, local, smallerOffset))
            {
                return new DateTimeOffset(local, smallerOffset);
            }

            // No offset maps back to the local time, so the clocks skipped it. Reading it with the offset in force
            // before the gap moves it forward by the length of the gap.
            var instant = new DateTimeOffset(local.Ticks - offsetBefore.Ticks, TimeSpan.Zero);
            return TimeZoneInfo.ConvertTime(instant, timeZone);
        }

#if NET
        /// <summary>
        /// Converts a local date and time in the time zone to the instant it names, also on days
        /// when daylight saving time starts or ends.
        /// </summary>
        /// <remarks>
        /// A time that does not exist, because the clocks moved forward over it, moves forward by the
        /// length of the gap. A time that occurs twice, because the clocks moved back, resolves to its
        /// first occurrence.
        /// </remarks>
        /// <param name="date">The local date in the time zone.</param>
        /// <param name="time">The local time of day in the time zone.</param>
        /// <returns>The instant, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset ToDateTimeOffset(
            DateOnly date,
            TimeOnly time)
            => timeZone.ToDateTimeOffset(date.ToDateTime(time));

        /// <summary>
        /// Returns the instant a local date starts in the time zone, also on days when daylight saving time
        /// starts or ends.
        /// </summary>
        /// <remarks>
        /// The day starts at local midnight, or at the first moment after the gap when the clocks skip midnight.
        /// When midnight occurs twice, the day starts at the first one. The day ends where the next one starts:
        /// <c>timeZone.StartOfDay(date.AddDays(1))</c>. Call <see cref="DateTimeOffset.ToUniversalTime"/> on the
        /// result when the instant is needed in UTC.
        /// </remarks>
        /// <param name="date">The local date in the time zone.</param>
        /// <returns>The start of the local date, with the time zone's UTC offset at that instant.</returns>
        /// <exception cref="ArgumentNullException">The time zone is <see langword="null"/>.</exception>
        public DateTimeOffset StartOfDay(DateOnly date)
            => timeZone.ToDateTimeOffset(date.ToDateTime(TimeOnly.MinValue));
#endif

        /// <summary>
        /// Returns the instant a local month starts in the time zone, also when daylight saving time starts
        /// or ends on its first day.
        /// </summary>
        /// <remarks>
        /// The month starts at local midnight on its first day, or at the first moment after the gap when the
        /// clocks skip that midnight. Call <see cref="DateTimeOffset.ToUniversalTime"/> on the result when the
        /// instant is needed in UTC.
        /// </remarks>
        /// <param name="year">The year, from 1 to 9999.</param>
        /// <param name="month">The month, from 1 to 12.</param>
        /// <returns>The start of the local month, with the time zone's UTC offset at that instant.</returns>
        /// <exception cref="ArgumentNullException">The time zone is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="year"/> or <paramref name="month"/> is out of range.</exception>
        public DateTimeOffset StartOfMonth(
            int year,
            int month)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            return timeZone.ToDateTimeOffset(new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }

    private static bool IsOffsetOfLocalTime(
        TimeZoneInfo timeZone,
        DateTime local,
        TimeSpan offset)
    {
        var utcTicks = local.Ticks - offset.Ticks;
        return utcTicks >= DateTime.MinValue.Ticks &&
               utcTicks <= DateTime.MaxValue.Ticks &&
               GetUtcOffsetAt(timeZone, utcTicks) == offset;
    }

    private static TimeSpan GetUtcOffsetAt(
        TimeZoneInfo timeZone,
        long utcTicks)
    {
        var clampedTicks = utcTicks < DateTime.MinValue.Ticks
            ? DateTime.MinValue.Ticks
            : utcTicks > DateTime.MaxValue.Ticks
                ? DateTime.MaxValue.Ticks
                : utcTicks;

        return timeZone.GetUtcOffset(new DateTimeOffset(clampedTicks, TimeSpan.Zero));
    }
}