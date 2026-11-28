// ReSharper disable once CheckNamespace
namespace Atc.Units.Length;

/// <summary>
/// A unit of length, metric or imperial. Use <see cref="LengthUnitTypeHelper"/> for symbols and conversions.
/// </summary>
public enum LengthUnitType
{
    /// <summary>
    /// Millimeter (mm), 0.001 m.
    /// </summary>
    Millimeter,

    /// <summary>
    /// Centimeter (cm), 10 mm.
    /// </summary>
    Centimeter,

    /// <summary>
    /// Meter (m), 1000 mm.
    /// </summary>
    Meter,

    /// <summary>
    /// Kilometer (km), 1 000 000 mm.
    /// </summary>
    Kilometer,

    /// <summary>
    /// Inch (in), exactly 25.4 mm.
    /// </summary>
    Inch,

    /// <summary>
    /// Foot (ft), 12 inches, exactly 304.8 mm.
    /// </summary>
    Foot,

    /// <summary>
    /// Yard (yd), 3 feet, exactly 914.4 mm.
    /// </summary>
    Yard,

    /// <summary>
    /// Mile (mi), 1760 yards, exactly 1 609 344 mm.
    /// </summary>
    Mile,
}