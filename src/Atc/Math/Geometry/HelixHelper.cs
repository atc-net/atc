namespace Atc.Math.Geometry;

/// <summary>
/// Calculates points, lengths and gradients on a helix (a spiral that rises at a constant rate around a vertical axis),
/// for example a spiral ramp or a track that climbs between levels.
/// </summary>
/// <remarks>
/// Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise seen from +z).
/// </remarks>
public static class HelixHelper
{
    /// <summary>
    /// Returns the length of one full turn of the helix, measured along the helix.
    /// </summary>
    /// <param name="radius">The radius of the helix.</param>
    /// <param name="risePerTurn">The height gained per full turn (the pitch).</param>
    /// <returns>√((2πr)² + rise²).</returns>
    public static double LengthPerTurn(
        double radius,
        double risePerTurn)
    {
        var circumference = CircleHelper.Circumference(radius);
        return System.Math.Sqrt((circumference * circumference) + (risePerTurn * risePerTurn));
    }

    /// <summary>
    /// Returns the gradient of the helix in percent: the rise per turn over the horizontal distance per turn.
    /// </summary>
    /// <param name="radius">The radius of the helix; must not be zero.</param>
    /// <param name="risePerTurn">The height gained per full turn (the pitch).</param>
    /// <returns>100 * risePerTurn / (2πr).</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is zero or <see cref="double.NaN"/>.</exception>
    public static double GradientPercent(
        double radius,
        double risePerTurn)
        => SlopeHelper.RiseOverRunToPercent(risePerTurn, CircleHelper.Circumference(radius));

    /// <summary>
    /// Returns the point reached after following the helix for a distance.
    /// </summary>
    /// <param name="center">The point on the helix axis at the height where the helix starts.</param>
    /// <param name="radius">The radius of the helix; must be greater than 0.</param>
    /// <param name="risePerTurn">The height gained per full turn (the pitch); negative descends.</param>
    /// <param name="startDegrees">The angle, seen from the axis, at which the helix starts.</param>
    /// <param name="distance">The distance along the helix from the start.</param>
    /// <param name="counterClockwise"><see langword="true"/> to turn counter-clockwise seen from +z; <see langword="false"/> to turn clockwise.</param>
    /// <returns>The point on the helix.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is not a positive, finite number.</exception>
    public static Point3D PointAt(
        Point3D center,
        double radius,
        double risePerTurn,
        double startDegrees,
        double distance,
        bool counterClockwise)
    {
        if (!(radius > 0) || double.IsInfinity(radius))
        {
            throw new ArgumentOutOfRangeException(nameof(radius), radius, "The radius must be a positive, finite number.");
        }

        var turns = distance / LengthPerTurn(radius, risePerTurn);
        var angle = startDegrees + ((counterClockwise ? 360 : -360) * turns);
        var point = CoordinateSystem.CartesianHelper.PointFromHeading(center.ToPoint2D(), angle, radius);
        return new Point3D(point.X, point.Y, center.Z + (risePerTurn * turns));
    }
}