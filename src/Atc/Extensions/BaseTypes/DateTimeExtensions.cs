// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="DateTime"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class DateTimeExtensions
{
    /// <param name="date">DateTime Base, from where the calculation will be preformed.</param>
    extension(DateTime date)
    {
        /// <summary>
        /// Returns true if the date is between or equal to one of the two values.
        /// </summary>
        /// <param name="startDate">Start date to check for.</param>
        /// <param name="endDate">End date to check for.</param>
        /// <returns>boolean value indicating if the date is between or equal to one of the two values.</returns>
        public bool IsBetween(
            DateTime startDate,
            DateTime endDate)
        {
            var ticks = date.Ticks;
            return ticks >= startDate.Ticks && ticks <= endDate.Ticks;
        }

        /// <summary>
        /// Gets the ISO 8601 week number from a given date.
        /// </summary>
        /// <returns>The week number from the given date.</returns>
        /// <remarks>
        /// The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday,
        /// so the last days of December can be in week 1, and the first days of January in week 52 or 53.
        /// Use <c>GetWeekYear</c>, not <see cref="DateTime.Year"/>, for the year of the week.
        /// Some cultures, such as en-US, number weeks by other rules. For those, call <see cref="Calendar.GetWeekOfYear"/> on the calendar of the culture
        /// with its <see cref="DateTimeFormatInfo.CalendarWeekRule"/> and <see cref="DateTimeFormatInfo.FirstDayOfWeek"/>.
        /// Do not do that for cultures that use <see cref="CalendarWeekRule.FirstFourDayWeek"/> and Monday, such as da-DK:
        /// it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
        /// </remarks>
        public int GetWeekNumber()
            => CalendarMath.GetIsoWeekNumber(date);

        /// <summary>
        /// Gets the ISO 8601 week number from a given date.
        /// Use this variant when rendering the week number for display in a user interface.
        /// </summary>
        /// <returns>The week number from the given date.</returns>
        /// <remarks>
        /// The result is the same for every culture. Weeks start on Monday, and a week belongs to the Gregorian year that contains its Thursday,
        /// so the last days of December can be in week 1, and the first days of January in week 52 or 53.
        /// Use <c>GetWeekYear</c>, not <see cref="DateTime.Year"/>, for the year of the week.
        /// Some cultures, such as en-US, number weeks by other rules. For those, call <see cref="Calendar.GetWeekOfYear"/> on the calendar of the culture
        /// with its <see cref="DateTimeFormatInfo.CalendarWeekRule"/> and <see cref="DateTimeFormatInfo.FirstDayOfWeek"/>.
        /// Do not do that for cultures that use <see cref="CalendarWeekRule.FirstFourDayWeek"/> and Monday, such as da-DK:
        /// it returns 53 instead of 1 for the last days of December that are in week 1 of the next year.
        /// </remarks>
        public int GetWeekNumberUi()
            => CalendarMath.GetIsoWeekNumber(date);

        /// <summary>
        /// Gets the ISO 8601 week-numbering year: the year that the week of a given date belongs to.
        /// </summary>
        /// <returns>The Gregorian year that contains the Thursday of the week.</returns>
        /// <remarks>
        /// This differs from <see cref="DateTime.Year"/> for some days around New Year: 30 December 2025 is in week 1 of 2026.
        /// Use it together with <c>GetWeekNumber</c>, for example to group by week or to find the first day of the week.
        /// </remarks>
        public int GetWeekYear()
            => CalendarMath.GetThursdayOfIsoWeek(date).Year;
    }

    /// <param name="startDate">The start date.</param>
    extension(DateTime startDate)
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
            DateTime endDate,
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
            DateTime endDate,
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

    /// <param name="dateTime">The date time.</param>
    extension(DateTime dateTime)
    {
        /// <summary>
        /// To the iso8601 date.
        /// </summary>
        /// <example>
        /// string isoDate = DateTime.UtcNow.ToIso8601Date();.
        /// </example>
        public string ToIso8601Date()
            => dateTime.ToString(GlobalizationConstants.DateTimeIso8601, GlobalizationConstants.EnglishCultureInfo);

        /// <summary>
        /// To the iso8601 UTC date.
        /// </summary>
        public string ToIso8601UtcDate()
            => dateTime
                .ToUniversalTime()
                .ToString(GlobalizationConstants.DateTimeIso8601, GlobalizationConstants.EnglishCultureInfo);

        /// <summary>
        /// Converts a DateTime to a string using the long date pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTime using the long date pattern of the current UI culture.</returns>
        public string ToLongDateStringUi()
            => dateTime.ToLongDateString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the long date pattern of a specific culture.
        /// </summary>
        /// <param name="cultureInfo">The culture whose date format to use.</param>
        /// <returns>A string representation of the DateTime using the long date pattern of the specified culture.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cultureInfo"/> is null.</exception>
        public string ToLongDateStringUsingSpecificCulture(
            CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(cultureInfo);

            return dateTime.ToLongDateString(cultureInfo.DateTimeFormat);
        }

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

            return dateTime.ToString(
                dateTimeFormatInfo.LongDatePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTime to a string using the long time pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTime using the long time pattern of the current UI culture.</returns>
        public string ToLongTimeStringUi()
            => dateTime.ToLongTimeString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the long time pattern of a specific culture.
        /// </summary>
        /// <param name="cultureInfo">The culture whose time format to use.</param>
        /// <returns>A string representation of the DateTime using the long time pattern of the specified culture.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cultureInfo"/> is null.</exception>
        public string ToLongTimeStringUsingSpecificCulture(
            CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(cultureInfo);

            return dateTime.ToLongTimeString(cultureInfo.DateTimeFormat);
        }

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

            return dateTime.ToString(
                dateTimeFormatInfo.LongTimePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTime to a string using the short date pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTime using the short date pattern of the current UI culture.</returns>
        public string ToShortDateStringUi()
            => dateTime.ToShortDateString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the short date pattern of a specific culture.
        /// </summary>
        /// <param name="cultureInfo">The culture whose date format to use.</param>
        /// <returns>A string representation of the DateTime using the short date pattern of the specified culture.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cultureInfo"/> is null.</exception>
        public string ToShortDateStringUsingSpecificCulture(
            CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(cultureInfo);

            return dateTime.ToShortDateString(cultureInfo.DateTimeFormat);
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

            return dateTime.ToString(
                dateTimeFormatInfo.ShortDatePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Converts a DateTime to a string using the short time pattern of the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <returns>A string representation of the DateTime using the short time pattern of the current UI culture.</returns>
        public string ToShortTimeStringUi()
            => dateTime.ToShortTimeString(CultureInfo.CurrentUICulture.DateTimeFormat);

        /// <summary>
        /// Converts a DateTime to a string using the short time pattern of a specific culture.
        /// </summary>
        /// <param name="cultureInfo">The culture whose time format to use.</param>
        /// <returns>A string representation of the DateTime using the short time pattern of the specified culture.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cultureInfo"/> is null.</exception>
        public string ToShortTimeStringUsingSpecificCulture(
            CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(cultureInfo);

            return dateTime.ToShortTimeString(cultureInfo.DateTimeFormat);
        }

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

            return dateTime.ToString(
                dateTimeFormatInfo.ShortTimePattern,
                dateTimeFormatInfo);
        }

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the very start of the same day (00:00:00.000).
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <returns>Midnight at the start of <paramref name="dateTime"/>'s date.</returns>
        public DateTime StartOfDay()
            => dateTime.Date;

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the very end of the same day (23:59:59.9999999).
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <returns>The last representable tick of <paramref name="dateTime"/>'s date.</returns>
        public DateTime EndOfDay()
            => dateTime.Date.AddDays(1).AddTicks(-1);

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the first day of the same month at midnight (00:00:00.000).
        /// </summary>
        /// <returns>The first day of the month containing <paramref name="dateTime"/>.</returns>
        public DateTime StartOfMonth()
            => new(dateTime.Year, dateTime.Month, 1, 0, 0, 0, dateTime.Kind);

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the last tick of the last day of the same month.
        /// </summary>
        /// <returns>The last representable tick of the last day of the month containing <paramref name="dateTime"/>.</returns>
        public DateTime EndOfMonth()
            => new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month), 0, 0, 0, dateTime.Kind)
                .AddDays(1)
                .AddTicks(-1);

        /// <summary>
        /// Determines whether the specified date falls on a Saturday or Sunday.
        /// </summary>
        /// <returns><see langword="true"/> if the day of the week is <see cref="DayOfWeek.Saturday"/> or <see cref="DayOfWeek.Sunday"/>; otherwise, <see langword="false"/>.</returns>
        public bool IsWeekend()
            => dateTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to midnight on the first day of the week that contains the date.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>Midnight on the most recent <paramref name="firstDayOfWeek"/> on or before <paramref name="dateTime"/>'s date.</returns>
        public DateTime StartOfWeek(DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTime.Date.AddDays(-CalendarMath.DaysSinceStartOfWeek(dateTime.DayOfWeek, firstDayOfWeek));

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the last tick of the last day of the week that contains the date.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <param name="firstDayOfWeek">The day a week starts on; Monday by default, as in ISO 8601.</param>
        /// <returns>The last representable tick of the week containing <paramref name="dateTime"/>.</returns>
        public DateTime EndOfWeek(DayOfWeek firstDayOfWeek = DayOfWeek.Monday)
            => dateTime.StartOfWeek(firstDayOfWeek).AddDays(7).AddTicks(-1);

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to midnight on 1 January of the same year.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <returns>The first day of the year containing <paramref name="dateTime"/>.</returns>
        public DateTime StartOfYear()
            => new(dateTime.Year, 1, 1, 0, 0, 0, dateTime.Kind);

        /// <summary>
        /// Returns a new <see cref="DateTime"/> set to the last tick of 31 December of the same year.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <returns>The last representable tick of the year containing <paramref name="dateTime"/>.</returns>
        public DateTime EndOfYear()
            => new DateTime(dateTime.Year, 12, 31, 0, 0, 0, dateTime.Kind)
                .AddTicks(TimeSpan.TicksPerDay - 1);

        /// <summary>
        /// Rounds the date and time down to a whole multiple of <paramref name="interval"/>, for example to
        /// the start of its 15-minute or 1-hour bucket.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <remarks>
        /// Buckets are counted from <see cref="DateTime.MinValue"/>, so an interval that divides a day
        /// (such as 15 minutes, 1 hour or 6 hours) aligns with midnight, and a 7-day interval starts on a Monday.
        /// </remarks>
        /// <param name="interval">The bucket length.</param>
        /// <returns>The start of the bucket that contains <paramref name="dateTime"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
        public DateTime FloorTo(TimeSpan interval)
        {
            var intervalTicks = CalendarMath.GetPositiveTicks(interval, nameof(interval));
            return new DateTime(dateTime.Ticks - (dateTime.Ticks % intervalTicks), dateTime.Kind);
        }

        /// <summary>
        /// Rounds the date and time up to a whole multiple of <paramref name="interval"/>; a value already on
        /// a multiple is returned unchanged.
        /// The <see cref="DateTime.Kind"/> of the result matches the input.
        /// </summary>
        /// <remarks>
        /// Buckets are counted from <see cref="DateTime.MinValue"/>, as in <see cref="FloorTo(DateTime, TimeSpan)"/>.
        /// </remarks>
        /// <param name="interval">The bucket length.</param>
        /// <returns>The end of the bucket that contains <paramref name="dateTime"/>, or <paramref name="dateTime"/> when it is on a bucket boundary.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is zero or negative.</exception>
        public DateTime CeilingTo(TimeSpan interval)
        {
            var floor = dateTime.FloorTo(interval);
            return floor == dateTime
                ? floor
                : floor.Add(interval);
        }
    }
}