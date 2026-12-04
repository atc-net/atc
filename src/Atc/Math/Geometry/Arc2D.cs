namespace Atc.Math.Geometry;

/// <summary>
/// Represents a circular arc in 2-D space. Angles use the mathematical convention
/// (0 degrees along +x, increasing counter-clockwise).
/// </summary>
/// <param name="Center">The center of the circle.</param>
/// <param name="Radius">The radius of the circle; expected to be greater than 0.</param>
/// <param name="StartDegrees">The angle, seen from <paramref name="Center"/>, at which the arc starts.</param>
/// <param name="SweepDegrees">
/// The signed central angle of the arc: positive runs counter-clockwise (turns left),
/// negative runs clockwise (turns right).
/// </param>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct Arc2D(
    Point2D Center,
    double Radius,
    double StartDegrees,
    double SweepDegrees)
{
    private const double AngleTolerance = 1e-9;

    /// <summary>
    /// Gets the first point of the arc.
    /// </summary>
    public readonly Point2D StartPoint
        => PointAtAngle(StartDegrees);

    /// <summary>
    /// Gets the last point of the arc.
    /// </summary>
    public readonly Point2D EndPoint
        => PointAtAngle(StartDegrees + SweepDegrees);

    /// <summary>
    /// Gets the length of the arc.
    /// </summary>
    public readonly double Length
        => System.Math.Abs(MathHelper.DegreesToRadians(SweepDegrees)) * Radius;

    /// <summary>
    /// Gets the direction of travel at <see cref="StartPoint"/>, in degrees in the range [0, 360).
    /// </summary>
    public readonly double StartHeadingDegrees
        => TangentHeading(StartDegrees);

    /// <summary>
    /// Gets the direction of travel at <see cref="EndPoint"/>, in degrees in the range [0, 360).
    /// </summary>
    public readonly double EndHeadingDegrees
        => TangentHeading(StartDegrees + SweepDegrees);

    /// <summary>
    /// Gets the smallest axis-aligned box that contains the arc (not the whole circle).
    /// </summary>
    public readonly BoundingBox2D Bounds
    {
        get
        {
            var box = BoundingBox2D.Of(StartPoint, EndPoint);

            for (var angle = 0; angle < 360; angle += 90)
            {
                if (ContainsAngle(angle))
                {
                    box = box.Include(PointAtAngle(angle));
                }
            }

            return box;
        }
    }

    /// <summary>
    /// Creates the arc that starts at a point with a heading and turns left or right, which is how a path is usually built
    /// piece by piece.
    /// </summary>
    /// <param name="start">The start point of the arc.</param>
    /// <param name="headingDegrees">The direction of travel at the start point, in degrees.</param>
    /// <param name="radius">The radius of the arc; must be greater than 0.</param>
    /// <param name="sweepDegrees">The central angle to follow, in degrees.</param>
    /// <param name="turnLeft"><see langword="true"/> to turn left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The arc, with a positive <see cref="SweepDegrees"/> when turning left and a negative one when turning right.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is not a positive, finite number.</exception>
    public static Arc2D FromStartHeading(
        Point2D start,
        double headingDegrees,
        double radius,
        double sweepDegrees,
        bool turnLeft)
    {
        var center = CircleHelper.ArcCenter(start, headingDegrees, radius, turnLeft);
        return new Arc2D(
            center,
            radius,
            CoordinateSystem.CartesianHelper.HeadingDegrees(center, start),
            turnLeft ? sweepDegrees : -sweepDegrees);
    }

    /// <summary>
    /// Returns the point at a fraction of the way along the arc.
    /// </summary>
    /// <param name="fraction">0 returns <see cref="StartPoint"/>, 1 returns <see cref="EndPoint"/>.</param>
    /// <returns>The point on the arc.</returns>
    public readonly Point2D PointAt(double fraction)
        => PointAtAngle(StartDegrees + (SweepDegrees * fraction));

    /// <summary>
    /// Determines whether a direction, seen from <see cref="Center"/>, falls within the arc's sweep.
    /// </summary>
    /// <param name="degrees">The angle to test, in degrees; any value, it is wrapped first.</param>
    /// <returns><see langword="true"/> if the angle lies on the arc, ends included; otherwise, <see langword="false"/>.</returns>
    public readonly bool ContainsAngle(double degrees)
    {
        if (System.Math.Abs(SweepDegrees) >= 360)
        {
            return true;
        }

        var relative = SweepDegrees >= 0
            ? MathHelper.EnsureDegreesAreBetween0And360(degrees - StartDegrees)
            : MathHelper.EnsureDegreesAreBetween0And360(StartDegrees - degrees);

        var sweep = System.Math.Abs(SweepDegrees);
        return relative <= sweep + AngleTolerance || 360 - relative <= AngleTolerance;
    }

    /// <summary>
    /// Returns the point on the arc that is closest to the specified point.
    /// </summary>
    /// <param name="point">The point to project onto the arc.</param>
    /// <returns>The closest point on the arc; <see cref="StartPoint"/> when <paramref name="point"/> is the center.</returns>
    public readonly Point2D ClosestPoint(Point2D point)
    {
        if ((point - Center).LengthSquared <= 0)
        {
            return StartPoint;
        }

        var angle = CoordinateSystem.CartesianHelper.HeadingDegrees(Center, point);
        if (ContainsAngle(angle))
        {
            return PointAtAngle(angle);
        }

        var start = StartPoint;
        var end = EndPoint;
        return point.DistanceTo(start) <= point.DistanceTo(end)
            ? start
            : end;
    }

    /// <summary>
    /// Returns the shortest distance from the specified point to the arc.
    /// </summary>
    /// <param name="point">The point to measure from.</param>
    /// <returns>The distance to the closest point on the arc.</returns>
    public readonly double DistanceTo(Point2D point)
        => point.DistanceTo(ClosestPoint(point));

    /// <summary>
    /// Returns the same arc running the other way.
    /// </summary>
    /// <returns>An arc that starts at <see cref="EndPoint"/> and ends at <see cref="StartPoint"/>.</returns>
    public readonly Arc2D Reverse()
        => new(Center, Radius, StartDegrees + SweepDegrees, -SweepDegrees);

    private readonly Point2D PointAtAngle(double degrees)
        => CoordinateSystem.CartesianHelper.PointFromHeading(Center, degrees, Radius);

    private readonly double TangentHeading(double angleDegrees)
        => MathHelper.EnsureDegreesAreBetween0And360(angleDegrees + (SweepDegrees >= 0 ? 90 : -90));
}