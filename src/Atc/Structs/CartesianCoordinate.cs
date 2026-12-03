namespace Atc.Structs;

/// <summary>
/// Represents an latitude- and longitude-coordinate.
/// </summary>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct CartesianCoordinate(
    double Latitude = 0,
    double Longitude = 0)
{
    /// <summary>
    /// Gets a value indicating whether this instance is default.
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if this instance is default; otherwise, <see langword="false" />.
    /// </value>
    [JsonIgnore]
    public readonly bool IsDefault
        => Latitude.IsEqual(0) && Longitude.IsEqual(0);

    /// <summary>
    /// Determines whether the specified <see cref="CartesianCoordinate"/> is equal to the current instance
    /// using approximate floating-point comparison.
    /// </summary>
    /// <param name="other">The coordinate to compare with the current instance.</param>
    /// <returns>
    /// <see langword="true"/> if the latitude and longitude values are approximately equal; otherwise, <see langword="false"/>.
    /// </returns>
    public readonly bool Equals(CartesianCoordinate other) =>
        Latitude.AreClose(other.Latitude) &&
        Longitude.AreClose(other.Longitude);

    /// <summary>
    /// Determines whether the specified <see cref="CartesianCoordinate"/> is within an absolute tolerance of the
    /// current instance, for example to treat positions a few metres apart as the same place.
    /// </summary>
    /// <remarks>
    /// The tolerance is in degrees: 0.00001 degrees is about 1.1 metres of latitude.
    /// </remarks>
    /// <param name="other">The coordinate to compare with the current instance.</param>
    /// <param name="tolerance">The largest difference in latitude and in longitude still treated as equal, in degrees.</param>
    /// <returns>
    /// <see langword="true"/> if both the latitude and the longitude differ by at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="tolerance"/> is negative or not a number.</exception>
    public readonly bool Equals(
        CartesianCoordinate other,
        double tolerance) =>
        Latitude.AreClose(other.Latitude, tolerance) &&
        Longitude.AreClose(other.Longitude, tolerance);

    /// <summary>
    /// Returns a hash code built from the exact latitude and longitude.
    /// </summary>
    /// <remarks>
    /// <see cref="Equals(CartesianCoordinate)"/> treats values within a tiny tolerance as equal, and no hash code can
    /// follow a tolerance exactly: two coordinates that are equal without being identical can get different hash codes.
    /// Round the values before using coordinates as dictionary keys or in a hash set.
    /// </remarks>
    /// <returns>A hash code for the coordinate.</returns>
    public override readonly int GetHashCode()
        => HashCode.Combine(Latitude, Longitude);

    /// <inheritdoc />
    public override readonly string ToString()
        => $"{nameof(Latitude)}: {Latitude}, {nameof(Longitude)}: {Longitude}";

    /// <summary>
    /// Returns a short string representation of the coordinate in the format "latitude, longitude".
    /// </summary>
    /// <returns>A comma-separated string containing the latitude and longitude values.</returns>
    public readonly string ToStringShort()
        => $"{Latitude}, {Longitude}";
}