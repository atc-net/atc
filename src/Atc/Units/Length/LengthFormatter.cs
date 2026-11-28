namespace Atc.Units.Length;

/// <summary>
/// Formats lengths stored in millimeters for display, for example <c>188,3 mm</c>, <c>3.00 m</c>, <c>7.41 in</c>
/// or <c>9 ft 10 in</c>.
/// </summary>
public static class LengthFormatter
{
    private const int MaxDecimals = 15;

    /// <summary>
    /// Formats a length in a unit with a fixed number of decimals, for example <c>"188.3 mm"</c> (en-US) or
    /// <c>"188,3 mm"</c> (da-DK).
    /// </summary>
    /// <param name="millimeters">The length in millimeters.</param>
    /// <param name="unit">The unit to show the length in.</param>
    /// <param name="decimals">The number of decimals to show, from 0 to 15; trailing zeros are kept (<c>3.00 m</c>).</param>
    /// <param name="provider">The culture to format with; <see langword="null"/> uses the current culture.</param>
    /// <returns>
    /// The value rounded half away from zero, a space and the unit symbol. A value that rounds to zero is shown without a
    /// minus sign. <see cref="double.NaN"/> and infinities are shown with the culture's symbols, for example <c>"NaN mm"</c>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="decimals"/> is outside 0 to 15.</exception>
    public static string Format(
        double millimeters,
        LengthUnitType unit,
        int decimals,
        IFormatProvider? provider = null)
    {
        EnsureDecimals(decimals, nameof(decimals));

        var value = LengthUnitTypeHelper.FromMillimeters(millimeters, unit);
        return FormatNumber(value, decimals, provider) + " " + LengthUnitTypeHelper.GetSymbol(unit);
    }

    /// <summary>
    /// Formats a length as feet and inches, for example <c>"9 ft 10 in"</c> for 3000 mm.
    /// </summary>
    /// <param name="millimeters">The length in millimeters.</param>
    /// <param name="inchDecimals">The number of decimals for the inches, from 0 to 15.</param>
    /// <param name="provider">The culture to format with; <see langword="null"/> uses the current culture.</param>
    /// <returns>
    /// The whole feet and the remaining inches. The total is rounded before it is split, so a value that rounds up to
    /// 12 inches becomes the next foot (<c>"12 ft 0 in"</c>, not <c>"11 ft 12 in"</c>). Non-finite values are formatted
    /// as inches, for example <c>"NaN in"</c>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="inchDecimals"/> is outside 0 to 15.</exception>
    public static string FormatFeetAndInches(
        double millimeters,
        int inchDecimals = 0,
        IFormatProvider? provider = null)
    {
        EnsureDecimals(inchDecimals, nameof(inchDecimals));

        var totalInches = LengthUnitTypeHelper.FromMillimeters(millimeters, LengthUnitType.Inch);
        if (double.IsNaN(totalInches) || double.IsInfinity(totalInches))
        {
            return Format(millimeters, LengthUnitType.Inch, inchDecimals, provider);
        }

        var roundedInches = System.Math.Round(System.Math.Abs(totalInches), inchDecimals, MidpointRounding.AwayFromZero);
        var feet = System.Math.Floor(roundedInches / 12);
        var inches = System.Math.Round(roundedInches - (feet * 12), inchDecimals, MidpointRounding.AwayFromZero);
        var sign = totalInches < 0 && roundedInches > 0
            ? NumberFormatInfo.GetInstance(provider).NegativeSign
            : string.Empty;

        return sign +
               feet.ToString("0", provider) +
               " ft " +
               FormatNumber(inches, inchDecimals, provider) +
               " in";
    }

    private static string FormatNumber(
        double value,
        int decimals,
        IFormatProvider? provider)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(provider);
        }

        var rounded = System.Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        if (rounded.Equals(0d))
        {
            // Avoid "-0.0" for small negative values.
            rounded = 0;
        }

        return rounded.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), provider);
    }

    private static void EnsureDecimals(
        int decimals,
        string paramName)
    {
        if (decimals is < 0 or > MaxDecimals)
        {
            throw new ArgumentOutOfRangeException(paramName, decimals, $"The number of decimals must be between 0 and {MaxDecimals}.");
        }
    }
}