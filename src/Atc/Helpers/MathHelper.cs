// ReSharper disable InvertIf
namespace Atc.Helpers;

/// <summary>
/// The MathHelper module contains procedures used to preform math operations.
/// </summary>
public static class MathHelper
{
    /// <summary>Percentages as integer.</summary>
    /// <param name="totalValue">The total value.</param>
    /// <param name="value">The value.</param>
    /// <returns>The calculated percentage.</returns>
    /// <code><![CDATA[int value = MathUtil.PercentageAsInteger(totalValue, value);]]></code>
    /// <example><![CDATA[
    /// double totalValue = 100;
    /// double value = 10;
    /// int procentage = MathUtil.PercentageAsInteger(totalValue, value);
    /// ]]></example>
    public static int PercentageAsInteger(
        double totalValue,
        double value)
        => (int)Percentage(totalValue, value, 0);

    /// <summary>Percentages the specified total value.</summary>
    /// <param name="totalValue">The total value.</param>
    /// <param name="value">The value.</param>
    /// <param name="digits">The digits.</param>
    /// <param name="limit0To100">If set, the calculated percentage will be round up/down to min 0 or max 100.</param>
    /// <returns>The calculated percentage.</returns>
    /// <code><![CDATA[double value = MathUtil.Percentage(totalValue, value);]]></code>
    /// <example><![CDATA[
    /// double totalValue = 100;
    /// double value = 10;
    /// double procentage = MathUtil.Percentage(totalValue, value);
    /// ]]></example>
    public static double Percentage(
        double totalValue,
        double value,
        int digits = 2,
        bool limit0To100 = false)
    {
        if (digits < 0)
        {
            digits = 0;
        }

        if (value.Equals(0) || totalValue.Equals(0))
        {
            return 0;
        }

        var p = System.Math.Round(value / totalValue * 100, digits, MidpointRounding.AwayFromZero);

        if (limit0To100)
        {
            switch (p)
            {
                case > 100:
                    return 100;
                case < 0:
                    return 0;
            }
        }

        return p;
    }

    /// <summary>
    /// Celsius to fahrenheit.
    /// </summary>
    /// <param name="celsius">The celsius.</param>
    public static double CelsiusToFahrenheit(double celsius)
        => (celsius * 9 / 5) + 32;

    /// <summary>
    /// Fahrenheit to celsius.
    /// </summary>
    /// <param name="fahrenheit">The fahrenheit.</param>
    public static double FahrenheitToCelsius(double fahrenheit)
        => (fahrenheit - 32) * 5 / 9;

    /// <summary>
    /// This function converts degrees to radians.
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    public static double DegreesToRadians(double degrees)
        => System.Math.PI / 180 * degrees;

    /// <summary>
    /// This function converts radians to degrees.
    /// </summary>
    /// <param name="radians">An angle, measured in radians.</param>
    public static double RadiansToDegrees(double radians)
        => 180 / System.Math.PI * radians;

    /// <summary>
    /// Returns the specified angle as the same angle with a value in the range [0, 360).
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    /// <returns>
    /// The equivalent angle in the range [0, 360), computed in constant time for any finite value;
    /// <see cref="double.NaN"/> if <paramref name="degrees"/> is <see cref="double.NaN"/> or infinite.
    /// </returns>
    public static double EnsureDegreesAreBetween0And360(double degrees)
    {
        var result = degrees % 360;
        if (result < 0)
        {
            result += 360;
        }

        // A tiny negative remainder plus 360 can round up to 360, and -0.0 should be returned as 0.
        if (result >= 360 || result.Equals(0))
        {
            return 0;
        }

        return result;
    }

    /// <summary>
    /// Returns the 2 specified angles as the same 2 angles with values in the range [0, 360).
    /// </summary>
    /// <param name="degrees">2 angles, measured in degrees.</param>
    /// <returns>The angles in the range [0, 360); an axis that is <see cref="double.NaN"/> or infinite becomes <see cref="double.NaN"/>.</returns>
    public static Point2D EnsureDegreesAreBetween0And360(Point2D degrees)
        => new(
            EnsureDegreesAreBetween0And360(degrees.X),
            EnsureDegreesAreBetween0And360(degrees.Y));

    /// <summary>
    /// Returns the 3 specified angles as the same 3 angles with values in the range [0, 360).
    /// </summary>
    /// <param name="degrees">3 angles, measured in degrees.</param>
    /// <returns>The angles in the range [0, 360); an axis that is <see cref="double.NaN"/> or infinite becomes <see cref="double.NaN"/>.</returns>
    public static Point3D EnsureDegreesAreBetween0And360(Point3D degrees)
        => new(
            EnsureDegreesAreBetween0And360(degrees.X),
            EnsureDegreesAreBetween0And360(degrees.Y),
            EnsureDegreesAreBetween0And360(degrees.Z));

    /// <summary>
    /// Returns the sine of the specified angle.
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    public static double Sin(double degrees)
        => System.Math.Sin(DegreesToRadians(degrees));

    /// <summary>
    /// Returns the cosine of the specified angle.
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    public static double Cos(double degrees)
        => System.Math.Cos(DegreesToRadians(degrees));

    /// <summary>
    /// Returns the tangent of the specified angle.
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    public static double Tan(double degrees)
        => System.Math.Tan(DegreesToRadians(degrees));

    /// <summary>
    /// Returns the angle whose sine is the specified number.
    /// </summary>
    /// <param name="value">A number representing a sine, where -1 ≤d≤ 1.</param>
    public static double Asin(double value)
        => RadiansToDegrees(System.Math.Asin(value));

    /// <summary>
    /// Returns the angle whose cosine is the specified number.
    /// </summary>
    /// <param name="value">A number representing a cosine, where -1 ≤d≤ 1.</param>
    public static double Acos(double value)
        => RadiansToDegrees(System.Math.Acos(value));

    /// <summary>
    /// Returns the angle whose tangent is the specified number.
    /// </summary>
    /// <param name="value">A number representing a tangent.</param>
    public static double Atan(double value)
        => RadiansToDegrees(System.Math.Atan(value));

    /// <summary>
    /// Min the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static int Min(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(int.MaxValue).Min();
    }

    /// <summary>
    /// Min the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static int Min(List<int> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(int.MaxValue).Min();
    }

    /// <summary>
    /// Min the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static double Min(double[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(double.MaxValue).Min();
    }

    /// <summary>
    /// Min the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static double Min(List<double> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(double.MaxValue).Min();
    }

    /// <summary>
    /// Maxes the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static int Max(int[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(int.MinValue).Max();
    }

    /// <summary>
    /// Maxes the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static int Max(List<int> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(int.MinValue).Max();
    }

    /// <summary>
    /// Maxes the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static double Max(double[] values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(double.MinValue).Max();
    }

    /// <summary>
    /// Maxes the specified values.
    /// </summary>
    /// <param name="values">The values.</param>
    public static double Max(List<double> values)
    {
        if (values is null)
        {
            throw new ArgumentNullException(nameof(values));
        }

        return values.DefaultIfEmpty(double.MinValue).Max();
    }

    /// <summary>
    /// Determines whether [is equal to zero] [the specified value].
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>
    ///   <see langword="true" /> if [is equal to zero] [the specified value]; otherwise, <see langword="false" />.
    /// </returns>
    public static bool IsEqualToZero(double value)
        => System.Math.Abs(value) <= DoubleExtensions.DoubleEpsilon;

    /// <summary>
    /// Determines whether the specified value1 is equals.
    /// </summary>
    /// <param name="value1">The value1.</param>
    /// <param name="value2">The value2.</param>
    /// <returns>
    ///   <see langword="true" /> if the specified value1 is equals; otherwise, <see langword="false" />.
    /// </returns>
    public static bool IsEquals(
        double value1,
        double value2)
        => value1.IsEqual(value2);

    /// <summary>
    /// Determines whether two values are equal within the specified tolerance.
    /// </summary>
    /// <param name="value1">The first value.</param>
    /// <param name="value2">The second value.</param>
    /// <param name="tolerance">The largest allowed absolute difference.</param>
    /// <returns>
    /// <see langword="true"/> if the values differ by at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>
    /// (also when either value is <see cref="double.NaN"/>).
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static bool IsEquals(
        double value1,
        double value2,
        double tolerance)
    {
        EnsureTolerance(tolerance, nameof(tolerance));
        return System.Math.Abs(value1 - value2) <= tolerance;
    }

    /// <summary>
    /// Truncates to maximum precision.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="decimalPrecision">The decimal precision.</param>
    public static double TruncateToMaxPrecision(
        double value,
        int decimalPrecision)
    {
        var str = value.ToString(GlobalizationConstants.EnglishCultureInfo);
        if (!str.Contains('.', StringComparison.Ordinal))
        {
            return value;
        }

        var sa = str.Split('.');
        if (sa[1].Length <= 8)
        {
            return value;
        }

        var decimals = sa[1].Substring(0, System.Math.Min(decimalPrecision, sa[1].Length));
        return double.Parse($"{sa[0]}.{decimals}", GlobalizationConstants.EnglishCultureInfo);
    }

    /// <summary>
    /// Returns the specified angle as the same angle in the range [0, 360), and snaps a result that lies
    /// within <paramref name="snapTolerance"/> below 360 to 0.
    /// </summary>
    /// <param name="degrees">An angle, measured in degrees.</param>
    /// <param name="snapTolerance">
    /// How close to 360 (in degrees) a result may be and still be returned as 0, for example 1e-9 to turn
    /// 359.9999999999 into 0. Use 0 to disable snapping.
    /// </param>
    /// <returns>
    /// The equivalent angle in the range [0, 360); <see cref="double.NaN"/> if <paramref name="degrees"/> is
    /// <see cref="double.NaN"/> or infinite.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="snapTolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static double NormalizeDegrees(
        double degrees,
        double snapTolerance = 0)
    {
        EnsureTolerance(snapTolerance, nameof(snapTolerance));

        var result = EnsureDegreesAreBetween0And360(degrees);
        return 360 - result <= snapTolerance
            ? 0
            : result;
    }

    /// <summary>
    /// Returns the signed turn from one heading to another, taking the shortest way round.
    /// </summary>
    /// <param name="fromDegrees">The heading to turn from, in degrees.</param>
    /// <param name="toDegrees">The heading to turn to, in degrees.</param>
    /// <returns>
    /// The difference in the range (-180, 180]: positive for a counter-clockwise turn, negative for a clockwise turn.
    /// <see cref="double.NaN"/> if either heading is <see cref="double.NaN"/> or infinite.
    /// </returns>
    public static double DegreesDifference(
        double fromDegrees,
        double toDegrees)
    {
        var difference = EnsureDegreesAreBetween0And360(toDegrees - fromDegrees);
        return difference > 180
            ? difference - 360
            : difference;
    }

    /// <summary>
    /// Determines whether two headings point the same way within a tolerance, taking the wrap at 0/360 into account
    /// (359.9 and 0.1 are 0.2 degrees apart).
    /// </summary>
    /// <param name="degrees1">The first heading, in degrees.</param>
    /// <param name="degrees2">The second heading, in degrees.</param>
    /// <param name="tolerance">The largest allowed difference, in degrees.</param>
    /// <returns><see langword="true"/> if the headings differ by at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static bool AreDegreesEqual(
        double degrees1,
        double degrees2,
        double tolerance)
    {
        EnsureTolerance(tolerance, nameof(tolerance));
        return System.Math.Abs(DegreesDifference(degrees1, degrees2)) <= tolerance;
    }

    /// <summary>
    /// Returns the angle of the vector (<paramref name="x"/>, <paramref name="y"/>) in degrees, using the
    /// mathematical convention: 0 degrees along +x, increasing counter-clockwise.
    /// </summary>
    /// <param name="y">The y component of the vector.</param>
    /// <param name="x">The x component of the vector.</param>
    /// <returns>The angle in the range [0, 360); 0 for the zero vector.</returns>
    public static double Atan2Degrees(
        double y,
        double x)
        => EnsureDegreesAreBetween0And360(RadiansToDegrees(System.Math.Atan2(y, x)));

    /// <summary>
    /// Rounds a value to the nearest multiple of <paramref name="step"/> (midpoints round away from zero).
    /// </summary>
    /// <param name="value">The value to snap.</param>
    /// <param name="step">The grid size; must be greater than 0.</param>
    /// <returns>The nearest multiple of <paramref name="step"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="step"/> is not a positive, finite number.</exception>
    public static double SnapToGrid(
        double value,
        double step)
    {
        if (!(step > 0) || double.IsInfinity(step))
        {
            throw new ArgumentOutOfRangeException(nameof(step), step, "The step must be a positive, finite number.");
        }

        return System.Math.Round(value / step, MidpointRounding.AwayFromZero) * step;
    }

    private static void EnsureTolerance(
        double tolerance,
        string paramName)
    {
        if (!(tolerance >= 0))
        {
            throw new ArgumentOutOfRangeException(paramName, tolerance, "The tolerance must be zero or positive.");
        }
    }
}