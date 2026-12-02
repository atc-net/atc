// ReSharper disable once CheckNamespace
namespace Atc.Rest.AwesomeAssertions;

/// <summary>
/// Extensions for AwesomeAssertions that make testing Atc Rest handlers easier.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ResultBaseExtensions
{
    /// <param name="subject">The subject to assert against.</param>
    extension(ResultBase subject)
    {
        /// <summary>
        /// Returns an <see cref="ResultAssertions"/> object that can be used
        /// to assert the current <paramref name="subject"/>.
        /// </summary>
        /// <returns>A <see cref="ResultAssertions"/>.</returns>
        public ResultAssertions Should()
            => new(subject, AssertionChain.GetOrCreate());
    }
}