// ReSharper disable once CheckNamespace
namespace Atc.Units.Length;

/// <summary>
/// The system of measurement a user or a document works in.
/// </summary>
public enum MeasurementSystemType
{
    /// <summary>
    /// The metric system: millimeters, centimeters, meters and kilometers.
    /// </summary>
    Metric,

    /// <summary>
    /// The imperial (and US customary) system: inches, feet, yards and miles.
    /// </summary>
    Imperial,
}