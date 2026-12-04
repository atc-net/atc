namespace Atc.Math.Geometry;

/// <summary>
/// Finds where line segments, arcs and boxes meet, for example to detect crossings, check that shapes don't overlap,
/// or select every shape a selection rectangle touches.
/// </summary>
/// <remarks>
/// Every method takes a distance <c>tolerance</c>: shapes that come within that distance of each other count as touching.
/// </remarks>
public static class IntersectionHelper
{
    /// <summary>
    /// The default distance within which two shapes count as touching.
    /// </summary>
    public const double DefaultTolerance = 1e-9;

    /// <summary>
    /// Returns the points where two line segments meet.
    /// </summary>
    /// <param name="first">The first segment.</param>
    /// <param name="second">The second segment.</param>
    /// <param name="tolerance">The distance within which the segments count as touching.</param>
    /// <returns>
    /// No points when the segments don't meet, one point when they cross or touch, and the two ends of the shared part
    /// when they lie on the same line and overlap.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static IReadOnlyList<Point2D> Intersect(
        LineSegment2D first,
        LineSegment2D second,
        double tolerance = DefaultTolerance)
    {
        EnsureTolerance(tolerance);

        var d1 = first.End - first.Start;
        var d2 = second.End - second.Start;
        var length1 = d1.Length;
        var length2 = d2.Length;

        if (length1 <= tolerance)
        {
            return second.DistanceTo(first.Start) <= tolerance ? [first.Start] : [];
        }

        if (length2 <= tolerance)
        {
            return first.DistanceTo(second.Start) <= tolerance ? [second.Start] : [];
        }

        var r = second.Start - first.Start;
        var denominator = d1.Cross(d2);
        if (System.Math.Abs(denominator) <= 1e-12 * length1 * length2)
        {
            return IntersectParallel(first, second, tolerance);
        }

        var t = r.Cross(d2) / denominator;
        var candidate = first.Start + (d1 * t);
        if (first.DistanceTo(candidate) <= tolerance &&
            second.DistanceTo(candidate) <= tolerance)
        {
            return [first.ClosestPoint(candidate)];
        }

        foreach (var (point, other) in new[] { (first.Start, second), (first.End, second), (second.Start, first), (second.End, first) })
        {
            if (other.DistanceTo(point) <= tolerance)
            {
                return [point];
            }
        }

        return [];
    }

    /// <summary>
    /// Returns the points where a line segment meets an arc.
    /// </summary>
    /// <param name="segment">The line segment.</param>
    /// <param name="arc">The arc.</param>
    /// <param name="tolerance">The distance within which the shapes count as touching.</param>
    /// <returns>No points, one point (a crossing or a tangent touch) or two points.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static IReadOnlyList<Point2D> Intersect(
        LineSegment2D segment,
        Arc2D arc,
        double tolerance = DefaultTolerance)
    {
        EnsureTolerance(tolerance);

        var d = segment.End - segment.Start;
        var lengthSquared = d.LengthSquared;
        if (lengthSquared <= 0)
        {
            return arc.DistanceTo(segment.Start) <= tolerance ? [segment.Start] : [];
        }

        var f = segment.Start - arc.Center;
        var lineDistance = System.Math.Abs(f.Cross(d)) / System.Math.Sqrt(lengthSquared);
        if (lineDistance > arc.Radius + tolerance)
        {
            return [];
        }

        var foot = -f.Dot(d) / lengthSquared;
        var candidates = new List<double>();

        if (System.Math.Abs(lineDistance - arc.Radius) <= tolerance)
        {
            candidates.Add(foot);
        }
        else
        {
            var halfChord = System.Math.Sqrt((arc.Radius * arc.Radius) - (lineDistance * lineDistance));
            var offset = halfChord / System.Math.Sqrt(lengthSquared);
            candidates.Add(foot - offset);
            candidates.Add(foot + offset);
        }

        var result = new List<Point2D>();

        foreach (var t in candidates)
        {
            var point = segment.Start + (d * t);
            if (segment.DistanceTo(point) <= tolerance &&
                arc.DistanceTo(point) <= tolerance)
            {
                AddDistinct(result, segment.ClosestPoint(point), tolerance);
            }
        }

        return result;
    }

    /// <summary>
    /// Returns the points where two arcs meet.
    /// </summary>
    /// <param name="first">The first arc.</param>
    /// <param name="second">The second arc.</param>
    /// <param name="tolerance">The distance within which the arcs count as touching.</param>
    /// <returns>
    /// No points, one point (a crossing or a touch) or two points. When both arcs lie on the same circle and overlap,
    /// the ends of the shared part are returned.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public static IReadOnlyList<Point2D> Intersect(
        Arc2D first,
        Arc2D second,
        double tolerance = DefaultTolerance)
    {
        EnsureTolerance(tolerance);

        var delta = second.Center - first.Center;
        var distance = delta.Length;
        var result = new List<Point2D>();

        if (distance <= tolerance)
        {
            if (System.Math.Abs(first.Radius - second.Radius) <= tolerance)
            {
                foreach (var point in new[] { first.StartPoint, first.EndPoint, second.StartPoint, second.EndPoint })
                {
                    AddIfOnBoth(result, point, first, second, tolerance);
                }
            }

            return result;
        }

        if (distance > first.Radius + second.Radius + tolerance ||
            distance < System.Math.Abs(first.Radius - second.Radius) - tolerance)
        {
            return result;
        }

        var along = ((distance * distance) + (first.Radius * first.Radius) - (second.Radius * second.Radius)) / (2 * distance);
        var heightSquared = (first.Radius * first.Radius) - (along * along);
        var height = heightSquared > 0 ? System.Math.Sqrt(heightSquared) : 0;
        var basePoint = first.Center + (delta * (along / distance));
        var perpendicular = delta.Rotate(90) / distance;

        if (height <= tolerance)
        {
            AddIfOnBoth(result, basePoint, first, second, tolerance);
        }
        else
        {
            AddIfOnBoth(result, basePoint + (perpendicular * height), first, second, tolerance);
            AddIfOnBoth(result, basePoint - (perpendicular * height), first, second, tolerance);
        }

        return result;
    }

    /// <summary>
    /// Determines whether a line segment lies inside a box or crosses or touches its edge.
    /// </summary>
    /// <param name="segment">The line segment.</param>
    /// <param name="box">The box.</param>
    /// <returns><see langword="true"/> if the segment and the box share at least one point; otherwise, <see langword="false"/>.</returns>
    public static bool Intersects(
        LineSegment2D segment,
        BoundingBox2D box)
    {
        if (box.IsEmpty)
        {
            return false;
        }

        if (box.Contains(segment.Start) || box.Contains(segment.End))
        {
            return true;
        }

        foreach (var edge in GetEdges(box))
        {
            if (Intersect(segment, edge).Count > 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether an arc lies inside a box or crosses or touches its edge.
    /// </summary>
    /// <param name="arc">The arc.</param>
    /// <param name="box">The box.</param>
    /// <returns><see langword="true"/> if the arc and the box share at least one point; otherwise, <see langword="false"/>.</returns>
    public static bool Intersects(
        Arc2D arc,
        BoundingBox2D box)
    {
        if (box.IsEmpty)
        {
            return false;
        }

        if (box.Contains(arc.StartPoint) || box.Contains(arc.EndPoint))
        {
            return true;
        }

        foreach (var edge in GetEdges(box))
        {
            if (Intersect(edge, arc).Count > 0)
            {
                return true;
            }
        }

        return false;
    }

    private static IReadOnlyList<Point2D> IntersectParallel(
        LineSegment2D first,
        LineSegment2D second,
        double tolerance)
    {
        var d1 = first.End - first.Start;
        var length1 = d1.Length;
        var r = second.Start - first.Start;
        if (System.Math.Abs(r.Cross(d1)) / length1 > tolerance)
        {
            return [];
        }

        var lengthSquared = length1 * length1;
        var t0 = r.Dot(d1) / lengthSquared;
        var t1 = (second.End - first.Start).Dot(d1) / lengthSquared;
        var low = System.Math.Max(0, System.Math.Min(t0, t1));
        var high = System.Math.Min(1, System.Math.Max(t0, t1));
        var toleranceAlong = tolerance / length1;

        if (low > high + toleranceAlong)
        {
            return [];
        }

        if (high - low <= toleranceAlong)
        {
            var middle = System.Math.Min(1, System.Math.Max(0, (low + high) / 2));
            return [first.Start + (d1 * middle)];
        }

        return [first.Start + (d1 * low), first.Start + (d1 * high)];
    }

    private static void AddIfOnBoth(
        List<Point2D> result,
        Point2D point,
        Arc2D first,
        Arc2D second,
        double tolerance)
    {
        if (first.DistanceTo(point) <= tolerance &&
            second.DistanceTo(point) <= tolerance)
        {
            AddDistinct(result, point, tolerance);
        }
    }

    private static void AddDistinct(
        List<Point2D> result,
        Point2D point,
        double tolerance)
    {
        foreach (var existing in result)
        {
            if (existing.DistanceTo(point) <= tolerance)
            {
                return;
            }
        }

        result.Add(point);
    }

    private static LineSegment2D[] GetEdges(BoundingBox2D box)
    {
        var bottomLeft = new Point2D(box.MinX, box.MinY);
        var bottomRight = new Point2D(box.MaxX, box.MinY);
        var topRight = new Point2D(box.MaxX, box.MaxY);
        var topLeft = new Point2D(box.MinX, box.MaxY);
        return
        [
            new LineSegment2D(bottomLeft, bottomRight),
            new LineSegment2D(bottomRight, topRight),
            new LineSegment2D(topRight, topLeft),
            new LineSegment2D(topLeft, bottomLeft),
        ];
    }

    private static void EnsureTolerance(double tolerance)
    {
        if (!(tolerance >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "The tolerance must be zero or positive.");
        }
    }
}