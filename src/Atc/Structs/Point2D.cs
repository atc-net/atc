// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// Represents an x- and y-coordinate point in 2-D space.
/// </summary>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct Point2D(
    double X = 0,
    double Y = 0)
{
    /// <summary>
    /// Gets a value indicating whether this instance represents the default (origin) position at coordinates (0, 0).
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if both X and Y are exactly zero; otherwise, <see langword="false" />.
    /// </value>
    [SuppressMessage("SonarAnalyzer.CSharp", "S1244:Do not check floating point equality with exact values, use a range instead", Justification = "Intentional: IsDefault checks for exact binary zero, not approximate equality.")]
    public readonly bool IsDefault => X == 0.0 && Y == 0.0;

    /// <inheritdoc />
    public override readonly string ToString()
        => $"{nameof(X)}: {X}, {nameof(Y)}: {Y}";

    /// <summary>
    /// Returns a short string representation of the point in the format "x, y".
    /// </summary>
    /// <returns>A comma-separated string containing the X and Y coordinates.</returns>
    public readonly string ToStringShort()
        => $"{X}, {Y}";

    /// <summary>
    /// Gets the length of the vector from the origin to this point.
    /// </summary>
    [JsonIgnore]
    public readonly double Length
        => System.Math.Sqrt(LengthSquared);

    /// <summary>
    /// Gets the squared length of the vector from the origin to this point. Cheaper than <see cref="Length"/> when only comparing lengths.
    /// </summary>
    [JsonIgnore]
    public readonly double LengthSquared
        => (X * X) + (Y * Y);

    /// <summary>
    /// Adds two points component by component (vector addition).
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns>The component-wise sum.</returns>
    public static Point2D operator +(
        Point2D left,
        Point2D right)
        => new(left.X + right.X, left.Y + right.Y);

    /// <summary>
    /// Subtracts one point from another component by component; the result is the vector from <paramref name="right"/> to <paramref name="left"/>.
    /// </summary>
    /// <param name="left">The point to subtract from.</param>
    /// <param name="right">The point to subtract.</param>
    /// <returns>The component-wise difference.</returns>
    public static Point2D operator -(
        Point2D left,
        Point2D right)
        => new(left.X - right.X, left.Y - right.Y);

    /// <summary>
    /// Negates both components (the vector pointing the opposite way).
    /// </summary>
    /// <param name="value">The point to negate.</param>
    /// <returns>The negated point.</returns>
    public static Point2D operator -(Point2D value)
        => new(-value.X, -value.Y);

    /// <summary>
    /// Scales both components by a factor.
    /// </summary>
    /// <param name="value">The point to scale.</param>
    /// <param name="factor">The scale factor.</param>
    /// <returns>The scaled point.</returns>
    public static Point2D operator *(
        Point2D value,
        double factor)
        => new(value.X * factor, value.Y * factor);

    /// <summary>
    /// Scales both components by a factor.
    /// </summary>
    /// <param name="factor">The scale factor.</param>
    /// <param name="value">The point to scale.</param>
    /// <returns>The scaled point.</returns>
    public static Point2D operator *(
        double factor,
        Point2D value)
        => value * factor;

    /// <summary>
    /// Divides both components by a divisor.
    /// </summary>
    /// <param name="value">The point to divide.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>The divided point.</returns>
    public static Point2D operator /(
        Point2D value,
        double divisor)
        => new(value.X / divisor, value.Y / divisor);

    /// <summary>
    /// Adds two points component by component; the named alternative to the <c>+</c> operator.
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns>The component-wise sum.</returns>
    public static Point2D Add(
        Point2D left,
        Point2D right)
        => left + right;

    /// <summary>
    /// Subtracts one point from another component by component; the named alternative to the binary <c>-</c> operator.
    /// </summary>
    /// <param name="left">The point to subtract from.</param>
    /// <param name="right">The point to subtract.</param>
    /// <returns>The component-wise difference.</returns>
    public static Point2D Subtract(
        Point2D left,
        Point2D right)
        => left - right;

    /// <summary>
    /// Negates both components; the named alternative to the unary <c>-</c> operator.
    /// </summary>
    /// <param name="value">The point to negate.</param>
    /// <returns>The negated point.</returns>
    public static Point2D Negate(Point2D value)
        => -value;

    /// <summary>
    /// Scales both components by a factor; the named alternative to the <c>*</c> operator.
    /// </summary>
    /// <param name="value">The point to scale.</param>
    /// <param name="factor">The scale factor.</param>
    /// <returns>The scaled point.</returns>
    public static Point2D Multiply(
        Point2D value,
        double factor)
        => value * factor;

    /// <summary>
    /// Divides both components by a divisor; the named alternative to the <c>/</c> operator.
    /// </summary>
    /// <param name="value">The point to divide.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>The divided point.</returns>
    public static Point2D Divide(
        Point2D value,
        double divisor)
        => value / divisor;

    /// <summary>
    /// Returns the vector with the same direction and a length of 1.
    /// </summary>
    /// <returns>The unit vector, or the zero vector (0, 0) when this vector has no length.</returns>
    public readonly Point2D Normalize()
    {
        var length = Length;
        return length > 0
            ? this / length
            : default;
    }

    /// <summary>
    /// Returns the dot product of this vector and another vector.
    /// </summary>
    /// <param name="other">The other vector.</param>
    /// <returns>X1 * X2 + Y1 * Y2; zero when the vectors are perpendicular.</returns>
    public readonly double Dot(Point2D other)
        => (X * other.X) + (Y * other.Y);

    /// <summary>
    /// Returns the 2D cross product (the z value of the 3D cross product) of this vector and another vector.
    /// </summary>
    /// <param name="other">The other vector.</param>
    /// <returns>
    /// X1 * Y2 - Y1 * X2: positive when <paramref name="other"/> lies counter-clockwise from this vector,
    /// negative when clockwise, and zero when they are parallel.
    /// </returns>
    public readonly double Cross(Point2D other)
        => (X * other.Y) - (Y * other.X);

    /// <summary>
    /// Returns the distance between this point and another point.
    /// </summary>
    /// <param name="other">The other point.</param>
    /// <returns>The Euclidean distance.</returns>
    public readonly double DistanceTo(Point2D other)
        => (other - this).Length;

    /// <summary>
    /// Rotates this point about the origin. Positive angles turn counter-clockwise (mathematical convention).
    /// </summary>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <returns>The rotated point.</returns>
    public readonly Point2D Rotate(double degrees)
    {
        var radians = MathHelper.DegreesToRadians(degrees);
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        return new Point2D((X * cos) - (Y * sin), (X * sin) + (Y * cos));
    }

    /// <summary>
    /// Rotates this point about a pivot point. Positive angles turn counter-clockwise (mathematical convention).
    /// </summary>
    /// <param name="pivot">The point to rotate about.</param>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <returns>The rotated point.</returns>
    public readonly Point2D RotateAround(
        Point2D pivot,
        double degrees)
        => (this - pivot).Rotate(degrees) + pivot;

    /// <summary>
    /// Determines whether this point lies within a distance of another point.
    /// </summary>
    /// <param name="other">The other point.</param>
    /// <param name="tolerance">The largest allowed distance between the points.</param>
    /// <returns><see langword="true"/> if the distance is at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public readonly bool IsNear(
        Point2D other,
        double tolerance)
    {
        if (!(tolerance >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "The tolerance must be zero or positive.");
        }

        return DistanceTo(other) <= tolerance;
    }

    /// <summary>
    /// Rounds both coordinates to the nearest multiple of <paramref name="step"/>.
    /// </summary>
    /// <param name="step">The grid size; must be greater than 0.</param>
    /// <returns>The nearest grid point.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="step"/> is not a positive, finite number.</exception>
    public readonly Point2D SnapToGrid(double step)
        => new(MathHelper.SnapToGrid(X, step), MathHelper.SnapToGrid(Y, step));

    /// <summary>
    /// Mirrors this point across a line.
    /// </summary>
    /// <param name="linePoint">A point on the mirror line.</param>
    /// <param name="lineDegrees">The direction of the mirror line, in degrees (0 = along +x, counter-clockwise).</param>
    /// <returns>The mirrored point.</returns>
    public readonly Point2D MirrorAcross(
        Point2D linePoint,
        double lineDegrees)
    {
        var radians = MathHelper.DegreesToRadians(2 * lineDegrees);
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        var d = this - linePoint;
        return new Point2D((d.X * cos) + (d.Y * sin), (d.X * sin) - (d.Y * cos)) + linePoint;
    }

    /// <summary>
    /// Returns the point at a fraction of the way from this point to another point (linear interpolation).
    /// </summary>
    /// <param name="other">The point to move towards.</param>
    /// <param name="amount">The fraction: 0 returns this point, 1 returns <paramref name="other"/>; values outside [0, 1] extrapolate.</param>
    /// <returns>The interpolated point.</returns>
    public readonly Point2D Lerp(
        Point2D other,
        double amount)
        => this + ((other - this) * amount);
}