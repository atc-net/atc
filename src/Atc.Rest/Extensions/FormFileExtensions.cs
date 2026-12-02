// ReSharper disable CheckNamespace
namespace Microsoft.AspNetCore.Http;

/// <summary>
/// Extension methods for <see cref="IFormFile"/> to simplify file handling in ASP.NET Core.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class FormFileExtensions
{
    /// <param name="formFile">The form file to convert.</param>
    extension(IFormFile formFile)
    {
        /// <summary>
        /// Converts an uploaded form file to a byte array.
        /// </summary>
        /// <returns>A task representing the asynchronous operation, containing the file contents as a byte array.</returns>
        public Task<byte[]> GetBytes()
        {
            ArgumentNullException.ThrowIfNull(formFile);

            return GetBytesInternalAsync(formFile);
        }
    }

    private static async Task<byte[]> GetBytesInternalAsync(IFormFile formFile)
    {
        await using var memoryStream = new MemoryStream();
        await formFile.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }
}