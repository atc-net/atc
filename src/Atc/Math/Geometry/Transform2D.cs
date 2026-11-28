namespace Atc.Math.Geometry;

/// <summary>
/// Represents a 2-D affine transform (rotation, translation, mirroring and scaling) that can be combined and inverted,
/// for example to place a shape with a position and rotation, or to convert between screen and model coordinates.
/// </summary>
/// <param name="M11">The factor from x to the new x.</param>
/// <param name="M12">The factor from y to the new x.</param>
/// <param name="M21">The factor from x to the new y.</param>
/// <param name="M22">The factor from y to the new y.</param>
/// <param name="OffsetX">The translation added to the new x.</param>
/// <param name="OffsetY">The translation added to the new y.</param>
/// <remarks>
/// A point (x, y) maps to (M11 * x + M12 * y + OffsetX, M21 * x + M22 * y + OffsetY).
/// Angles use the mathematical convention (0 degrees along +x, increasing counter-clockwise).
/// Use <see cref="Identity"/> rather than <c>default(Transform2D)</c>, which maps every point to (0, 0).
/// </remarks>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public readonly record struct Transform2D(
    double M11,
    double M12,
    double M21,
    double M22,
    double OffsetX,
    double OffsetY)
{
    /// <summary>
    /// Gets the transform that leaves every point where it is.
    /// </summary>
    public static Transform2D Identity
        => new(1, 0, 0, 1, 0, 0);

    /// <summary>
    /// Gets the determinant of the linear part: 1 for a pure rotation, -1 for a mirror, 0 when the transform cannot be inverted.
    /// </summary>
    public double Determinant
        => (M11 * M22) - (M12 * M21);

    /// <summary>
    /// Gets a value indicating whether the transform mirrors shapes (turns left into right).
    /// </summary>
    public bool IsMirrored
        => Determinant < 0;

    /// <summary>
    /// Creates a transform that moves every point by an offset.
    /// </summary>
    /// <param name="offsetX">The distance to move along x.</param>
    /// <param name="offsetY">The distance to move along y.</param>
    /// <returns>The translation.</returns>
    public static Transform2D Translation(
        double offsetX,
        double offsetY)
        => new(1, 0, 0, 1, offsetX, offsetY);

    /// <summary>
    /// Creates a transform that moves every point by an offset.
    /// </summary>
    /// <param name="offset">The offset to move by.</param>
    /// <returns>The translation.</returns>
    public static Transform2D Translation(Point2D offset)
        => Translation(offset.X, offset.Y);

    /// <summary>
    /// Creates a transform that rotates about the origin; positive angles turn counter-clockwise.
    /// </summary>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <returns>The rotation.</returns>
    public static Transform2D Rotation(double degrees)
    {
        var radians = MathHelper.DegreesToRadians(degrees);
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        return new Transform2D(cos, -sin, sin, cos, 0, 0);
    }

    /// <summary>
    /// Creates a transform that rotates about a pivot point; positive angles turn counter-clockwise.
    /// </summary>
    /// <param name="degrees">The rotation angle, in degrees.</param>
    /// <param name="pivot">The point to rotate about.</param>
    /// <returns>The rotation.</returns>
    public static Transform2D Rotation(
        double degrees,
        Point2D pivot)
        => Translation(-pivot).Then(Rotation(degrees)).Then(Translation(pivot));

    /// <summary>
    /// Creates a transform that scales along the axes; a negative factor also mirrors.
    /// </summary>
    /// <param name="scaleX">The factor along x.</param>
    /// <param name="scaleY">The factor along y.</param>
    /// <returns>The scaling.</returns>
    public static Transform2D Scale(
        double scaleX,
        double scaleY)
        => new(scaleX, 0, 0, scaleY, 0, 0);

    /// <summary>
    /// Creates a transform that mirrors across a line through the origin.
    /// </summary>
    /// <param name="axisDegrees">The direction of the mirror line, in degrees (0 mirrors across the x axis, 90 across the y axis).</param>
    /// <returns>The mirroring.</returns>
    public static Transform2D Mirror(double axisDegrees)
    {
        var radians = MathHelper.DegreesToRadians(2 * axisDegrees);
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        return new Transform2D(cos, sin, sin, -cos, 0, 0);
    }

    /// <summary>
    /// Creates a transform that mirrors across a line through a point.
    /// </summary>
    /// <param name="linePoint">A point on the mirror line.</param>
    /// <param name="axisDegrees">The direction of the mirror line, in degrees.</param>
    /// <returns>The mirroring.</returns>
    public static Transform2D Mirror(
        Point2D linePoint,
        double axisDegrees)
        => Translation(-linePoint).Then(Mirror(axisDegrees)).Then(Translation(linePoint));

    /// <summary>
    /// Creates the transform that places a shape: first rotate it about the origin, then move it to a position.
    /// </summary>
    /// <param name="rotationDegrees">The rotation angle, in degrees.</param>
    /// <param name="translation">Where the origin of the shape ends up.</param>
    /// <returns>The combined transform.</returns>
    public static Transform2D FromRotationAndTranslation(
        double rotationDegrees,
        Point2D translation)
        => Rotation(rotationDegrees).Then(Translation(translation));

    /// <summary>
    /// Combines this transform with another one that is applied afterwards.
    /// </summary>
    /// <param name="next">The transform to apply after this one.</param>
    /// <returns>A transform equal to applying this transform and then <paramref name="next"/>.</returns>
    public Transform2D Then(Transform2D next)
        => new(
            (next.M11 * M11) + (next.M12 * M21),
            (next.M11 * M12) + (next.M12 * M22),
            (next.M21 * M11) + (next.M22 * M21),
            (next.M21 * M12) + (next.M22 * M22),
            (next.M11 * OffsetX) + (next.M12 * OffsetY) + next.OffsetX,
            (next.M21 * OffsetX) + (next.M22 * OffsetY) + next.OffsetY);

    /// <summary>
    /// Transforms a point (rotation, scaling, mirroring and translation).
    /// </summary>
    /// <param name="point">The point to transform.</param>
    /// <returns>The transformed point.</returns>
    public Point2D Apply(Point2D point)
        => new(
            (M11 * point.X) + (M12 * point.Y) + OffsetX,
            (M21 * point.X) + (M22 * point.Y) + OffsetY);

    /// <summary>
    /// Transforms a direction or offset vector: like <see cref="Apply(Point2D)"/> but without the translation.
    /// </summary>
    /// <param name="vector">The vector to transform.</param>
    /// <returns>The transformed vector.</returns>
    public Point2D ApplyToVector(Point2D vector)
        => new(
            (M11 * vector.X) + (M12 * vector.Y),
            (M21 * vector.X) + (M22 * vector.Y));

    /// <summary>
    /// Transforms a heading, for example the direction of travel at the end of a shape.
    /// </summary>
    /// <param name="headingDegrees">The heading, in degrees.</param>
    /// <returns>The transformed heading in the range [0, 360).</returns>
    public double ApplyToHeading(double headingDegrees)
    {
        var direction = ApplyToVector(CoordinateSystem.CartesianHelper.DirectionFromDegrees(headingDegrees));
        return MathHelper.Atan2Degrees(direction.Y, direction.X);
    }

    /// <summary>
    /// Tries to create the transform that undoes this one.
    /// </summary>
    /// <param name="inverse">When this method returns <see langword="true"/>, the inverse transform; otherwise, <see cref="Identity"/>.</param>
    /// <returns><see langword="true"/> if the transform can be inverted; <see langword="false"/> if it collapses shapes to a line or a point.</returns>
    public bool TryInvert(out Transform2D inverse)
    {
        var determinant = Determinant;
        var scale = System.Math.Max(
            System.Math.Max(System.Math.Abs(M11), System.Math.Abs(M12)),
            System.Math.Max(System.Math.Abs(M21), System.Math.Abs(M22)));
        if (!(System.Math.Abs(determinant) > 1e-12 * scale * scale))
        {
            inverse = Identity;
            return false;
        }

        var i11 = M22 / determinant;
        var i12 = -M12 / determinant;
        var i21 = -M21 / determinant;
        var i22 = M11 / determinant;
        inverse = new Transform2D(
            i11,
            i12,
            i21,
            i22,
            -((i11 * OffsetX) + (i12 * OffsetY)),
            -((i21 * OffsetX) + (i22 * OffsetY)));
        return true;
    }

    /// <summary>
    /// Returns the transform that undoes this one.
    /// </summary>
    /// <returns>The inverse transform.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the transform cannot be inverted (its <see cref="Determinant"/> is 0).</exception>
    public Transform2D Invert()
        => TryInvert(out var inverse)
            ? inverse
            : throw new InvalidOperationException("The transform cannot be inverted because its determinant is zero.");
}