// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="int"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class IntegerExtensions
{
    /// <param name="a">a.</param>
    extension(int? a)
    {
        /// <summary>
        /// Determines whether the specified a is equal.
        /// </summary>
        /// <param name="b">The b.</param>
        /// <returns>
        ///   <see langword="true" /> if the specified a is equal; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsEqual(int? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }

            return a == b;
        }
    }

    /// <param name="number">The number.</param>
    extension(int number)
    {
        /// <summary>
        /// Determines whether the specified number is even.
        /// </summary>
        /// <returns><see langword="true" /> if the specified number is even; otherwise, <see langword="false" />.</returns>
        public bool IsEven()
            => (number & 1) == 0;

        /// <summary>
        /// Determines whether the specified number is odd.
        /// </summary>
        /// <returns><see langword="true" /> if the specified number is odd; otherwise, <see langword="false" />.</returns>
        public bool IsOdd()
            => (number & 1) == 1;

        /// <summary>
        /// Determines whether the specified number is prime.
        /// </summary>
        /// <returns><see langword="true" /> if the specified number is prime; otherwise, <see langword="false" />.</returns>
        public bool IsPrime()
        {
            if (number < 2)
            {
                return false;
            }

            if (number == 2)
            {
                return true;
            }

            if ((number & 1) == 0)
            {
                return false;
            }

            var bound = (int)Math.Sqrt(number);
            for (var i = 3; i <= bound; i += 2)
            {
                if (number % i == 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Determines whether [is binary sequence] [the specified number].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [is binary sequence] [the specified number]; otherwise, <see langword="false" />.
        /// </returns>
        /// <code><![CDATA[bool value = number.IsBinarySequence();]]></code>
        /// <example><![CDATA[
        /// int number = 8;
        /// bool value = number.IsBinarySequence();
        /// ]]></example>
        public bool IsBinarySequence()
            => number > 0 && (number & (number - 1)) == 0;
    }

    /// <param name="month">The month.</param>
    extension(int month)
    {
        /// <summary>
        /// Gets the month name by month number using the current UI culture.
        /// Use this variant when rendering output for display in a user interface.
        /// </summary>
        /// <param name="pascalCased">if set to <see langword="true" /> [pascal cased].</param>
        /// <returns>The name of the month.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", Justification = "OK.")]
        public string GetMonthNameByMonthNumberUi(bool pascalCased = false)
        {
            if (month < 1 || month > 12)
            {
                return string.Empty;
            }

            var timeBegin = DateTime.Parse("01-JAN-1970", GlobalizationConstants.EnglishCultureInfo);
            var time = timeBegin.AddMonths(month - 1);

            // ReSharper disable once StringLiteralTypo
            var str = time.ToString("MMMM", CultureInfo.CurrentUICulture);
            if (str.Length <= 0)
            {
                return string.Empty;
            }

            return pascalCased
                ? str.PascalCase()
                : str.ToLower(CultureInfo.CurrentUICulture);
        }
    }

    /// <param name="year">The year.</param>
    extension(int year)
    {
        /// <summary>
        /// Gets the number of weeks by year.
        /// </summary>
        /// <returns>The get number of weeks.</returns>
        public int GetNumberOfWeeksByYear()
            => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(new DateTime(year, 12, 28), CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        /// <summary>
        /// Returns the number of ISO weeks in the given year using the current UI culture's calendar.
        /// Use this variant when rendering the value for display in a user interface.
        /// </summary>
        /// <returns>52 or 53 depending on the year and calendar.</returns>
        public int GetNumberOfWeeksByYearUi()
            => CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(new DateTime(year, 12, 28), CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        /// <summary>
        /// Get the date of the first day in the given year and week number.
        /// </summary>
        /// <param name="weekNumber">The week number.</param>
        /// <returns>The date of the first day in the given year and week number.</returns>
        public DateTime GetFirstDayOfWeekNumberByYear(int weekNumber)
        {
            var calendar = CultureInfo.CurrentCulture.Calendar;
            var firstOfYear = new DateTime(year, 1, 1, calendar);
            var daysOffset = DayOfWeek.Thursday - firstOfYear.DayOfWeek;

            var firstThursday = firstOfYear.AddDays(daysOffset);
            var firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var weekNum = weekNumber;

            if (firstWeek <= 1)
            {
                weekNum -= 1;
            }

            var result = firstThursday.AddDays(weekNum * 7);
            return result.AddDays(-3);
        }

        /// <summary>
        /// Gets the date of the first day of a given week in a given year using the current UI culture's calendar.
        /// Use this variant when rendering dates for display in a user interface.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Monday that starts the requested week.</returns>
        public DateTime GetFirstDayOfWeekNumberByYearUi(int weekNumber)
        {
            var calendar = CultureInfo.CurrentUICulture.Calendar;
            var firstOfYear = new DateTime(year, 1, 1, calendar);
            var daysOffset = DayOfWeek.Thursday - firstOfYear.DayOfWeek;

            var firstThursday = firstOfYear.AddDays(daysOffset);
            var firstWeek = CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

            var weekNum = weekNumber;

            if (firstWeek <= 1)
            {
                weekNum -= 1;
            }

            var result = firstThursday.AddDays(weekNum * 7);
            return result.AddDays(-3);
        }

        /// <summary>
        /// Get the date of the last day in the given year and week number.
        /// </summary>
        /// <param name="weekNumber">The week number.</param>
        /// <returns>The date of the last day in the given year and week number.</returns>
        public DateTime GetLastDayOfWeekNumberByYear(int weekNumber)
            => GetFirstDayOfWeekNumberByYear(year, weekNumber).AddDays(6);

        /// <summary>
        /// Gets the date of the last day of a given week in a given year using the current UI culture's calendar.
        /// Use this variant when rendering dates for display in a user interface.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Sunday that ends the requested week.</returns>
        public DateTime GetLastDayOfWeekNumberByYearUi(int weekNumber)
            => GetFirstDayOfWeekNumberByYearUi(year, weekNumber).AddDays(6);
    }
}