// ReSharper disable once CheckNamespace
namespace Atc.CodeAnalysis.CSharp;

/// <summary>
/// Extension methods for <see cref="ImmutableArray{T}"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ImmutableArrayExtensions
{
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="source">The array to wrap.</param>
    extension<T>(ImmutableArray<T> source)
        where T : IEquatable<T>
    {
        /// <summary>
        /// Wraps the array in an <see cref="EquatableArray{T}"/> without copying it, so a model holding it compares by value
        /// in an incremental source generator pipeline. A default (uninitialized) array becomes empty.
        /// </summary>
        /// <returns>An <see cref="EquatableArray{T}"/> over the same elements.</returns>
        public EquatableArray<T> ToEquatableArray()
            => new(source);
    }
}