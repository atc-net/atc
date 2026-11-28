namespace Atc.Math.Geometry;

/// <summary>
/// Represents a straight line segment between two points in 2-D space.
/// </summary>
/// <param name="Start">The start point of the segment.</param>
/// <param name="End">The end point of the segment.</param>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct LineSegment2D(
    Point2D Start,
    Point2D End)
{
    /// <summary>
    /// Gets the length of the segment.
    /// </summary>
    public readonly double Length
        => Start.DistanceTo(End);

    /// <summary>
    /// Gets the heading from <see cref="Start"/> to <see cref="End"/> in degrees
    /// (0 degrees along +x, increasing counter-clockwise), in the range [0, 360).
    /// </summary>
    public readonly double HeadingDegrees
        => CoordinateSystem.CartesianHelper.HeadingDegrees(Start, End);

    /// <summary>
    /// Gets the unit vector pointing from <see cref="Start"/> to <see cref="End"/>, or (0, 0) for a zero-length segment.
    /// </summary>
    public readonly Point2D Direction
        => (End - Start).Normalize();

    /// <summary>
    /// Gets the point halfway between <see cref="Start"/> and <see cref="End"/>.
    /// </summary>
    public readonly Point2D Midpoint
        => Start.Lerp(End, 0.5);

    /// <summary>
    /// Gets the smallest axis-aligned box that contains the segment.
    /// </summary>
    public readonly BoundingBox2D Bounds
        => BoundingBox2D.Of(Start, End);

    /// <summary>
    /// Returns the point on the segment that is closest to the specified point.
    /// </summary>
    /// <param name="point">The point to project onto the segment.</param>
    /// <returns>The closest point on the segment; <see cref="Start"/> for a zero-length segment.</returns>
    public readonly Point2D ClosestPoint(Point2D point)
    {
        var d = End - Start;
        var lengthSquared = d.LengthSquared;
        if (lengthSquared <= 0)
        {
            return Start;
        }

        var t = (point - Start).Dot(d) / lengthSquared;
        t = t < 0 ? 0 : t > 1 ? 1 : t;
        return Start + (d * t);
    }

    /// <summary>
    /// Returns the shortest distance from the specified point to the segment.
    /// </summary>
    /// <param name="point">The point to measure from.</param>
    /// <returns>The distance to the closest point on the segment.</returns>
    public readonly double DistanceTo(Point2D point)
        => point.DistanceTo(ClosestPoint(point));

    /// <summary>
    /// Returns the same segment running the other way.
    /// </summary>
    /// <returns>A segment from <see cref="End"/> to <see cref="Start"/>.</returns>
    public readonly LineSegment2D Reverse()
    {
        var reversedStart = End;
        var reversedEnd = Start;
        return new LineSegment2D(reversedStart, reversedEnd);
    }
}