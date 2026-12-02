namespace Atc.CodeDocumentation.Tests.XUnitTestTypes;

/// <summary>
/// Fixture for the markdown generator: a classic extension method and a same-named
/// extension-block member, so the generator must tell the overloads apart.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class DocFixtureExtensions
{
    /// <summary>
    /// Single value overload summary.
    /// </summary>
    /// <param name="value">The single value.</param>
    /// <returns>The single value result.</returns>
    public static int Describe(this int value)
        => value;

    extension(IEnumerable<int> values)
    {
        /// <summary>
        /// Collection overload summary.
        /// </summary>
        /// <param name="factor">The collection factor.</param>
        /// <returns>The collection result.</returns>
        public int Describe(int factor)
            => values.Sum() * factor;
    }
}