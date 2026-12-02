// ReSharper disable once CheckNamespace
// ReSharper disable GrammarMistakeInComment
namespace System;

/// <summary>
/// Extensions for the <see cref="bool"/> class.
/// </summary>
[SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class BooleanExtensions
{
    /// <param name="source">The nullable boolean source.</param>
    extension(bool? source)
    {
        /// <summary>
        /// Determines if the nullable boolean has a value and it is true.
        /// </summary>
        /// <returns><see langword="true" /> if the source has a value and it is true; otherwise, <see langword="false" />.</returns>
        public bool HasValueAndTrue()
            => source.HasValue &&
               source.Value;

        /// <summary>
        /// Determines if the nullable boolean has a value and it is false.
        /// </summary>
        /// <returns><see langword="true" /> if the source has a value and it is false; otherwise, <see langword="false" />.</returns>
        public bool HasValueAndFalse()
            => source.HasValue &&
               !source.Value;

        /// <summary>
        /// Determines if the nullable boolean does not have a value.
        /// </summary>
        /// <returns><see langword="true" /> if the source does not have a value; otherwise, <see langword="false" />.</returns>
        public bool HasNoValue()
            => !source.HasValue;

        /// <summary>
        /// Determines if the nullable boolean does not have a value or is true.
        /// </summary>
        /// <returns><see langword="true" /> if the source does not have a value or is true; otherwise, <see langword="false" />.</returns>
        public bool HasNoValueOrTrue()
            => !source.HasValue ||
               source.Value;

        /// <summary>
        /// Determines if the nullable boolean does not have a value or is false.
        /// </summary>
        /// <returns><see langword="true" /> if the source does not have a value or is false; otherwise, <see langword="false" />.</returns>
        public bool HasNoValueOrFalse()
            => !source.HasValue ||
               !source.Value;

        /// <summary>
        /// Converts the nullable boolean to an integer.
        /// </summary>
        /// <returns>1 if the source is true; otherwise, 0.</returns>
        public int ToInt()
            => source?.ToInt() ?? 0;

        /// <summary>
        /// Converts the nullable boolean to a <see cref="YesNoType"/>.
        /// </summary>
        /// <returns>
        /// <see cref="YesNoType.Yes"/> if the source is true;
        /// <see cref="YesNoType.No"/> if the source is false;
        /// <see cref="YesNoType.None"/> if the source is null.
        /// </returns>
        public YesNoType ToYesNoType()
            => source is null
                ? YesNoType.None
                : source.Value
                    ? YesNoType.Yes
                    : YesNoType.No;
    }

    /// <param name="a">The first nullable boolean.</param>
    extension(bool? a)
    {
        /// <summary>
        /// Determines whether the specified nullable booleans are equal.
        /// </summary>
        /// <param name="b">The second nullable boolean.</param>
        /// <returns><see langword="true" /> if both nullable booleans are equal; otherwise, <see langword="false" />.</returns>
        public bool IsEqual(bool? b)
            => a is null || b is null
                ? a is null && b is null
                : a == b;
    }

    /// <param name="source">The boolean source.</param>
    extension(bool source)
    {
        /// <summary>
        /// Converts the boolean to an integer.
        /// </summary>
        /// <returns>1 if the source is true; otherwise, 0.</returns>
        public int ToInt()
            => source
                ? 1
                : 0;

        /// <summary>
        /// Converts the boolean to a "Yes" or "No" string.
        /// </summary>
        /// <returns>"Yes" if the source is true; otherwise, "No".</returns>
        public string ToYesNoString()
            => source
                ? nameof(YesNoType.Yes)
                : nameof(YesNoType.No);

        /// <summary>
        /// Converts the boolean to a <see cref="YesNoType"/>.
        /// </summary>
        /// <returns><see cref="YesNoType.Yes"/> if the source is true; otherwise, <see cref="YesNoType.No"/>.</returns>
        public YesNoType ToYesNoType()
            => source
                ? YesNoType.Yes
                : YesNoType.No;
    }
}