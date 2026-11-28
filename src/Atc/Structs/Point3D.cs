// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// Represents an x-, y-, and z-coordinate point in 3-D space.
/// </summary>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct Point3D(
    double X = 0,
    double Y = 0,
    double Z = 0)
{
    /// <summary>
    /// Gets a value indicating whether this instance represents the default (origin) position at coordinates (0, 0, 0).
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if X, Y, and Z are all exactly zero; otherwise, <see langword="false" />.
    /// </value>
    [SuppressMessage("SonarAnalyzer.CSharp", "S1244:Do not check floating point equality with exact values, use a range instead", Justification = "Intentional: IsDefault checks for exact binary zero, not approximate equality.")]
    public readonly bool IsDefault
        => X == 0.0 && Y == 0.0 && Z == 0.0;

    /// <inheritdoc />
    public override readonly string ToString()
        => $"{nameof(X)}: {X}, {nameof(Y)}: {Y}, {nameof(Z)}: {Z}";

    /// <summary>
    /// Returns a short string representation of the point in the format "x, y, z".
    /// </summary>
    /// <returns>A comma-separated string containing the X, Y, and Z coordinates.</returns>
    public readonly string ToStringShort()
        => $"{X}, {Y}, {Z}";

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
        => (X * X) + (Y * Y) + (Z * Z);

    /// <summary>
    /// Adds two points component by component (vector addition).
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns>The component-wise sum.</returns>
    public static Point3D operator +(
        Point3D left,
        Point3D right)
        => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z);

    /// <summary>
    /// Subtracts one point from another component by component; the result is the vector from <paramref name="right"/> to <paramref name="left"/>.
    /// </summary>
    /// <param name="left">The point to subtract from.</param>
    /// <param name="right">The point to subtract.</param>
    /// <returns>The component-wise difference.</returns>
    public static Point3D operator -(
        Point3D left,
        Point3D right)
        => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

    /// <summary>
    /// Negates all components (the vector pointing the opposite way).
    /// </summary>
    /// <param name="value">The point to negate.</param>
    /// <returns>The negated point.</returns>
    public static Point3D operator -(Point3D value)
        => new(-value.X, -value.Y, -value.Z);

    /// <summary>
    /// Scales all components by a factor.
    /// </summary>
    /// <param name="value">The point to scale.</param>
    /// <param name="factor">The scale factor.</param>
    /// <returns>The scaled point.</returns>
    public static Point3D operator *(
        Point3D value,
        double factor)
        => new(value.X * factor, value.Y * factor, value.Z * factor);

    /// <summary>
    /// Scales all components by a factor.
    /// </summary>
    /// <param name="factor">The scale factor.</param>
    /// <param name="value">The point to scale.</param>
    /// <returns>The scaled point.</returns>
    public static Point3D operator *(
        double factor,
        Point3D value)
        => value * factor;

    /// <summary>
    /// Divides all components by a divisor.
    /// </summary>
    /// <param name="value">The point to divide.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>The divided point.</returns>
    public static Point3D operator /(
        Point3D value,
        double divisor)
        => new(value.X / divisor, value.Y / divisor, value.Z / divisor);

    /// <summary>
    /// Adds two points component by component; the named alternative to the <c>+</c> operator.
    /// </summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns>The component-wise sum.</returns>
    public static Point3D Add(
        Point3D left,
        Point3D right)
        => left + right;

    /// <summary>
    /// Subtracts one point from another component by component; the named alternative to the binary <c>-</c> operator.
    /// </summary>
    /// <param name="left">The point to subtract from.</param>
    /// <param name="right">The point to subtract.</param>
    /// <returns>The component-wise difference.</returns>
    public static Point3D Subtract(
        Point3D left,
        Point3D right)
        => left - right;

    /// <summary>
    /// Negates all components; the named alternative to the unary <c>-</c> operator.
    /// </summary>
    /// <param name="value">The point to negate.</param>
    /// <returns>The negated point.</returns>
    public static Point3D Negate(Point3D value)
        => -value;

    /// <summary>
    /// Scales all components by a factor; the named alternative to the <c>*</c> operator.
    /// </summary>
    /// <param name="value">The point to scale.</param>
    /// <param name="factor">The scale factor.</param>
    /// <returns>The scaled point.</returns>
    public static Point3D Multiply(
        Point3D value,
        double factor)
        => value * factor;

    /// <summary>
    /// Divides all components by a divisor; the named alternative to the <c>/</c> operator.
    /// </summary>
    /// <param name="value">The point to divide.</param>
    /// <param name="divisor">The divisor.</param>
    /// <returns>The divided point.</returns>
    public static Point3D Divide(
        Point3D value,
        double divisor)
        => value / divisor;

    /// <summary>
    /// Returns the vector with the same direction and a length of 1.
    /// </summary>
    /// <returns>The unit vector, or the zero vector (0, 0, 0) when this vector has no length.</returns>
    public readonly Point3D Normalize()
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
    /// <returns>X1 * X2 + Y1 * Y2 + Z1 * Z2; zero when the vectors are perpendicular.</returns>
    public readonly double Dot(Point3D other)
        => (X * other.X) + (Y * other.Y) + (Z * other.Z);

    /// <summary>
    /// Returns the cross product of this vector and another vector (right-handed).
    /// </summary>
    /// <param name="other">The other vector.</param>
    /// <returns>A vector perpendicular to both, for example (1, 0, 0) x (0, 1, 0) = (0, 0, 1).</returns>
    public readonly Point3D Cross(Point3D other)
        => new(
            (Y * other.Z) - (Z * other.Y),
            (Z * other.X) - (X * other.Z),
            (X * other.Y) - (Y * other.X));

    /// <summary>
    /// Returns the distance between this point and another point.
    /// </summary>
    /// <param name="other">The other point.</param>
    /// <returns>The Euclidean distance.</returns>
    public readonly double DistanceTo(Point3D other)
        => (other - this).Length;

    /// <summary>
    /// Determines whether this point lies within a distance of another point.
    /// </summary>
    /// <param name="other">The other point.</param>
    /// <param name="tolerance">The largest allowed distance between the points.</param>
    /// <returns><see langword="true"/> if the distance is at most <paramref name="tolerance"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is negative or <see cref="double.NaN"/>.</exception>
    public readonly bool IsNear(
        Point3D other,
        double tolerance)
    {
        if (!(tolerance >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "The tolerance must be zero or positive.");
        }

        return DistanceTo(other) <= tolerance;
    }

    /// <summary>
    /// Rounds all coordinates to the nearest multiple of <paramref name="step"/>.
    /// </summary>
    /// <param name="step">The grid size; must be greater than 0.</param>
    /// <returns>The nearest grid point.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="step"/> is not a positive, finite number.</exception>
    public readonly Point3D SnapToGrid(double step)
        => new(
            MathHelper.SnapToGrid(X, step),
            MathHelper.SnapToGrid(Y, step),
            MathHelper.SnapToGrid(Z, step));

    /// <summary>
    /// Rotates this point about the z axis, keeping <see cref="Z"/>. Positive angles turn counter-clockwise when seen from +z.
    /// </summary>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <returns>The rotated point.</returns>
    public readonly Point3D RotateAboutZ(double degrees)
    {
        var rotated = ToPoint2D().Rotate(degrees);
        return new Point3D(rotated.X, rotated.Y, Z);
    }

    /// <summary>
    /// Rotates this point about an axis through the origin (Rodrigues' rotation formula).
    /// Positive angles turn counter-clockwise when seen from the tip of the axis looking towards the origin.
    /// </summary>
    /// <param name="axis">The direction of the rotation axis; it does not need to be normalized.</param>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <returns>The rotated point.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="axis"/> has no length.</exception>
    public readonly Point3D RotateAboutAxis(
        Point3D axis,
        double degrees)
    {
        var k = axis.Normalize();
        if (k.IsDefault)
        {
            throw new ArgumentException("The rotation axis must have a length.", nameof(axis));
        }

        var radians = MathHelper.DegreesToRadians(degrees);
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        return (this * cos) + (k.Cross(this) * sin) + (k * (k.Dot(this) * (1 - cos)));
    }

    /// <summary>
    /// Returns the point at a fraction of the way from this point to another point (linear interpolation).
    /// </summary>
    /// <param name="other">The point to move towards.</param>
    /// <param name="amount">The fraction: 0 returns this point, 1 returns <paramref name="other"/>; values outside [0, 1] extrapolate.</param>
    /// <returns>The interpolated point.</returns>
    public readonly Point3D Lerp(
        Point3D other,
        double amount)
        => this + ((other - this) * amount);

    /// <summary>
    /// Returns the projection of this point onto the xy plane (drops <see cref="Z"/>).
    /// </summary>
    /// <returns>A <see cref="Point2D"/> with the same X and Y.</returns>
    public readonly Point2D ToPoint2D()
        => new(X, Y);
}