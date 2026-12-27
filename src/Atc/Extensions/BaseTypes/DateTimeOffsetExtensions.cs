// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="DateTimeOffset"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class DateTimeOffsetExtensions
{
    /// <param name="dateTimeOffset">DateTime Base, from where the calculation will be preformed.</param>
    extension(DateTimeOffset dateTimeOffset)
    {
        /// <summary>
        /// Returns true if the date time offset is between or equal to one of the two values.
        /// </summary>
        /// <param name="startDate">Start date to check for.</param>
        /// <param name="endDate">End date to check for.</param>
        /// <returns>boolean value indicating if the date is between or equal to one of the two values.</returns>
        public bool IsBetween(
            DateTimeOffset startDate,
            DateTimeOffset endDate)
        {
            var ticks = dateTimeOffset.Ticks;
            return ticks >= startDate.Ticks && ticks <= endDate.Ticks;
        }

        /// <summary>
        /// Resets to start of current hour.
        /// </summary>
        /// <returns>The dateTimeOffset with the seconds and milliseconds as 0.</returns>
        public DateTimeOffset ResetToStartOfCurrentHour()
            => new(
                dateTimeOffset.Year,
                dateTimeOffset.Month,
                dateTimeOffset.Day,
                dateTimeOffset.Hour,
                0,
                0,
                dateTimeOffset.Offset);

        /// <summary>
        /// Sets the hour and minutes.
        /// </summary>
        /// <param name="hour">The hour.</param>
        /// <param name="minutes">The minutes.</param>
        /// <returns>The dateTimeOffset with the specified hour and minutes.</returns>
        public DateTimeOffset SetHourAndMinutes(
            int hour,
            int minutes)
            => new(
                dateTimeOffset.Year,
                dateTimeOffset.Month,
                dateTimeOffset.Day,
                hour,
                minutes,
                0,
                dateTimeOffset.Offset);

        /// <summary>Converts the DateTimeOffset to a unix time - seconds starting from 1-1-1970.</summary>
        /// <returns>The long value from a DateTimeOffset.</returns>
        /// <code><![CDATA[long unixTime = DateTimeOffset.ToUnixTime(value);]]></code>
        /// <example><![CDATA[
        /// DateTimeOffset dateTimeOffset = new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
        /// long unixTime = dateTimeOffset.ToUnixTime();
        /// ]]></example>
        public long ToUnixTime()
            => dateTimeOffset.ToUnixTimeSeconds();

        /// <summary>
        /// To the iso8601 date.
        /// </summary>
        public string ToIso8601Date()
            => dateTimeOffset.ToString(GlobalizationConstants.DateTimeIso8601, GlobalizationConstants.EnglishCultureInfo);

        /// <summary>
        /// To the iso8601 UTC date.
        /// </summary>
        public string ToIso8601UtcDate()
            => dateTimeOffset
                .ToUniversalTime()
                .ToString(GlobalizationConstants.DateTimeIso8601, GlobalizationConstants.EnglishCultureInfo);

        /// <summary>
        /// Converts a DateTimeOffset to a string using the long date pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTimeOffset using the long date pattern of the current UI culture.</returns>
        public string ToLongDateStringUi()
            => dateTimeOffset.ToLongDateString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the long date pattern of the provided DateTimeFormatInfo.
        /// </summary>
        /// <param name="dateTimeFormatInfo">The DateTimeFormatInfo specifying the format to use.</param>
        /// <returns>
        /// A string representation of the DateTime using the long date pattern
        /// of the provided DateTimeFormatInfo.
        /// </returns>
        public string ToLongDateString(DateTimeFormatInfo dateTimeFormatInfo)
        {
            ArgumentNullException.ThrowIfNull(dateTimeFormatInfo);

            return dateTimeOffset.ToString(
                dateTimeFormatInfo.LongDatePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTimeOffset to a string using the long time pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTimeOffset using the long time pattern of the current UI culture.</returns>
        public string ToLongTimeStringUi()
            => dateTimeOffset.ToLongTimeString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the long time pattern of the provided DateTimeFormatInfo.
        /// </summary>
        /// <param name="dateTimeFormatInfo">The DateTimeFormatInfo specifying the format to use.</param>
        /// <returns>
        /// A string representation of the DateTime using the long time pattern of the provided DateTimeFormatInfo.
        /// </returns>
        public string ToLongTimeString(DateTimeFormatInfo dateTimeFormatInfo)
        {
            ArgumentNullException.ThrowIfNull(dateTimeFormatInfo);

            return dateTimeOffset.ToString(
                dateTimeFormatInfo.LongTimePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTimeOffset to a string using the short date pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTimeOffset using the short date pattern of the current UI culture.</returns>
        public string ToShortDateStringUi()
            => dateTimeOffset.ToShortDateString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a <see cref="DateTimeOffset"/> to a string using the short date pattern of the specified culture.
        /// </summary>
        /// <param name="cultureInfo">The culture whose short date pattern is used.</param>
        /// <returns>A string representation of the date using the short date pattern of <paramref name="cultureInfo"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cultureInfo"/> is null.</exception>
        public string ToShortDateStringUsingSpecificCulture(
            CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(cultureInfo);
            return dateTimeOffset.ToShortDateString(cultureInfo.DateTimeFormat);
        }

        /// <summary>
        /// Converts a DateTime to a string using the short date pattern of the provided DateTimeFormatInfo.
        /// </summary>
        /// <param name="dateTimeFormatInfo">The DateTimeFormatInfo specifying the format to use.</param>
        /// <returns>
        /// A string representation of the DateTime using the short date pattern of the provided DateTimeFormatInfo.
        /// </returns>
        public string ToShortDateString(DateTimeFormatInfo dateTimeFormatInfo)
        {
            ArgumentNullException.ThrowIfNull(dateTimeFormatInfo);

            return dateTimeOffset.ToString(
                dateTimeFormatInfo.ShortDatePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTimeOffset to a string using the short time pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTimeOffset using the short time pattern of the current UI culture.</returns>
        public string ToShortTimeStringUi()
            => dateTimeOffset.ToShortTimeString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the short time pattern of the provided DateTimeFormatInfo.
        /// </summary>
        /// <param name="dateTimeFormatInfo">The DateTimeFormatInfo specifying the format to use.</param>
        /// <returns>
        /// A string representation of the DateTime using the short time pattern of the provided DateTimeFormatInfo.
        /// </returns>
        public string ToShortTimeString(DateTimeFormatInfo dateTimeFormatInfo)
        {
            ArgumentNullException.ThrowIfNull(dateTimeFormatInfo);

            return dateTimeOffset.ToString(
                dateTimeFormatInfo.ShortTimePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the very start of the same day (00:00:00.000),
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>Midnight at the start of the date, with the same UTC offset.</returns>
        public DateTimeOffset StartOfDay()
            => new(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 0, 0, 0, dateTimeOffset.Offset);

        /// <summary>
        /// Returns the instant the day containing this instant starts, in a time zone.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="StartOfDay(DateTimeOffset)"/>, this uses the time zone's own offset at midnight, so it
        /// is right on days when daylight saving time starts or ends. If the clocks skip midnight, the day starts
        /// at the first moment after the gap.
        /// </remarks>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <returns>The start of the local day, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset StartOfDay(TimeZoneInfo timeZone)
            => dateTimeOffset.StartOfPeriod(CalendarPeriod.Day, timeZone);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the very end of the same day (23:59:59.9999999),
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>The last representable tick of the date, with the same UTC offset.</returns>
        public DateTimeOffset EndOfDay()
            => new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, dateTimeOffset.Day, 0, 0, 0, dateTimeOffset.Offset)
                .AddDays(1)
                .AddTicks(-1);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the first day of the same month at midnight,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>The first day of the month, with the same UTC offset.</returns>
        public DateTimeOffset StartOfMonth()
            => new(dateTimeOffset.Year, dateTimeOffset.Month, 1, 0, 0, 0, dateTimeOffset.Offset);

        /// <summary>
        /// Returns the instant the month containing this instant starts, in a time zone.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="StartOfMonth(DateTimeOffset)"/>, this uses the time zone's own offset at the start of
        /// the month, so it is right across daylight saving time changes.
        /// </remarks>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <returns>The start of the local month, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset StartOfMonth(TimeZoneInfo timeZone)
            => dateTimeOffset.StartOfPeriod(CalendarPeriod.Month, timeZone);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the last tick of the last day of the same month,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>The last representable tick of the month, with the same UTC offset.</returns>
        public DateTimeOffset EndOfMonth()
            => new DateTimeOffset(dateTimeOffset.Year, dateTimeOffset.Month, DateTime.DaysInMonth(dateTimeOffset.Year, dateTimeOffset.Month), 0, 0, 0, dateTimeOffset.Offset)
                .AddDays(1)
                .AddTicks(-1);

        /// <summary>
        /// Determines whether the date falls on a Saturday or Sunday.
        /// </summary>
        /// <returns><see langword="true"/> if the day of week is <see cref="DayOfWeek.Saturday"/> or <see cref="DayOfWeek.Sunday"/>; otherwise, <see langword="false"/>.</returns>
        public bool IsWeekend()
            => dateTimeOffset.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to midnight on the first day of the week that contains the date,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <remarks>
        /// The offset is kept as is, so on a week where daylight saving time starts or ends the result may not be
        /// the true start of the week in a time zone. Use <see cref="StartOfWeek(DateTimeOffset, TimeZoneInfo, DayOfWeek)"/> for that.
        /// </remarks>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>Midnight on the most recent <paramref name="firstDayOfWeek"/>, with the same UTC offset.</returns>
        public DateTimeOffset StartOfWeek(
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTimeOffset.StartOfDay().AddDays(-CalendarMath.DaysSinceStartOfWeek(dateTimeOffset.DayOfWeek, firstDayOfWeek));

        /// <summary>
        /// Returns the instant the week containing this instant starts, in a time zone.
        /// </summary>
        /// <remarks>
        /// Unlike <see cref="StartOfWeek(DateTimeOffset, DayOfWeek)"/>, this uses the time zone's own offset at
        /// the start of the week, so it is right across daylight saving time changes.
        /// </remarks>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>The start of the local week, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset StartOfWeek(
            TimeZoneInfo timeZone,
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTimeOffset.StartOfPeriod(CalendarPeriod.Week, timeZone, firstDayOfWeek);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the last tick of the last day of the week that contains the date,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>The last representable tick of the week, with the same UTC offset.</returns>
        public DateTimeOffset EndOfWeek(
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTimeOffset.StartOfWeek(firstDayOfWeek).AddDays(7).AddTicks(-1);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to midnight on 1 January of the same year,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>The first day of the year, with the same UTC offset.</returns>
        public DateTimeOffset StartOfYear()
            => new(dateTimeOffset.Year, 1, 1, 0, 0, 0, dateTimeOffset.Offset);

        /// <summary>
        /// Returns the instant the year containing this instant starts, in a time zone.
        /// </summary>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <returns>The start of the local year, with the time zone's UTC offset at that instant.</returns>
        public DateTimeOffset StartOfYear(TimeZoneInfo timeZone)
            => dateTimeOffset.StartOfPeriod(CalendarPeriod.Year, timeZone);

        /// <summary>
        /// Returns a new <see cref="DateTimeOffset"/> set to the last tick of 31 December of the same year,
        /// preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <returns>The last representable tick of the year, with the same UTC offset.</returns>
        public DateTimeOffset EndOfYear()
            => new DateTimeOffset(dateTimeOffset.Year, 12, 31, 0, 0, 0, dateTimeOffset.Offset)
                .AddTicks(TimeSpan.TicksPerDay - 1);

        /// <summary>
        /// Rounds the instant down to a whole multiple of <paramref name="interval"/>, for example to the start
        /// of its 15-minute or 1-hour bucket, preserving the original <see cref="DateTimeOffset.Offset"/>.
        /// </summary>
        /// <remarks>
        /// Buckets are counted in UTC from <see cref="DateTime.MinValue"/>, so the same instant always lands in
        /// the same bucket whatever its offset. An interval that divides a day (such as 15 minutes, 1 hour or
        /// 6 hours) aligns with midnight UTC, and a 7-day interval starts on a Monday, UTC.
        /// </remarks>
        /// <param name="interval">The bucket length.</param>
        /// <returns>The start of the bucket that contains the instant, with the same UTC offset.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
        public DateTimeOffset FloorTo(TimeSpan interval)
        {
            var intervalTicks = CalendarMath.GetPositiveTicks(interval, nameof(interval));
            var utcTicks = dateTimeOffset.UtcTicks;
            return new DateTimeOffset(utcTicks - (utcTicks % intervalTicks), TimeSpan.Zero)
                .ToOffset(dateTimeOffset.Offset);
        }

        /// <summary>
        /// Rounds the instant up to a whole multiple of <paramref name="interval"/>, preserving the original
        /// <see cref="DateTimeOffset.Offset"/>; an instant already on a multiple is returned unchanged.
        /// </summary>
        /// <remarks>
        /// Buckets are counted in UTC from <see cref="DateTime.MinValue"/>, as in <see cref="FloorTo(DateTimeOffset, TimeSpan)"/>.
        /// </remarks>
        /// <param name="interval">The bucket length.</param>
        /// <returns>The end of the bucket that contains the instant, or the instant itself when it is on a bucket boundary.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
        public DateTimeOffset CeilingTo(TimeSpan interval)
        {
            var floor = dateTimeOffset.FloorTo(interval);
            return floor == dateTimeOffset
                ? floor
                : floor.Add(interval);
        }

        /// <summary>
        /// Returns the instant the calendar period containing this instant starts, in a time zone.
        /// </summary>
        /// <remarks>
        /// The period starts at local midnight on its first day, read with the time zone's own offset at that
        /// moment, so the result is right on days when daylight saving time starts or ends. If the clocks skip
        /// midnight, the period starts at the first moment after the gap.
        /// </remarks>
        /// <param name="period">The calendar period.</param>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <param name="firstDayOfWeek">The day a week starts on, for <see cref="CalendarPeriod.Week"/>; Monday by default, as in ISO 8601.</param>
        /// <returns>The start of the local period, with the time zone's UTC offset at that instant.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="timeZone"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="period"/> is not a defined <see cref="CalendarPeriod"/>.</exception>
        public DateTimeOffset StartOfPeriod(
            CalendarPeriod period,
            TimeZoneInfo timeZone,
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            var local = dateTimeOffset.ToTimeZone(timeZone).DateTime;
            var localStart = period switch
            {
                CalendarPeriod.Day => local.Date,
                CalendarPeriod.Week => local.Date.AddDays(-CalendarMath.DaysSinceStartOfWeek(local.DayOfWeek, firstDayOfWeek)),
                CalendarPeriod.Month => new DateTime(local.Year, local.Month, 1),
                CalendarPeriod.Year => new DateTime(local.Year, 1, 1),
                _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Unknown calendar period."),
            };

            return timeZone.ToDateTimeOffset(localStart);
        }

        /// <summary>
        /// Determines whether this instant is exactly where a calendar period starts in a time zone,
        /// for example local midnight, local midnight on a Monday, or local midnight on the 1st.
        /// </summary>
        /// <param name="period">The calendar period.</param>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <param name="firstDayOfWeek">The day a week starts on, for <see cref="CalendarPeriod.Week"/>; Monday by default, as in ISO 8601.</param>
        /// <returns><see langword="true"/> if the instant equals <see cref="StartOfPeriod(DateTimeOffset, CalendarPeriod, TimeZoneInfo, DayOfWeek)"/>; otherwise, <see langword="false"/>.</returns>
        public bool IsStartOfPeriod(
            CalendarPeriod period,
            TimeZoneInfo timeZone,
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTimeOffset.StartOfPeriod(period, timeZone, firstDayOfWeek).UtcTicks == dateTimeOffset.UtcTicks;

        /// <summary>
        /// Converts the instant to a time zone: the same moment, shown with the time zone's UTC offset at that moment.
        /// </summary>
        /// <param name="timeZone">The time zone to convert to.</param>
        /// <returns>The same instant, with the local date, time and UTC offset in <paramref name="timeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="timeZone"/> is <see langword="null"/>.</exception>
        public DateTimeOffset ToTimeZone(TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            return TimeZoneInfo.ConvertTime(dateTimeOffset, timeZone);
        }

        /// <summary>
        /// Adds an ISO 8601 duration, <paramref name="count"/> times: the years and months first, then the days,
        /// then the time part.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The duration is multiplied before it is added, so <c>start.Add(P1M, 3)</c> from 31 January gives 30 April
        /// (in a leap year or not); adding <c>P1M</c> three times in a row would give 28 or 29 April. Use the count to
        /// step through a series, such as the start of each interval in a report.
        /// </para>
        /// <para>
        /// Without <paramref name="timeZone"/>, days are added in the value's own UTC offset, so a day is always 24 hours.
        /// With it, years, months and days move the local date in that zone and keep the local time of day, also across
        /// a daylight-saving change; a time that falls in the spring-forward gap moves forward. The time part is then
        /// added as elapsed time. The result has the zone's UTC offset.
        /// </para>
        /// </remarks>
        /// <param name="duration">The duration to add; a negative duration goes back in time.</param>
        /// <param name="count">How many times to add the duration; 0 returns the value unchanged and a negative count subtracts.</param>
        /// <param name="timeZone">The time zone whose calendar days count, or <see langword="null"/> to use the value's own offset.</param>
        /// <returns>The resulting instant.</returns>
        /// <exception cref="OverflowException">The duration multiplied by <paramref name="count"/> is too large.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The result is before <see cref="DateTimeOffset.MinValue"/> or after <see cref="DateTimeOffset.MaxValue"/>.</exception>
        public DateTimeOffset Add(
            Iso8601Duration duration,
            int count = 1,
            TimeZoneInfo? timeZone = null)
        {
            var total = duration.Multiply(count);
            if (total.IsZero)
            {
                return timeZone is null
                    ? dateTimeOffset
                    : TimeZoneInfo.ConvertTime(dateTimeOffset, timeZone);
            }

            var sign = total.IsNegative ? -1 : 1;
            var months = sign * (((long)total.Years * 12) + total.Months);
            if (months is > 120_000 or < -120_000)
            {
                throw new ArgumentOutOfRangeException(nameof(duration), "The result is outside the range of DateTimeOffset.");
            }

            DateTimeOffset result;

            if (timeZone is null)
            {
                result = dateTimeOffset
                    .AddMonths((int)months)
                    .AddDays(sign * total.Days);
            }
            else
            {
                var local = TimeZoneInfo.ConvertTime(dateTimeOffset, timeZone).DateTime
                    .AddMonths((int)months)
                    .AddDays(sign * total.Days);
                result = timeZone.ToDateTimeOffset(local);
            }

            if (total.Time != TimeSpan.Zero)
            {
                result = result.Add(sign > 0 ? total.Time : total.Time.Negate());
            }

            return timeZone is null
                ? result
                : TimeZoneInfo.ConvertTime(result, timeZone);
        }

        /// <summary>
        /// Splits the range from this instant up to <paramref name="to"/> into consecutive periods no longer than
        /// <paramref name="maxLength"/>, for example to stay within an API's maximum request period.
        /// </summary>
        /// <remarks>
        /// Each period is half-open: it includes its <c>From</c> and excludes its <c>To</c>, which is the next
        /// period's <c>From</c>. All periods but the last are exactly <paramref name="maxLength"/> long, and the last
        /// ends at <paramref name="to"/>.
        /// </remarks>
        /// <param name="to">The end of the range (exclusive).</param>
        /// <param name="maxLength">The longest period.</param>
        /// <returns>The periods in order; empty when <paramref name="to"/> is not after this instant.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLength"/> is zero or negative.</exception>
        public IReadOnlyList<(DateTimeOffset From, DateTimeOffset To)> SplitIntoPeriods(
            DateTimeOffset to,
            TimeSpan maxLength)
        {
            CalendarMath.GetPositiveTicks(maxLength, nameof(maxLength));

            var periods = new List<(DateTimeOffset From, DateTimeOffset To)>();
            var periodStart = dateTimeOffset;
            while (periodStart < to)
            {
                var periodEnd = to - periodStart > maxLength
                    ? periodStart + maxLength
                    : to;
                periods.Add((periodStart, periodEnd));
                periodStart = periodEnd;
            }

            return periods;
        }

#if NET
        /// <summary>
        /// Returns the calendar date of this instant in a time zone, for example the local business day.
        /// </summary>
        /// <param name="timeZone">The time zone whose calendar to use.</param>
        /// <returns>The local date in <paramref name="timeZone"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="timeZone"/> is <see langword="null"/>.</exception>
        public DateOnly ToDateOnly(TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            return DateOnly.FromDateTime(dateTimeOffset.ToTimeZone(timeZone).DateTime);
        }
#endif
    }

    /// <param name="startDate">The start date.</param>
    extension(DateTimeOffset startDate)
    {
        /// <summary>
        /// Gets the pretty time difference.
        /// </summary>
        /// <param name="decimalPrecision">The decimal precision.</param>
        public string GetPrettyTimeDiff(int decimalPrecision = 3)
            => GetPrettyTimeDiff(startDate, DateTime.Now, decimalPrecision);

        /// <summary>
        /// Gets the pretty time difference.
        /// </summary>
        /// <param name="endDate">The end date.</param>
        /// <param name="decimalPrecision">The decimal precision.</param>
        public string GetPrettyTimeDiff(
            DateTimeOffset endDate,
            int decimalPrecision = 3)
        {
            var timeSpan = new TimeSpan(endDate.Ticks - startDate.Ticks);
            return timeSpan.GetPrettyTime(decimalPrecision);
        }

        /// <summary>
        /// Find the diff between to DateTimes.
        /// </summary>
        /// <param name="endDate">The end date.</param>
        /// <param name="howToCompare">The how to compare.</param>
        /// <returns>The number between start date and end date, depend on the DiffCompareType.</returns>
        [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
        public double DateTimeDiff(
            DateTimeOffset endDate,
            DateTimeDiffCompareType howToCompare)
        {
            double diff;

            try
            {
                var timeSpan = new TimeSpan(endDate.Ticks - startDate.Ticks);
                diff = howToCompare switch
                {
                    DateTimeDiffCompareType.Ticks => Convert.ToDouble(timeSpan.Ticks),
                    DateTimeDiffCompareType.Milliseconds => Convert.ToDouble(timeSpan.TotalMilliseconds),
                    DateTimeDiffCompareType.Seconds => Convert.ToDouble(timeSpan.TotalSeconds),
                    DateTimeDiffCompareType.Minutes => Convert.ToDouble(timeSpan.TotalMinutes),
                    DateTimeDiffCompareType.Hours => Convert.ToDouble(timeSpan.TotalHours),
                    DateTimeDiffCompareType.Days => Convert.ToDouble(timeSpan.TotalDays),
                    DateTimeDiffCompareType.Year => Convert.ToDouble(timeSpan.TotalDays / 365),
                    DateTimeDiffCompareType.Quartal => Convert.ToDouble(timeSpan.TotalDays / 365 / 4),
                    _ => Convert.ToDouble(timeSpan.TotalDays),
                };
            }
            catch
            {
                diff = -1;
            }

            return diff;
        }
    }

    /// <param name="date">The date.</param>
    extension(DateTimeOffset date)
    {
        /// <summary>
        /// Gets the ISO 8601 week number from a given date.
        /// </summary>
        /// <returns>The week number from the given date.</returns>
        /// <remarks>
        /// The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday,
        /// so the last days of December can be in week 1, and the first days of January in week 52 or 53.
        /// Use <c>GetWeekYear</c>, not <see cref="DateTimeOffset.Year"/>, for the year of the week.
        /// Some cultures, such as en-US, number weeks by other rules. For those, call <see cref="Calendar.GetWeekOfYear"/> on the calendar of the culture
        /// with its <see cref="DateTimeFormatInfo.CalendarWeekRule"/> and <see cref="DateTimeFormatInfo.FirstDayOfWeek"/>.
        /// Do not do that for cultures that use <see cref="CalendarWeekRule.FirstFourDayWeek"/> and Monday, such as da-DK:
        /// it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
        /// </remarks>
        public int GetWeekNumber()
            => CalendarMath.GetIsoWeekNumber(date.DateTime);

        /// <summary>
        /// Gets the ISO 8601 week number from a given date.
        /// Use this variant when rendering the week number for display in a user interface.
        /// </summary>
        /// <returns>The week number from the given date.</returns>
        /// <remarks>
        /// The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday,
        /// so the last days of December can be in week 1, and the first days of January in week 52 or 53.
        /// Use <c>GetWeekYear</c>, not <see cref="DateTimeOffset.Year"/>, for the year of the week.
        /// Some cultures, such as en-US, number weeks by other rules. For those, call <see cref="Calendar.GetWeekOfYear"/> on the calendar of the culture
        /// with its <see cref="DateTimeFormatInfo.CalendarWeekRule"/> and <see cref="DateTimeFormatInfo.FirstDayOfWeek"/>.
        /// Do not do that for cultures that use <see cref="CalendarWeekRule.FirstFourDayWeek"/> and Monday, such as da-DK:
        /// it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
        /// </remarks>
        public int GetWeekNumberUi()
            => CalendarMath.GetIsoWeekNumber(date.DateTime);

        /// <summary>
        /// Gets the ISO 8601 week-numbering year: the year that the week of a given date belongs to.
        /// </summary>
        /// <returns>The Gregorian year that contains the Thursday of the week.</returns>
        /// <remarks>
        /// This differs from <see cref="DateTimeOffset.Year"/> for some days around New Year: 30 December 2025 is in week 1 of 2026.
        /// Use it together with <c>GetWeekNumber</c>, for example to group by week or to find the first day of the week.
        /// </remarks>
        public int GetWeekYear()
            => CalendarMath.GetThursdayOfIsoWeek(date.DateTime).Year;
    }
}