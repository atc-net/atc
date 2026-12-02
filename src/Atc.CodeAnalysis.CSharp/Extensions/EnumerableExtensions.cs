// ReSharper disable once CheckNamespace
namespace Atc.CodeAnalysis.CSharp;

/// <summary>
/// Extension methods for <see cref="IEnumerable{T}"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class EnumerableExtensions
{
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="source">The elements to copy.</param>
    extension<T>(IEnumerable<T> source)
        where T : IEquatable<T>
    {
        /// <summary>
        /// Copies the elements into an <see cref="EquatableArray{T}"/>, so a model holding them compares by value
        /// in an incremental source generator pipeline.
        /// </summary>
        /// <returns>An <see cref="EquatableArray{T}"/> with the elements in the same order.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
        public EquatableArray<T> ToEquatableArray()
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            return new EquatableArray<T>(source.ToImmutableArray());
        }
    }
}