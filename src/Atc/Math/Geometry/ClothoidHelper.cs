namespace Atc.Math.Geometry;

/// <summary>
/// Calculates points and headings on a clothoid (Euler spiral), the transition curve ("easement") used between a straight
/// and a circular curve in roads and railways: its curvature grows linearly from 0 at the start to 1 / endRadius at the end.
/// </summary>
/// <remarks>
/// Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise).
/// </remarks>
public static class ClothoidHelper
{
    /// <summary>
    /// Returns the heading at a distance along the transition curve.
    /// </summary>
    /// <param name="headingDegrees">The heading at the start (where the curve is straight), in degrees.</param>
    /// <param name="length">The total length of the transition curve; must be greater than 0.</param>
    /// <param name="endRadius">The radius reached at the end of the transition curve; must be greater than 0.</param>
    /// <param name="distance">The distance along the curve from the start, between 0 and <paramref name="length"/>.</param>
    /// <param name="turnLeft"><see langword="true"/> if the curve turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The heading in the range [0, 360): the start heading turned by distance² / (2 * endRadius * length) radians.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is outside the range described above.</exception>
    public static double HeadingAt(
        double headingDegrees,
        double length,
        double endRadius,
        double distance,
        bool turnLeft)
    {
        EnsureArguments(length, endRadius, distance);
        var turn = MathHelper.RadiansToDegrees(TurnRadians(distance, length, endRadius));
        return MathHelper.EnsureDegreesAreBetween0And360(headingDegrees + (turnLeft ? turn : -turn));
    }

    /// <summary>
    /// Returns the point at a distance along the transition curve.
    /// </summary>
    /// <param name="start">The start point (where the curve is straight).</param>
    /// <param name="headingDegrees">The heading at the start, in degrees.</param>
    /// <param name="length">The total length of the transition curve; must be greater than 0.</param>
    /// <param name="endRadius">The radius reached at the end of the transition curve; must be greater than 0.</param>
    /// <param name="distance">The distance along the curve from the start, between 0 and <paramref name="length"/>.</param>
    /// <param name="turnLeft"><see langword="true"/> if the curve turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The point on the curve, computed by numerical integration (accurate to well below 1e-6 of the length).</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an argument is outside the range described above.</exception>
    public static Point2D PointAt(
        Point2D start,
        double headingDegrees,
        double length,
        double endRadius,
        double distance,
        bool turnLeft)
    {
        EnsureArguments(length, endRadius, distance);

        var maxTurn = TurnRadians(distance, length, endRadius);
        var intervals = 2 * (int)System.Math.Ceiling(System.Math.Max(64, maxTurn * 256));
        var step = distance / intervals;

        double x = 0;
        double y = 0;

        for (var i = 0; i <= intervals; i++)
        {
            var weight = i == 0 || i == intervals ? 1 : (i % 2 == 1 ? 4 : 2);
            var turn = TurnRadians(i * step, length, endRadius);
            x += weight * System.Math.Cos(turn);
            y += weight * System.Math.Sin(turn);
        }

        var local = new Point2D(x * step / 3, (turnLeft ? y : -y) * step / 3);
        return start + local.Rotate(headingDegrees);
    }

    private static double TurnRadians(
        double distance,
        double length,
        double endRadius)
        => distance * distance / (2 * endRadius * length);

    private static void EnsureArguments(
        double length,
        double endRadius,
        double distance)
    {
        if (!(length > 0) || double.IsInfinity(length))
        {
            throw new ArgumentOutOfRangeException(nameof(length), length, "The length must be a positive, finite number.");
        }

        if (!(endRadius > 0) || double.IsInfinity(endRadius))
        {
            throw new ArgumentOutOfRangeException(nameof(endRadius), endRadius, "The end radius must be a positive, finite number.");
        }

        if (!(distance >= 0 && distance <= length))
        {
            throw new ArgumentOutOfRangeException(nameof(distance), distance, "The distance must be between 0 and the length.");
        }
    }
}