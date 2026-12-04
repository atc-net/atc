namespace Atc.Math.Geometry;

/// <summary>
/// Represents an axis-aligned rectangle in 2-D space, for example the extent of a drawing, a zoom-to-fit area or a selection box.
/// </summary>
/// <param name="MinX">The smallest x value.</param>
/// <param name="MinY">The smallest y value.</param>
/// <param name="MaxX">The largest x value.</param>
/// <param name="MaxY">The largest y value.</param>
/// <remarks>
/// Use <see cref="Empty"/> as the starting point when collecting points: <c>default(BoundingBox2D)</c> is the single point (0, 0), not an empty box.
/// </remarks>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct BoundingBox2D(
    double MinX,
    double MinY,
    double MaxX,
    double MaxY)
{
    /// <summary>
    /// Gets a box that contains nothing. Including a point or taking the union with another box returns that point or box.
    /// </summary>
    public static BoundingBox2D Empty
        => new(double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);

    /// <summary>
    /// Gets a value indicating whether the box contains nothing (a minimum is larger than its maximum).
    /// </summary>
    public readonly bool IsEmpty
        => !(MinX <= MaxX && MinY <= MaxY);

    /// <summary>
    /// Gets the size along x, or 0 when the box is empty.
    /// </summary>
    public readonly double Width
        => IsEmpty ? 0 : MaxX - MinX;

    /// <summary>
    /// Gets the size along y, or 0 when the box is empty.
    /// </summary>
    public readonly double Height
        => IsEmpty ? 0 : MaxY - MinY;

    /// <summary>
    /// Gets the center of the box (not meaningful for an empty box).
    /// </summary>
    public readonly Point2D Center
        => new((MinX + MaxX) / 2, (MinY + MaxY) / 2);

    /// <summary>
    /// Gets the corner with the smallest coordinates.
    /// </summary>
    public readonly Point2D Min
        => new(MinX, MinY);

    /// <summary>
    /// Gets the corner with the largest coordinates.
    /// </summary>
    public readonly Point2D Max
        => new(MaxX, MaxY);

    /// <summary>
    /// Returns the smallest box that contains all the specified points.
    /// </summary>
    /// <param name="points">The points to enclose.</param>
    /// <returns>The enclosing box; <see cref="Empty"/> when no points are given.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    public static BoundingBox2D Of(params Point2D[] points)
        => Of((IEnumerable<Point2D>)points);

    /// <summary>
    /// Returns the smallest box that contains all the specified points.
    /// </summary>
    /// <param name="points">The points to enclose.</param>
    /// <returns>The enclosing box; <see cref="Empty"/> when the sequence is empty.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    public static BoundingBox2D Of(IEnumerable<Point2D> points)
    {
        if (points is null)
        {
            throw new ArgumentNullException(nameof(points));
        }

        var box = Empty;

        foreach (var point in points)
        {
            box = box.Include(point);
        }

        return box;
    }

    /// <summary>
    /// Returns the smallest box that contains both this box and another box.
    /// </summary>
    /// <param name="other">The other box.</param>
    /// <returns>The combined box; an empty box adds nothing.</returns>
    public readonly BoundingBox2D Union(BoundingBox2D other)
    {
        if (other.IsEmpty)
        {
            return this;
        }

        if (IsEmpty)
        {
            return other;
        }

        return new BoundingBox2D(
            System.Math.Min(MinX, other.MinX),
            System.Math.Min(MinY, other.MinY),
            System.Math.Max(MaxX, other.MaxX),
            System.Math.Max(MaxY, other.MaxY));
    }

    /// <summary>
    /// Returns the smallest box that contains both this box and a point.
    /// </summary>
    /// <param name="point">The point to include.</param>
    /// <returns>The grown box.</returns>
    public readonly BoundingBox2D Include(Point2D point)
        => new(
            System.Math.Min(MinX, point.X),
            System.Math.Min(MinY, point.Y),
            System.Math.Max(MaxX, point.X),
            System.Math.Max(MaxY, point.Y));

    /// <summary>
    /// Returns the box grown by an amount on every side; a negative amount shrinks it.
    /// </summary>
    /// <param name="amount">The distance to add on each side.</param>
    /// <returns>The inflated box; an empty box stays empty.</returns>
    public readonly BoundingBox2D Inflate(double amount)
        => IsEmpty
            ? this
            : new BoundingBox2D(MinX - amount, MinY - amount, MaxX + amount, MaxY + amount);

    /// <summary>
    /// Determines whether a point lies inside the box or on its edge.
    /// </summary>
    /// <param name="point">The point to test.</param>
    /// <returns><see langword="true"/> if the point is inside or on the edge; otherwise, <see langword="false"/>.</returns>
    public readonly bool Contains(Point2D point)
        => point.X >= MinX && point.X <= MaxX &&
           point.Y >= MinY && point.Y <= MaxY;

    /// <summary>
    /// Determines whether another box lies completely inside this box (edges may touch).
    /// </summary>
    /// <param name="other">The box to test.</param>
    /// <returns><see langword="true"/> if <paramref name="other"/> is not empty and lies inside this box; otherwise, <see langword="false"/>.</returns>
    public readonly bool Contains(BoundingBox2D other)
        => !other.IsEmpty &&
           Contains(other.Min) &&
           Contains(other.Max);

    /// <summary>
    /// Determines whether this box and another box overlap or touch.
    /// </summary>
    /// <param name="other">The box to test.</param>
    /// <returns><see langword="true"/> if the boxes share at least one point; otherwise, <see langword="false"/>.</returns>
    public readonly bool Intersects(BoundingBox2D other)
        => !IsEmpty && !other.IsEmpty &&
           other.MinX <= MaxX && other.MaxX >= MinX &&
           other.MinY <= MaxY && other.MaxY >= MinY;
}