namespace Atc.XUnit.Tests.XUnitTestTypes;

/// <summary>
/// A small value type used to check that the abstract-syntax-tree compliance scan recognizes calls on and with value types.
/// </summary>
/// <param name="X">The x component.</param>
/// <param name="Y">The y component.</param>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
public record struct ComplianceSampleVector(
    double X,
    double Y)
{
    /// <summary>
    /// Creates a vector from its components.
    /// </summary>
    /// <param name="offsetX">The x component.</param>
    /// <param name="offsetY">The y component.</param>
    /// <returns>The vector.</returns>
    public static ComplianceSampleVector Translate(
        double offsetX,
        double offsetY)
        => new(offsetX, offsetY);

    /// <summary>
    /// Returns a copy of a vector.
    /// </summary>
    /// <param name="offset">The vector to copy.</param>
    /// <returns>The copy.</returns>
    public static ComplianceSampleVector Translate(
        ComplianceSampleVector offset)
        => offset;

    /// <summary>
    /// Rotates the vector a quarter turn counter-clockwise for every 90 degrees.
    /// </summary>
    /// <param name="degrees">The rotation angle, a multiple of 90.</param>
    /// <returns>The rotated vector.</returns>
    public readonly ComplianceSampleVector Rotate(double degrees)
    {
        var result = this;

        for (var i = 0; i < (int)(degrees / 90) % 4; i++)
        {
            var rotatedX = -result.Y;
            var rotatedY = result.X;
            result = new ComplianceSampleVector(rotatedX, rotatedY);
        }

        return result;
    }

    /// <summary>
    /// Returns the distance to another vector.
    /// </summary>
    /// <param name="other">The other vector.</param>
    /// <returns>The distance.</returns>
    public readonly double DistanceTo(ComplianceSampleVector other)
        => System.Math.Sqrt(((other.X - X) * (other.X - X)) + ((other.Y - Y) * (other.Y - Y)));
}