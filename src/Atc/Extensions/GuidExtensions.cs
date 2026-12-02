// ReSharper disable CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="Guid"/> struct.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class GuidExtensions
{
    /// <param name="value">The GUID value to convert.</param>
    extension(Guid value)
    {
        /// <summary>
        /// Converts a GUID to its lowercase string representation in the format "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx".
        /// </summary>
        /// <returns>A lowercase string representation of the GUID using the "D" format specifier (32 digits separated by hyphens).</returns>
        public string ToStringLower()
            => value.ToString("D");

        /// <summary>
        /// Converts a GUID to its uppercase string representation in the format "XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX".
        /// </summary>
        /// <returns>An uppercase string representation of the GUID using the "D" format specifier (32 digits separated by hyphens).</returns>
        public string ToStringUpper()
            => value
                .ToString("D")
                .ToUpperInvariant();
    }
}