// ReSharper disable once CheckNamespace
namespace System.IO;

/// <summary>
/// Extensions for the <see cref="MemoryStream"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class MemoryStreamExtensions
{
    /// <param name="stream">The memory stream to convert.</param>
    extension(MemoryStream stream)
    {
        /// <summary>
        /// Converts the memory stream content to a string using the specified encoding.
        /// </summary>
        /// <param name="encoding">The encoding to use for the conversion. Defaults to <see cref="Encoding.UTF8"/> when <see langword="null"/>.</param>
        /// <returns>A string representation of the memory stream content.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public string ToString(Encoding? encoding = null)
        {
            ArgumentNullException.ThrowIfNull(stream);

            encoding ??= Encoding.UTF8;

            return encoding.GetString(stream.ToArray());
        }
    }
}