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

            var local = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
            if (timeZone.IsInvalidTime(local))
            {
                // Across a gap the offset grows, so the smaller offset is the one before the gap.
                // Reading the time with that offset moves it forward by the length of the gap.
                var offsetBefore = timeZone.GetUtcOffset(local.AddDays(-1));
                var offsetAfter = timeZone.GetUtcOffset(local.AddDays(1));
                var offset = offsetBefore < offsetAfter ? offsetBefore : offsetAfter;
                var instant = new DateTimeOffset(local.Ticks - offset.Ticks, TimeSpan.Zero);
                return TimeZoneInfo.ConvertTime(instant, timeZone);
            }

            if (timeZone.IsAmbiguousTime(local))
            {
                // The first occurrence is before the clocks move back, so it has the larger offset.
                return new DateTimeOffset(local, timeZone.GetAmbiguousTimeOffsets(local).Max());
            }

            return new DateTimeOffset(local, timeZone.GetUtcOffset(local));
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
#endif
    }
}