namespace Atc.Units.Length;

/// <summary>
/// Symbols and exact conversions for <see cref="LengthUnitType"/>. Lengths are converted through millimeters,
/// using the exact international definitions (1 in = 25.4 mm).
/// </summary>
public static class LengthUnitTypeHelper
{
    /// <summary>
    /// Returns the symbol for a unit of length.
    /// </summary>
    /// <param name="unit">The unit.</param>
    /// <returns>The symbol: <c>mm</c>, <c>cm</c>, <c>m</c>, <c>km</c>, <c>in</c>, <c>ft</c>, <c>yd</c> or <c>mi</c>.</returns>
    /// <exception cref="SwitchCaseDefaultException">Thrown when <paramref name="unit"/> is not a defined value.</exception>
    public static string GetSymbol(LengthUnitType unit)
        => unit switch
        {
            LengthUnitType.Millimeter => "mm",
            LengthUnitType.Centimeter => "cm",
            LengthUnitType.Meter => "m",
            LengthUnitType.Kilometer => "km",
            LengthUnitType.Inch => "in",
            LengthUnitType.Foot => "ft",
            LengthUnitType.Yard => "yd",
            LengthUnitType.Mile => "mi",
            _ => throw new SwitchCaseDefaultException(unit),
        };

    /// <summary>
    /// Returns the measurement system a unit of length belongs to.
    /// </summary>
    /// <param name="unit">The unit.</param>
    /// <returns><see cref="MeasurementSystemType.Metric"/> for mm, cm, m and km; otherwise <see cref="MeasurementSystemType.Imperial"/>.</returns>
    /// <exception cref="SwitchCaseDefaultException">Thrown when <paramref name="unit"/> is not a defined value.</exception>
    public static MeasurementSystemType GetMeasurementSystem(
        LengthUnitType unit)
        => unit switch
        {
            LengthUnitType.Millimeter or
            LengthUnitType.Centimeter or
            LengthUnitType.Meter or
            LengthUnitType.Kilometer => MeasurementSystemType.Metric,
            LengthUnitType.Inch or
            LengthUnitType.Foot or
            LengthUnitType.Yard or
            LengthUnitType.Mile => MeasurementSystemType.Imperial,
            _ => throw new SwitchCaseDefaultException(unit),
        };

    /// <summary>
    /// Converts a length in a unit to millimeters.
    /// </summary>
    /// <param name="value">The length, in <paramref name="unit"/>.</param>
    /// <param name="unit">The unit of <paramref name="value"/>.</param>
    /// <returns>The length in millimeters.</returns>
    /// <exception cref="SwitchCaseDefaultException">Thrown when <paramref name="unit"/> is not a defined value.</exception>
    public static double ToMillimeters(
        double value,
        LengthUnitType unit)
        => value * GetMillimetersPerUnit(unit);

    /// <summary>
    /// Converts a length in millimeters to a unit.
    /// </summary>
    /// <param name="millimeters">The length in millimeters.</param>
    /// <param name="unit">The unit to convert to.</param>
    /// <returns>The length in <paramref name="unit"/>.</returns>
    /// <exception cref="SwitchCaseDefaultException">Thrown when <paramref name="unit"/> is not a defined value.</exception>
    public static double FromMillimeters(
        double millimeters,
        LengthUnitType unit)
        => millimeters / GetMillimetersPerUnit(unit);

    /// <summary>
    /// Converts a length from one unit to another.
    /// </summary>
    /// <param name="value">The length, in <paramref name="fromUnit"/>.</param>
    /// <param name="fromUnit">The unit of <paramref name="value"/>.</param>
    /// <param name="toUnit">The unit to convert to.</param>
    /// <returns>The length in <paramref name="toUnit"/>.</returns>
    /// <exception cref="SwitchCaseDefaultException">Thrown when a unit is not a defined value.</exception>
    public static double Convert(
        double value,
        LengthUnitType fromUnit,
        LengthUnitType toUnit)
        => FromMillimeters(ToMillimeters(value, fromUnit), toUnit);

    private static double GetMillimetersPerUnit(LengthUnitType unit)
        => unit switch
        {
            LengthUnitType.Millimeter => 1,
            LengthUnitType.Centimeter => 10,
            LengthUnitType.Meter => 1_000,
            LengthUnitType.Kilometer => 1_000_000,
            LengthUnitType.Inch => 25.4,
            LengthUnitType.Foot => 304.8,
            LengthUnitType.Yard => 914.4,
            LengthUnitType.Mile => 1_609_344,
            _ => throw new SwitchCaseDefaultException(unit),
        };
}