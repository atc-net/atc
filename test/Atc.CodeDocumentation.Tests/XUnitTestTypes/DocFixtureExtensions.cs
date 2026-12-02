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

    /// <param name="values">The fixture values.</param>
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

#pragma warning disable CS1571, SA1612 // Duplicate param tag on purpose: the generator must cope with it
    /// <summary>
    /// Duplicate param summary.
    /// </summary>
    /// <param name="text">The first text description.</param>
    /// <param name="text">The second text description.</param>
    /// <returns>The text length.</returns>
    public static int Measure(this string text)
        => text.Length;
#pragma warning restore CS1571, SA1612

    /// <param name="numbers">The fixture numbers.</param>
    extension(IEnumerable<int> numbers)
    {
        /// <summary>
        /// Count all summary.
        /// </summary>
        /// <returns>The number of fixture numbers.</returns>
        public int CountAll()
            => numbers.Count();
    }
}