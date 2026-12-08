namespace Atc.XUnit.Tests.XUnitTestTypes;

/// <summary>
/// Extension methods with an <c>out</c> parameter after other parameters, used to check that the
/// abstract-syntax-tree compliance scan matches their calls.
/// </summary>
[SuppressMessage("Design", "CA1034:Nested types should not be visible", Justification = "False positive on extension blocks.")]
public static class ComplianceSampleVectorExtensions
{
    /// <param name="vector">The vector to scale.</param>
    extension(ComplianceSampleVector vector)
    {
        /// <summary>
        /// Scales the vector, unless <paramref name="factor"/> is zero.
        /// </summary>
        /// <param name="factor">The scale factor.</param>
        /// <param name="result">The scaled vector, or the vector itself when <paramref name="factor"/> is zero.</param>
        /// <returns><see langword="true"/> if the vector was scaled; otherwise, <see langword="false"/>.</returns>
        public bool TryScale(
            double factor,
            out ComplianceSampleVector result)
        {
            result = factor == 0
                ? vector
                : new ComplianceSampleVector(vector.X * factor, vector.Y * factor);
            return factor != 0;
        }

        /// <summary>
        /// Moves the vector along the x axis, unless that would make x negative and <paramref name="clamp"/> is not set.
        /// </summary>
        /// <param name="offset">The distance to move.</param>
        /// <param name="result">The moved vector.</param>
        /// <param name="clamp">if set to <see langword="true"/>, a negative x becomes zero instead of failing.</param>
        /// <returns><see langword="true"/> if the vector was moved; otherwise, <see langword="false"/>.</returns>
        public bool TryShift(
            double offset,
            out ComplianceSampleVector result,
            bool clamp = false)
        {
            var x = vector.X + offset;
            result = new ComplianceSampleVector(clamp && x < 0 ? 0 : x, vector.Y);
            return x >= 0 || clamp;
        }
    }
}