namespace Atc.Units.Length;

/// <summary>
/// Finds the <see cref="MeasurementSystemType"/> a culture or region uses.
/// </summary>
public static class MeasurementSystemTypeHelper
{
    /// <summary>
    /// Returns the measurement system used in the region of a culture.
    /// </summary>
    /// <param name="culture">The culture, for example da-DK or en-US. A neutral culture (en) uses its default region (en-US).</param>
    /// <returns>
    /// <see cref="MeasurementSystemType.Metric"/> or <see cref="MeasurementSystemType.Imperial"/>; metric for the invariant
    /// culture and for cultures without a known region.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="culture"/> is <see langword="null"/>.</exception>
    public static MeasurementSystemType FromCulture(CultureInfo culture)
    {
        if (culture is null)
        {
            throw new ArgumentNullException(nameof(culture));
        }

        if (string.IsNullOrEmpty(culture.Name))
        {
            return MeasurementSystemType.Metric;
        }

        try
        {
            var specificCulture = culture.IsNeutralCulture
                ? CultureInfo.CreateSpecificCulture(culture.Name)
                : culture;

            return FromRegion(new RegionInfo(specificCulture.Name));
        }
        catch (ArgumentException)
        {
            return MeasurementSystemType.Metric;
        }
    }

    /// <summary>
    /// Returns the measurement system used in a region.
    /// </summary>
    /// <param name="region">The region, for example DK or US.</param>
    /// <returns><see cref="MeasurementSystemType.Metric"/> when <see cref="RegionInfo.IsMetric"/> is true; otherwise <see cref="MeasurementSystemType.Imperial"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is <see langword="null"/>.</exception>
    public static MeasurementSystemType FromRegion(RegionInfo region)
    {
        if (region is null)
        {
            throw new ArgumentNullException(nameof(region));
        }

        return region.IsMetric
            ? MeasurementSystemType.Metric
            : MeasurementSystemType.Imperial;
    }
}