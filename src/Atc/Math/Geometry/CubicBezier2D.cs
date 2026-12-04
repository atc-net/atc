namespace Atc.Math.Geometry;

/// <summary>
/// Represents a cubic Bézier curve in 2-D space, for example a free-form curve drawn by a user.
/// </summary>
/// <param name="P0">The start point.</param>
/// <param name="P1">The first control point; the curve leaves <paramref name="P0"/> towards it.</param>
/// <param name="P2">The second control point; the curve arrives at <paramref name="P3"/> from its direction.</param>
/// <param name="P3">The end point.</param>
/// <remarks>
/// The curve parameter t runs from 0 at <paramref name="P0"/> to 1 at <paramref name="P3"/>. It is not proportional to the distance along the curve.
/// </remarks>
[Serializable]
[StructLayout(LayoutKind.Auto)]
public record struct CubicBezier2D(
    Point2D P0,
    Point2D P1,
    Point2D P2,
    Point2D P3)
{
    private static readonly double[] GaussAbscissas =
    [
        -0.9061798459386640,
        -0.5384693101056831,
        0.0,
        0.5384693101056831,
        0.9061798459386640,
    ];

    private static readonly double[] GaussWeights =
    [
        0.2369268850561891,
        0.4786286704993665,
        0.5688888888888889,
        0.4786286704993665,
        0.2369268850561891,
    ];

    /// <summary>
    /// Gets the smallest axis-aligned box that contains the curve (not just its control points).
    /// </summary>
    public readonly BoundingBox2D Bounds
    {
        get
        {
            var box = BoundingBox2D.Of(P0, P3);

            foreach (var t in GetExtremaParameters(P0.X, P1.X, P2.X, P3.X))
            {
                box = box.Include(PointAt(t));
            }

            foreach (var t in GetExtremaParameters(P0.Y, P1.Y, P2.Y, P3.Y))
            {
                box = box.Include(PointAt(t));
            }

            return box;
        }
    }

    /// <summary>
    /// Returns the point on the curve at a parameter value.
    /// </summary>
    /// <param name="t">The curve parameter: 0 returns <see cref="P0"/>, 1 returns <see cref="P3"/>.</param>
    /// <returns>The point on the curve.</returns>
    public readonly Point2D PointAt(double t)
    {
        var u = 1 - t;
        return (P0 * (u * u * u)) +
               (P1 * (3 * u * u * t)) +
               (P2 * (3 * u * t * t)) +
               (P3 * (t * t * t));
    }

    /// <summary>
    /// Returns the derivative of the curve at a parameter value; it points in the direction of travel.
    /// </summary>
    /// <param name="t">The curve parameter, from 0 to 1.</param>
    /// <returns>The tangent vector (not normalized); its length is the speed along the curve per unit of t.</returns>
    public readonly Point2D TangentAt(double t)
    {
        var u = 1 - t;
        return (((P1 - P0) * (u * u)) +
                ((P2 - P1) * (2 * u * t)) +
                ((P3 - P2) * (t * t))) * 3;
    }

    /// <summary>
    /// Returns the direction of travel at a parameter value, in degrees (0 degrees along +x, increasing counter-clockwise).
    /// </summary>
    /// <param name="t">The curve parameter, from 0 to 1.</param>
    /// <returns>
    /// The heading in the range [0, 360). Where the tangent has no length (a control point on top of an end point),
    /// the heading from <see cref="P0"/> to <see cref="P3"/> is returned.
    /// </returns>
    public readonly double HeadingAt(double t)
    {
        var tangent = TangentAt(t);
        return tangent.LengthSquared > 0
            ? MathHelper.Atan2Degrees(tangent.Y, tangent.X)
            : CoordinateSystem.CartesianHelper.HeadingDegrees(P0, P3);
    }

    /// <summary>
    /// Returns the length of the curve, using Gauss-Legendre quadrature.
    /// </summary>
    /// <param name="segments">The number of pieces the curve is split into for the integration; more is more accurate. Must be at least 1.</param>
    /// <returns>The length of the curve.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="segments"/> is less than 1.</exception>
    public readonly double Length(int segments = 16)
    {
        if (segments < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(segments), segments, "The number of segments must be at least 1.");
        }

        var length = 0.0;
        var width = 1.0 / segments;

        for (var segment = 0; segment < segments; segment++)
        {
            var middle = (segment + 0.5) * width;

            for (var i = 0; i < GaussAbscissas.Length; i++)
            {
                var t = middle + (GaussAbscissas[i] * width / 2);
                length += GaussWeights[i] * TangentAt(t).Length * width / 2;
            }
        }

        return length;
    }

    /// <summary>
    /// Splits the curve in two at a parameter value (de Casteljau's algorithm). Together the two parts trace exactly the same curve.
    /// </summary>
    /// <param name="t">The curve parameter to split at, from 0 to 1.</param>
    /// <returns>The part from <see cref="P0"/> to the split point and the part from the split point to <see cref="P3"/>.</returns>
    public readonly (CubicBezier2D First, CubicBezier2D Second) Split(double t)
    {
        var p01 = P0.Lerp(P1, t);
        var p12 = P1.Lerp(P2, t);
        var p23 = P2.Lerp(P3, t);
        var p012 = p01.Lerp(p12, t);
        var p123 = p12.Lerp(p23, t);
        var split = p012.Lerp(p123, t);
        return (new CubicBezier2D(P0, p01, p012, split), new CubicBezier2D(split, p123, p23, P3));
    }

    private static IEnumerable<double> GetExtremaParameters(
        double v0,
        double v1,
        double v2,
        double v3)
    {
        // The derivative is 3 * (a t² + b t + c); its roots in (0, 1) are where the coordinate has a minimum or maximum.
        var a = -v0 + (3 * v1) - (3 * v2) + v3;
        var b = 2 * (v0 - (2 * v1) + v2);
        var c = v1 - v0;

        var roots = new List<double>();

        if (System.Math.Abs(a) < 1e-12)
        {
            if (System.Math.Abs(b) > 1e-12)
            {
                roots.Add(-c / b);
            }
        }
        else
        {
            var discriminant = (b * b) - (4 * a * c);
            if (discriminant >= 0)
            {
                var root = System.Math.Sqrt(discriminant);
                roots.Add((-b + root) / (2 * a));
                roots.Add((-b - root) / (2 * a));
            }
        }

        return roots.Where(t => t > 0 && t < 1);
    }
}