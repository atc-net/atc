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
        /// Gets the number of ISO 8601 weeks in the given year.
        /// </summary>
        /// <returns>52 or 53 depending on the year.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public int GetNumberOfWeeksByYear()
            => CalendarMath.GetNumberOfIsoWeeks(year);

        /// <summary>
        /// Gets the number of ISO 8601 weeks in the given year.
        /// Use this variant when rendering the value for display in a user interface.
        /// </summary>
        /// <returns>52 or 53 depending on the year.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public int GetNumberOfWeeksByYearUi()
            => CalendarMath.GetNumberOfIsoWeeks(year);

        /// <summary>
        /// Gets the date of the first day of an ISO 8601 week in the given year.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Monday that starts the requested week.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public DateTime GetFirstDayOfWeekNumberByYear(int weekNumber)
            => CalendarMath.GetFirstDayOfIsoWeek(year, weekNumber);

        /// <summary>
        /// Gets the date of the first day of an ISO 8601 week in the given year.
        /// Use this variant when rendering dates for display in a user interface.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Monday that starts the requested week.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public DateTime GetFirstDayOfWeekNumberByYearUi(int weekNumber)
            => CalendarMath.GetFirstDayOfIsoWeek(year, weekNumber);

        /// <summary>
        /// Gets the date of the last day of an ISO 8601 week in the given year.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Sunday that ends the requested week.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public DateTime GetLastDayOfWeekNumberByYear(int weekNumber)
            => CalendarMath.GetFirstDayOfIsoWeek(year, weekNumber).AddDays(6);

        /// <summary>
        /// Gets the date of the last day of an ISO 8601 week in the given year.
        /// Use this variant when rendering dates for display in a user interface.
        /// </summary>
        /// <param name="weekNumber">The ISO week number (1–53).</param>
        /// <returns>The <see cref="DateTime"/> of the Sunday that ends the requested week.</returns>
        /// <remarks>
        /// The year is the ISO week-numbering year in the Gregorian calendar, for every culture. To get it from a date, use <c>GetWeekYear</c>:
        /// <see cref="DateTime.Year"/> is another year for some days around New Year.
        /// </remarks>
        public DateTime GetLastDayOfWeekNumberByYearUi(int weekNumber)
            => CalendarMath.GetFirstDayOfIsoWeek(year, weekNumber).AddDays(6);
    }
}