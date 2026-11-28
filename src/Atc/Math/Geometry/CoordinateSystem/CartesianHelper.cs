namespace Atc.Math.Geometry.CoordinateSystem;

/// <summary>
/// CoordinateSystemHelper
/// </summary>
public static class CartesianHelper
{
    /// <summary>
    /// Computes the coordinate from polar coordinates using a clock-face convention: the angle is shifted by -90 degrees,
    /// so 0 degrees gives (0, -radius), which is "up" on a screen where y points down, and the angle increases clockwise on such a screen.
    /// </summary>
    /// <param name="angle">The angle, in degrees, in the clock-face convention described above.</param>
    /// <param name="radius">The radius.</param>
    /// <returns>The point at <paramref name="radius"/> from the origin.</returns>
    /// <remarks>
    /// For the mathematical convention (0 degrees along +x, increasing counter-clockwise), use
    /// <see cref="DirectionFromDegrees(double)"/> or <see cref="PointFromHeading(Point2D, double, double)"/>.
    /// </remarks>
    public static Point2D ComputeCoordinateFromPolar(
        double angle,
        double radius)
    {
        // Convert angle to radians
        double angleRad = System.Math.PI / 180.0 * (angle - 90);

        // Calculate x and y
        double x = radius * System.Math.Cos(angleRad);
        double y = radius * System.Math.Sin(angleRad);

        return new Point2D(x, y);
    }

    /// <summary>
    /// The Euclidean distance between two points of the plane with Cartesian coordinates (x1,y1) and (x2,y2).
    /// d = Sqrt((x2-x1)^2 + (y2-y1)^2)
    /// </summary>
    /// <param name="pointA">The first point2d</param>
    /// <param name="pointB">The second point2d</param>
    /// <returns>The distance</returns>
    public static double DistanceBetweenTwoPoints(
        Point2D pointA,
        Point2D pointB)
        => DistanceBetweenTwoPoints(pointA.X, pointA.Y, pointB.X, pointB.Y);

    /// <summary>
    /// This is the Cartesian version of Pythagoras' theorem. In three-dimensional space, the distance between points (x1,y1,z1) and (x2,y2,z2).
    /// d = Sqrt((x2-x1)^2 + (y2-y1)^2 + (z2-z1)^2)
    /// </summary>
    /// <param name="pointA">The first point</param>
    /// <param name="pointB">The second point</param>
    /// <returns>The distance</returns>
    public static double DistanceBetweenTwoPoints(
        Point3D pointA,
        Point3D pointB)
        => DistanceBetweenTwoPoints(pointA.X, pointA.Y, pointA.Z, pointB.X, pointB.Y, pointB.Z);

    /// <summary>
    /// Calculate the distance between two points.
    /// </summary>
    /// <param name="coordinateA">The coordinate a.</param>
    /// <param name="coordinateB">The coordinate b.</param>
    /// <returns>Returns the distance between two points.</returns>
    public static double DistanceBetweenTwoPoints(
        CartesianCoordinate coordinateA,
        CartesianCoordinate coordinateB)
        => DistanceBetweenTwoPoints(coordinateA.Longitude, coordinateA.Latitude, coordinateB.Longitude, coordinateB.Latitude);

    /// <summary>
    /// The Euclidean distance between two points of the plane with Cartesian coordinates (x1,y1) and (x2,y2).
    /// d = Sqrt((x2-x1)^2 + (y2-y1)^2)
    /// </summary>
    /// <param name="x1">The point on the x-axis of the first point</param>
    /// <param name="y1">The point on the y-axis of the first point</param>
    /// <param name="x2">The point on the x-axis of the second point</param>
    /// <param name="y2">The point on the y-axis of the second point</param>
    /// <returns>Returns the distance between two points.</returns>
    public static double DistanceBetweenTwoPoints(
        double x1,
        double y1,
        double x2,
        double y2)
    {
        var dx = x2 - x1;
        var dy = y2 - y1;
        return System.Math.Sqrt((dx * dx) + (dy * dy));
    }

    /// <summary>
    /// This is the Cartesian version of Pythagoras' theorem. In three-dimensional space, the distance between points (x1,y1,z1) and (x2,y2,z2).
    /// d = Sqrt((x2-x1)^2 + (y2-y1)^2 + (z2-z1)^2)
    /// </summary>
    /// <param name="x1">The point on the x-axis of the first point</param>
    /// <param name="y1">The point on the y-axis of the first point</param>
    /// <param name="z1">The point on the z-axis of the first point</param>
    /// <param name="x2">The point on the x-axis of the second point</param>
    /// <param name="y2">The point on the y-axis of the second point</param>
    /// <param name="z2">The point on the z-axis of the second point</param>
    /// <returns>Returns the distance between two points.</returns>
    public static double DistanceBetweenTwoPoints(
        double x1,
        double y1,
        double z1,
        double x2,
        double y2,
        double z2)
    {
        var dx = x2 - x1;
        var dy = y2 - y1;
        var dz = z2 - z1;
        var part1 = dx * dx;
        var part2 = dy * dy;
        var part3 = dz * dz;

        // Add both of the parts together
        var underRadical = part1 + part2 + part3;

        // Get the square root of the parts
        return System.Math.Sqrt(underRadical);
    }

    /// <summary>
    /// Returns the heading from one point to another in degrees, using the mathematical convention
    /// (0 degrees along +x, increasing counter-clockwise).
    /// </summary>
    /// <param name="from">The start point.</param>
    /// <param name="to">The point to look at.</param>
    /// <returns>The heading in the range [0, 360); 0 when the points are equal.</returns>
    public static double HeadingDegrees(
        Point2D from,
        Point2D to)
        => MathHelper.Atan2Degrees(to.Y - from.Y, to.X - from.X);

    /// <summary>
    /// Returns the unit vector for a heading, using the mathematical convention
    /// (0 degrees along +x, increasing counter-clockwise): (cos, sin).
    /// </summary>
    /// <param name="degrees">The heading, in degrees.</param>
    /// <returns>A vector of length 1 pointing along the heading.</returns>
    public static Point2D DirectionFromDegrees(double degrees)
    {
        var radians = MathHelper.DegreesToRadians(degrees);
        return new Point2D(System.Math.Cos(radians), System.Math.Sin(radians));
    }

    /// <summary>
    /// Returns the point reached by moving a distance from a start point along a heading
    /// (mathematical convention: 0 degrees along +x, increasing counter-clockwise).
    /// </summary>
    /// <param name="start">The start point.</param>
    /// <param name="headingDegrees">The heading to move along, in degrees.</param>
    /// <param name="distance">The distance to move; a negative distance moves backwards.</param>
    /// <returns>The end point.</returns>
    public static Point2D PointFromHeading(
        Point2D start,
        double headingDegrees,
        double distance)
        => start + (DirectionFromDegrees(headingDegrees) * distance);

    /// <summary>
    /// Mirrors a heading across an axis direction, for example to get the left-hand version of a right-hand shape.
    /// </summary>
    /// <param name="headingDegrees">The heading to mirror, in degrees.</param>
    /// <param name="axisDegrees">The direction of the mirror axis, in degrees (0 mirrors across the x axis, 90 across the y axis).</param>
    /// <returns>The mirrored heading in the range [0, 360).</returns>
    public static double MirrorHeading(
        double headingDegrees,
        double axisDegrees)
        => MathHelper.EnsureDegreesAreBetween0And360((2 * axisDegrees) - headingDegrees);
}