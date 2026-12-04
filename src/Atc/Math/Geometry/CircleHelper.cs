namespace Atc.Math.Geometry;

/// <summary>
/// Provides utility methods for performing geometric calculations on circles.
/// </summary>
public static class CircleHelper
{
    /// <summary>
    /// The largest number of steps <see cref="ArcPoints"/> creates, which guards against huge sweeps or tiny step angles.
    /// </summary>
    public const int MaxArcPointSteps = 1_000_000;

    /// <summary>
    /// Calculates the area of a circle given its radius.
    /// </summary>
    /// <param name="radius">The radius of the circle.</param>
    /// <returns>The area of the circle (π * r²).</returns>
    public static double Area(double radius)
        => System.Math.PI * radius * radius;

    /// <summary>
    /// Calculates the circumference of a circle given its radius.
    /// </summary>
    /// <param name="radius">The radius of the circle.</param>
    /// <returns>The circumference of the circle (2πr).</returns>
    public static double Circumference(double radius)
        => 2 * radius * System.Math.PI;

    /// <summary>
    /// Calculates the arc length of a circular arc given the radius and central angle.
    /// </summary>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="angle">The central angle in degrees.</param>
    /// <returns>The length of the arc.</returns>
    public static double ArcLength(
        double radius,
        double angle)
        => Circumference(radius) / 360 * angle;

    /// <summary>
    /// Calculates the chord length of a circular arc given the radius and central angle.
    /// </summary>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="angle">The central angle in degrees.</param>
    /// <returns>The straight-line distance between the endpoints of the arc.</returns>
    public static double ChordLength(
        double radius,
        double angle)
        => 2 * radius * System.Math.Sin(MathHelper.DegreesToRadians(angle) / 2);

    /// <summary>
    /// Calculates the sagitta (the arc height): the distance from the middle of the chord to the middle of the arc.
    /// </summary>
    /// <param name="radius">The radius of the circle.</param>
    /// <param name="sweepDegrees">The central angle of the arc, in degrees.</param>
    /// <returns>The sagitta, r * (1 - cos(sweep / 2)).</returns>
    public static double Sagitta(
        double radius,
        double sweepDegrees)
        => radius * (1 - System.Math.Cos(MathHelper.DegreesToRadians(sweepDegrees) / 2));

    /// <summary>
    /// Returns the center of the circle for an arc that starts at a point with a heading
    /// (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
    /// </summary>
    /// <param name="start">The start point of the arc.</param>
    /// <param name="headingDegrees">The heading at the start point, in degrees.</param>
    /// <param name="radius">The radius of the arc; must be greater than 0.</param>
    /// <param name="turnLeft"><see langword="true"/> if the arc turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The center point, at <paramref name="radius"/> from <paramref name="start"/>, perpendicular to the heading.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is not a positive, finite number.</exception>
    public static Point2D ArcCenter(
        Point2D start,
        double headingDegrees,
        double radius,
        bool turnLeft)
    {
        EnsureRadius(radius);
        return CoordinateSystem.CartesianHelper.PointFromHeading(start, headingDegrees + (turnLeft ? 90 : -90), radius);
    }

    /// <summary>
    /// Returns the point reached after following an arc for a sweep angle, from a start point with a heading
    /// (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
    /// </summary>
    /// <param name="start">The start point of the arc.</param>
    /// <param name="headingDegrees">The heading at the start point, in degrees.</param>
    /// <param name="radius">The radius of the arc; must be greater than 0.</param>
    /// <param name="sweepDegrees">How far to follow the arc, as a central angle in degrees.</param>
    /// <param name="turnLeft"><see langword="true"/> if the arc turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The point on the arc.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is not a positive, finite number.</exception>
    public static Point2D ArcPoint(
        Point2D start,
        double headingDegrees,
        double radius,
        double sweepDegrees,
        bool turnLeft)
    {
        var center = ArcCenter(start, headingDegrees, radius, turnLeft);
        return start.RotateAround(center, turnLeft ? sweepDegrees : -sweepDegrees);
    }

    /// <summary>
    /// Returns the heading at the end of an arc.
    /// </summary>
    /// <param name="headingDegrees">The heading at the start of the arc, in degrees.</param>
    /// <param name="sweepDegrees">The central angle of the arc, in degrees.</param>
    /// <param name="turnLeft"><see langword="true"/> if the arc turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <returns>The end heading in the range [0, 360).</returns>
    public static double ArcEndHeading(
        double headingDegrees,
        double sweepDegrees,
        bool turnLeft)
        => MathHelper.EnsureDegreesAreBetween0And360(headingDegrees + (turnLeft ? sweepDegrees : -sweepDegrees));

    /// <summary>
    /// Returns evenly spaced points along an arc, for example to draw it as a polyline.
    /// </summary>
    /// <param name="start">The start point of the arc.</param>
    /// <param name="headingDegrees">The heading at the start point, in degrees.</param>
    /// <param name="radius">The radius of the arc; must be greater than 0.</param>
    /// <param name="sweepDegrees">The central angle of the arc, in degrees; must be zero or positive.</param>
    /// <param name="turnLeft"><see langword="true"/> if the arc turns left (counter-clockwise); <see langword="false"/> to turn right.</param>
    /// <param name="maxStepDegrees">The largest angle between two neighboring points; must be greater than 0.</param>
    /// <returns>
    /// The start point, the end point and the points between them: at least 2 points, with at most
    /// <paramref name="maxStepDegrees"/> between neighbors.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="radius"/> or <paramref name="maxStepDegrees"/> is not a positive, finite number,
    /// <paramref name="sweepDegrees"/> is negative or not finite, or the arc would need more than
    /// <see cref="MaxArcPointSteps"/> steps.
    /// </exception>
    public static IReadOnlyList<Point2D> ArcPoints(
        Point2D start,
        double headingDegrees,
        double radius,
        double sweepDegrees,
        bool turnLeft,
        double maxStepDegrees)
    {
        if (!(maxStepDegrees > 0) || double.IsInfinity(maxStepDegrees))
        {
            throw new ArgumentOutOfRangeException(nameof(maxStepDegrees), maxStepDegrees, "The step must be a positive, finite number.");
        }

        if (!(sweepDegrees >= 0) || double.IsInfinity(sweepDegrees))
        {
            throw new ArgumentOutOfRangeException(nameof(sweepDegrees), sweepDegrees, "The sweep must be zero or a positive, finite number.");
        }

        var stepCount = System.Math.Ceiling(sweepDegrees / maxStepDegrees);
        if (stepCount > MaxArcPointSteps)
        {
            throw new ArgumentOutOfRangeException(nameof(maxStepDegrees), maxStepDegrees, $"The step is too small for the sweep; at most {MaxArcPointSteps} steps are allowed.");
        }

        var center = ArcCenter(start, headingDegrees, radius, turnLeft);
        var steps = System.Math.Max(1, (int)stepCount);
        var signedStep = (turnLeft ? sweepDegrees : -sweepDegrees) / steps;

        var points = new List<Point2D>(steps + 1) { start };

        for (var i = 1; i <= steps; i++)
        {
            points.Add(start.RotateAround(center, signedStep * i));
        }

        return points;
    }

    /// <summary>
    /// Finds the circle that passes through three points.
    /// </summary>
    /// <param name="point1">The first point.</param>
    /// <param name="point2">The second point.</param>
    /// <param name="point3">The third point.</param>
    /// <param name="center">When this method returns <see langword="true"/>, the center of the circle; otherwise, the default point.</param>
    /// <param name="radius">When this method returns <see langword="true"/>, the radius of the circle; otherwise, 0.</param>
    /// <returns><see langword="true"/> if the circle exists; <see langword="false"/> if the points are collinear or two of them are equal.</returns>
    public static bool TryGetCircleFromThreePoints(
        Point2D point1,
        Point2D point2,
        Point2D point3,
        out Point2D center,
        out double radius)
    {
        var b = point2 - point1;
        var c = point3 - point1;
        var d = 2 * b.Cross(c);
        var scale = System.Math.Max(b.LengthSquared, c.LengthSquared);
        if (System.Math.Abs(d) <= scale * 1e-12)
        {
            center = default;
            radius = 0;
            return false;
        }

        var ux = ((c.Y * b.LengthSquared) - (b.Y * c.LengthSquared)) / d;
        var uy = ((b.X * c.LengthSquared) - (c.X * b.LengthSquared)) / d;
        center = new Point2D(point1.X + ux, point1.Y + uy);
        radius = System.Math.Sqrt((ux * ux) + (uy * uy));
        return true;
    }

    /// <summary>
    /// Calculates the radius of a circle from the chord of an arc and the sagitta (arc height) over that chord.
    /// </summary>
    /// <param name="chordLength">The straight-line distance between the ends of the arc.</param>
    /// <param name="sagitta">The arc height over the middle of the chord; must be greater than 0.</param>
    /// <returns>The radius, s / 2 + c² / (8s).</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="sagitta"/> is not a positive, finite number.</exception>
    public static double RadiusFromChordAndSagitta(
        double chordLength,
        double sagitta)
    {
        if (!(sagitta > 0) || double.IsInfinity(sagitta))
        {
            throw new ArgumentOutOfRangeException(nameof(sagitta), sagitta, "The sagitta must be a positive, finite number.");
        }

        return (sagitta / 2) + (chordLength * chordLength / (8 * sagitta));
    }

    private static void EnsureRadius(double radius)
    {
        if (!(radius > 0) || double.IsInfinity(radius))
        {
            throw new ArgumentOutOfRangeException(nameof(radius), radius, "The radius must be a positive, finite number.");
        }
    }
}