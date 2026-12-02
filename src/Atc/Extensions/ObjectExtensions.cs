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
        public string GetTypeName()
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            return source.GetType().Name;
        }

        public string GetTypeFullName()
        {
            if (source is null)
            {
                throw new ArgumentNullException(nameof(source));
            }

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

    extension<T>(T source)
    {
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