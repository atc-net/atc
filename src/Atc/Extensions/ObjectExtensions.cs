// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="object"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ObjectExtensions
{
    /// <param name="source">The object to convert. Can be <see langword="null"/>.</param>
    extension(object source)
    {
        /// <summary>
        /// Copies the object into another type with the same shape by serializing it to JSON and reading that back as
        /// <typeparamref name="TTarget"/>, for example a DTO defined again in another assembly.
        /// </summary>
        /// <remarks>
        /// Properties are matched by their JSON names; properties the target does not have are dropped, and target
        /// properties missing from the source keep their defaults.
        /// </remarks>
        /// <typeparam name="TTarget">The type to copy into.</typeparam>
        /// <param name="options">The serializer options for both directions; the defaults when <see langword="null"/>.</param>
        /// <returns>The copy.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
        /// <exception cref="JsonException">The JSON of the source cannot be read as <typeparamref name="TTarget"/>.</exception>
        public TTarget MapViaJson<TTarget>(
            JsonSerializerOptions? options = null)
        {
            ArgumentNullException.ThrowIfNull(source);

            var json = JsonSerializer.Serialize(source, source.GetType(), options);
            return JsonSerializer.Deserialize<TTarget>(json, options)!;
        }

        public string GetTypeName()
        {
            ArgumentNullException.ThrowIfNull(source);

            return source.GetType().Name;
        }

        public string GetTypeFullName()
        {
            ArgumentNullException.ThrowIfNull(source);

            return source.GetType().FullName!;
        }

        public object? GetPropertyValue(string propertyName)
        {
            ArgumentNullException.ThrowIfNull(source);

            return source
                .GetType()
                .GetProperty(propertyName)?
                .GetValue(source, index: null);
        }

        /// <summary>
        /// Converts an object to its string representation with leading and trailing whitespace removed.
        /// </summary>
        /// <returns>A trimmed string representation of the object, or <see cref="string.Empty"/> if the source or its string representation is <see langword="null"/>.</returns>
        public string ToStringTrimmed()
        {
            if (source is null)
            {
                return string.Empty;
            }

            return source
                .ToString()?
                .Trim() ?? string.Empty;
        }
    }

    /// <param name="value">The object to convert. Can be <see langword="null"/>.</param>
    extension(object? value)
    {
        /// <summary>
        /// Converts an object to its string representation with normalized line endings.
        /// </summary>
        /// <returns>A string representation of the object with environment-specific line endings, or <see cref="string.Empty"/> if the value or its string representation is <see langword="null"/>.</returns>
        /// <remarks>This method ensures that all line endings in the resulting string are normalized to <see cref="Environment.NewLine"/>.</remarks>
        public string ToStringNormalized()
        {
            if (value is null)
            {
                return string.Empty;
            }

            var text = value.ToString();
            return text is null
                ? string.Empty
                : text.EnsureEnvironmentNewLines();
        }
    }

    /// <param name="source">The object to clone or compare.</param>
    extension<T>(T source)
    {
        /// <summary>
        /// Determines whether two objects have the same values, comparing their public properties and fields recursively
        /// rather than by reference or by the type's own <see cref="object.Equals(object)"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Simple values (numbers, strings, enums, dates, <see cref="Guid"/> and other <c>System</c> value types) are
        /// compared with <see cref="object.Equals(object)"/>. Other objects are compared property by property, so an
        /// entity whose <c>Equals</c> compares only its id still shows a changed name. Lists and arrays are compared
        /// item by item in order, sets regardless of order, and dictionaries by key. Files and directories are compared
        /// by full path. Objects of different runtime types are not equivalent. Reference cycles are safe; span
        /// properties are skipped. A property whose getter throws is a difference only when the other object's getter
        /// does not throw the same type of exception.
        /// </para>
        /// <para>
        /// An excluded name skips that property at every depth (e.g. <c>"ETag"</c>); a dotted path skips one
        /// property (e.g. <c>"Address.Modified"</c>).
        /// </para>
        /// </remarks>
        /// <param name="other">The object to compare with.</param>
        /// <param name="excludePropertyNames">Property names or paths to leave out of the comparison, such as <c>["ETag", "Address.Modified"]</c>; <see langword="null"/> compares every property.</param>
        /// <returns>
        /// <see langword="true"/> if no compared property differs, or both objects are <see langword="null"/>;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool IsEquivalentTo(
            T other,
            IEnumerable<string>? excludePropertyNames = null)
            => ObjectEquivalence.GetDifferences(source, other, excludePropertyNames, stopAtFirst: true).Count == 0;

        /// <summary>
        /// Gets the paths of the properties whose values differ between two objects, compared as
        /// <see cref="IsEquivalentTo{T}(T, T, IEnumerable{string}?)"/> compares them; for example to log what an update changed.
        /// </summary>
        /// <remarks>
        /// A nested property is written as a path, such as <c>Address.City</c>; a list item by its index, such as
        /// <c>Lines[2].Quantity</c>; and a dictionary entry by its key, such as <c>Settings[Theme]</c>. A list or set
        /// whose item count differs, or a set with an item the other lacks, is reported as a whole.
        /// </remarks>
        /// <param name="other">The object to compare with, typically the newer version.</param>
        /// <param name="excludePropertyNames">Property names or paths to leave out of the comparison, such as <c>["ETag", "Address.Modified"]</c>; <see langword="null"/> compares every property.</param>
        /// <returns>The paths of the differing properties, in declaration order; empty when the objects are equivalent.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="other"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="source"/> and <paramref name="other"/> have different runtime types.</exception>
        public IReadOnlyList<string> GetChangedPropertyNames(
            T other,
            IEnumerable<string>? excludePropertyNames = null)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(other);

            if (source.GetType() != other.GetType())
            {
                throw new ArgumentException(
                    $"Cannot compare a {source.GetType().Name} with a {other.GetType().Name}.",
                    nameof(other));
            }

            return ObjectEquivalence.GetDifferences(source, other, excludePropertyNames, stopAtFirst: false);
        }

        /// <summary>
        /// Creates a copy of the object.
        /// </summary>
        /// <param name="strategy">How to copy; <see cref="CloneStrategyType.Json"/> serializes and deserializes the object.</param>
        /// <returns>The copy.</returns>
        public T Clone(CloneStrategyType strategy = CloneStrategyType.Json)
        {
            switch (strategy)
            {
                case CloneStrategyType.None:
                case CloneStrategyType.Json:
                    var serialized = JsonSerializer.Serialize(source);
                    return JsonSerializer.Deserialize<T>(serialized)!;
                default:
                    throw new SwitchCaseDefaultException(strategy);
            }
        }
    }
}