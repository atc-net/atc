// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="double"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class DoubleExtensions
{
    /// <summary>
    /// The tolerance used by <see cref="IsEqual(double,double)"/> and <see cref="IsZero"/>.
    /// Values whose absolute difference is at or below this threshold are considered equal.
    /// </summary>
    public const double DoubleEpsilon = 1e-9;

    /// <param name="a">The first value.</param>
    extension(double a)
    {
        /// <summary>
        /// Determines whether two double values are approximately equal within a tolerance of <see cref="DoubleEpsilon"/> (1e-9).
        /// This handles common floating-point arithmetic rounding, for example <c>0.1 + 0.2 == 0.3</c>.
        /// Use <see cref="IsEqual(double,double,int)"/> when an exact decimal-precision comparison is needed.
        /// </summary>
        /// <param name="b">The second value.</param>
        /// <returns>
        /// <see langword="true"/> if the absolute difference between <paramref name="a"/> and <paramref name="b"/>
        /// is at most <see cref="DoubleEpsilon"/>; otherwise, <see langword="false"/>.
        /// </returns>
        public bool IsEqual(double b)
            => Math.Abs(a - b) <= DoubleEpsilon;

        /// <summary>
        /// Compares two double values for equality with a specified precision.
        /// </summary>
        /// <param name="b">The second double value.</param>
        /// <param name="decimalPrecision">The number of decimal places to consider for comparison.</param>
        /// <returns><see langword="true"/> if the values are equal up to the specified precision; otherwise, <see langword="false"/>.</returns>
        public bool IsEqual(
            double b,
            int decimalPrecision)
            => ((decimal)a).IsEqual((decimal)b, decimalPrecision);
    }

    /// <param name="a">The first value.</param>
    extension(double? a)
    {
        /// <summary>
        /// Compare two values. Return <see langword="true" /> if they are equals.
        /// </summary>
        /// <param name="b">The second value.</param>
        /// <returns>
        /// <see langword="true" /> if the two values are equals, <see langword="false" /> otherwise.
        /// </returns>
        public bool IsEqual(double? b)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }

            return IsEqual((double)a, (double)b);
        }

        /// <summary>
        /// Compares two nullable double values for equality with a specified precision.
        /// </summary>
        /// <param name="b">The second nullable double value.</param>
        /// <param name="decimalPrecision">The number of decimal places to consider for comparison.</param>
        /// <returns><see langword="true"/> if both values are null or equal up to the specified precision; otherwise, <see langword="false"/>.</returns>
        public bool IsEqual(
            double? b,
            int decimalPrecision)
        {
            if (a is null || b is null)
            {
                return a is null && b is null;
            }

            return ((decimal)a).IsEqual((decimal)b, decimalPrecision);
        }
    }

    /// <param name="value1">The first value to compare.</param>
    extension(double value1)
    {
        /// <summary>
        /// Determines whether two double values are approximately equal within a calculated tolerance.
        /// </summary>
        /// <param name="value2">The second value to compare.</param>
        /// <returns><see langword="true"/> if the values are within a calculated tolerance of each other; otherwise, <see langword="false"/>.</returns>
        public bool AreClose(double value2)
        {
            if (value1.IsEqual(value2))
            {
                return true;
            }

            var num1 = (Math.Abs(value1) + Math.Abs(value2) + 10.0) * DoubleEpsilon / 10;
            var num2 = value1 - value2;
            return -num1 < num2 && num1 > num2;
        }

        /// <summary>
        /// Determines whether two double values differ by at most <paramref name="tolerance"/>.
        /// </summary>
        /// <param name="value2">The second value to compare.</param>
        /// <param name="tolerance">The largest difference still treated as equal, in the values' own unit.</param>
        /// <returns><see langword="true"/> if the values are equal or differ by at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="tolerance"/> is negative or not a number.</exception>
        public bool AreClose(
            double value2,
            double tolerance)
        {
            if (double.IsNaN(tolerance) || tolerance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "The tolerance must be zero or greater.");
            }

            return value1.CompareTo(value2) == 0 ||
                   Math.Abs(value1 - value2) <= tolerance;
        }

        /// <summary>
        /// Determines whether the first value is greater than or approximately equal to the second value.
        /// </summary>
        /// <param name="value2">The second value to compare.</param>
        /// <returns><see langword="true"/> if value1 is greater than value2 or approximately equal; otherwise, <see langword="false"/>.</returns>
        public bool GreaterThanOrClose(double value2)
            => value1 > value2 || AreClose(value1, value2);
    }

    /// <param name="value">The value to check.</param>
    extension(double value)
    {
        /// <summary>
        /// Determines whether the specified double value is approximately zero within a tolerance of <see cref="DoubleEpsilon"/> (1e-9).
        /// </summary>
        /// <returns><see langword="true"/> if the absolute value is at most <see cref="DoubleEpsilon"/>; otherwise, <see langword="false"/>.</returns>
        public bool IsZero()
            => Math.Abs(value) <= DoubleEpsilon;

        /// <summary>
        /// Rounds a double value using currency rounding rules and returns it as an integer.
        /// </summary>
        /// <returns>The rounded value as an integer.</returns>
        public int CurrencyRoundingAsInteger()
            => (int)CurrencyRounding(value, 0);

        /// <summary>
        /// Rounds a double value using the currency decimal digits of the current culture.
        /// </summary>
        /// <returns>The rounded double value.</returns>
        public double CurrencyRounding()
            => CurrencyRounding(value, CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalDigits);

        /// <summary>
        /// Rounds a double value to a specified number of decimal digits using midpoint rounding away from zero.
        /// </summary>
        /// <param name="digits">The number of decimal digits to round to (negative values are treated as 0).</param>
        /// <returns>The rounded double value.</returns>
        public double CurrencyRounding(int digits)
        {
            if (digits < 0)
            {
                digits = 0;
            }

            return Math.Round(value, digits, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Rounds a double value using the currency decimal digits of the current UI culture.
        /// Use this variant when rounding for display in a user interface.
        /// </summary>
        /// <returns>The rounded double value.</returns>
        public double CurrencyRoundingUi()
            => CurrencyRounding(value, CultureInfo.CurrentUICulture.NumberFormat.CurrencyDecimalDigits);

        /// <summary>
        /// Rounds a double value to 2 decimal places.
        /// </summary>
        /// <returns>The value rounded to 2 decimal places.</returns>
        public double RoundOff2()
            => RoundOff(value, 2);

        /// <summary>
        /// Rounds a double value to 10 decimal places.
        /// </summary>
        /// <returns>The value rounded to 10 decimal places.</returns>
        public double RoundOff10()
            => RoundOff(value, 10);

        /// <summary>
        /// Rounds a double value to a specified number of decimal places.
        /// </summary>
        /// <param name="numberOfDecimals">The number of decimal places to round to.</param>
        /// <returns>The rounded double value.</returns>
        public double RoundOff(int numberOfDecimals)
            => Math.Round(value, numberOfDecimals);

        /// <summary>
        /// Counts the number of decimal places in the double value, up to a maximum of 15
        /// (the limit of meaningful precision for a 64-bit floating-point number).
        /// </summary>
        /// <returns>The number of decimal places, capped at 15.</returns>
        public int CountDecimalPoints()
        {
            const int maxPrecision = 15;
            const double tolerance = 1e-9;
            var precision = 0;

            while (precision < maxPrecision)
            {
                var scaled = value * Math.Pow(10, precision);
                if (Math.Abs(scaled - Math.Round(scaled)) <= tolerance)
                {
                    break;
                }

                precision++;
            }

            return precision;
        }
    }

    /// <param name="percent">The percentage value to round.</param>
    extension(double percent)
    {
        /// <summary>
        /// Rounds a percentage value to 2 decimal places.
        /// </summary>
        /// <returns>The percentage value rounded to 2 decimal places.</returns>
        public double RoundOffPercent()
            => RoundOff(percent, 2);
    }
}