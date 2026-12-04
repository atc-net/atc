namespace Atc.Math.Geometry;

/// <summary>
/// Represents an axis-aligned box in 3-D space.
/// </summary>
/// <param name="MinX">The smallest x value.</param>
/// <param name="MinY">The smallest y value.</param>
/// <param name="MinZ">The smallest z value.</param>
/// <param name="MaxX">The largest x value.</param>
/// <param name="MaxY">The largest y value.</param>
/// <param name="MaxZ">The largest z value.</param>
/// <remarks>
/// Use <see cref="Empty"/> as the starting point when collecting points: <c>default(BoundingBox3D)</c> is the single point (0, 0, 0), not an empty box.
/// </remarks>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct BoundingBox3D(
    double MinX,
    double MinY,
    double MinZ,
    double MaxX,
    double MaxY,
    double MaxZ)
{
    /// <summary>
    /// Gets a box that contains nothing. Including a point or taking the union with another box returns that point or box.
    /// </summary>
    public static BoundingBox3D Empty
        => new(
            double.PositiveInfinity,
            double.PositiveInfinity,
            double.PositiveInfinity,
            double.NegativeInfinity,
            double.NegativeInfinity,
            double.NegativeInfinity);

    /// <summary>
    /// Gets a value indicating whether the box contains nothing (a minimum is larger than its maximum).
    /// </summary>
    public readonly bool IsEmpty
        => !(MinX <= MaxX && MinY <= MaxY && MinZ <= MaxZ);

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
    /// Gets the size along z, or 0 when the box is empty.
    /// </summary>
    public readonly double Depth
        => IsEmpty ? 0 : MaxZ - MinZ;

    /// <summary>
    /// Gets the center of the box (not meaningful for an empty box).
    /// </summary>
    public readonly Point3D Center
        => new((MinX + MaxX) / 2, (MinY + MaxY) / 2, (MinZ + MaxZ) / 2);

    /// <summary>
    /// Gets the corner with the smallest coordinates.
    /// </summary>
    public readonly Point3D Min
        => new(MinX, MinY, MinZ);

    /// <summary>
    /// Gets the corner with the largest coordinates.
    /// </summary>
    public readonly Point3D Max
        => new(MaxX, MaxY, MaxZ);

    /// <summary>
    /// Returns the smallest box that contains all the specified points.
    /// </summary>
    /// <param name="points">The points to enclose.</param>
    /// <returns>The enclosing box; <see cref="Empty"/> when no points are given.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    public static BoundingBox3D Of(params Point3D[] points)
        => Of((IEnumerable<Point3D>)points);

    /// <summary>
    /// Returns the smallest box that contains all the specified points.
    /// </summary>
    /// <param name="points">The points to enclose.</param>
    /// <returns>The enclosing box; <see cref="Empty"/> when the sequence is empty.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    public static BoundingBox3D Of(IEnumerable<Point3D> points)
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
    public readonly BoundingBox3D Union(BoundingBox3D other)
    {
        if (other.IsEmpty)
        {
            return this;
        }

        if (IsEmpty)
        {
            return other;
        }

        return new BoundingBox3D(
            System.Math.Min(MinX, other.MinX),
            System.Math.Min(MinY, other.MinY),
            System.Math.Min(MinZ, other.MinZ),
            System.Math.Max(MaxX, other.MaxX),
            System.Math.Max(MaxY, other.MaxY),
            System.Math.Max(MaxZ, other.MaxZ));
    }

    /// <summary>
    /// Returns the smallest box that contains both this box and a point.
    /// </summary>
    /// <param name="point">The point to include.</param>
    /// <returns>The grown box.</returns>
    public readonly BoundingBox3D Include(Point3D point)
        => new(
            System.Math.Min(MinX, point.X),
            System.Math.Min(MinY, point.Y),
            System.Math.Min(MinZ, point.Z),
            System.Math.Max(MaxX, point.X),
            System.Math.Max(MaxY, point.Y),
            System.Math.Max(MaxZ, point.Z));

    /// <summary>
    /// Returns the box grown by an amount on every side; a negative amount shrinks it.
    /// </summary>
    /// <param name="amount">The distance to add on each side.</param>
    /// <returns>The inflated box; an empty box stays empty.</returns>
    public readonly BoundingBox3D Inflate(double amount)
        => IsEmpty
            ? this
            : new BoundingBox3D(MinX - amount, MinY - amount, MinZ - amount, MaxX + amount, MaxY + amount, MaxZ + amount);

    /// <summary>
    /// Determines whether a point lies inside the box or on its surface.
    /// </summary>
    /// <param name="point">The point to test.</param>
    /// <returns><see langword="true"/> if the point is inside or on the surface; otherwise, <see langword="false"/>.</returns>
    public readonly bool Contains(Point3D point)
        => point.X >= MinX && point.X <= MaxX &&
           point.Y >= MinY && point.Y <= MaxY &&
           point.Z >= MinZ && point.Z <= MaxZ;

    /// <summary>
    /// Determines whether this box and another box overlap or touch.
    /// </summary>
    /// <param name="other">The box to test.</param>
    /// <returns><see langword="true"/> if the boxes share at least one point; otherwise, <see langword="false"/>.</returns>
    public readonly bool Intersects(BoundingBox3D other)
        => !IsEmpty && !other.IsEmpty &&
           other.MinX <= MaxX && other.MaxX >= MinX &&
           other.MinY <= MaxY && other.MaxY >= MinY &&
           other.MinZ <= MaxZ && other.MaxZ >= MinZ;
}