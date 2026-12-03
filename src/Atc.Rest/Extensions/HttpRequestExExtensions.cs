// ReSharper disable CheckNamespace
namespace Microsoft.AspNetCore.Http;

/// <summary>
/// Extension methods for <see cref="HttpRequest"/> to retrieve raw request body content.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HttpRequestExExtensions
{
    /// <param name="request">The HTTP request instance.</param>
    extension(HttpRequest request)
    {
        /// <summary>
        /// Retrieves the raw body as a string from the Request.Body stream.
        /// </summary>
        /// <remarks>
        /// The body is buffered and read from the start, so this also works after model binding has read it,
        /// and the stream is rewound afterwards so later readers start from the beginning too.
        /// </remarks>
        /// <param name="encoding">The encoding to use for reading the stream. Defaults to UTF8 if not specified.</param>
        /// <returns>A task representing the asynchronous operation, containing the request body as a string.</returns>
        public async Task<string> GetRawBodyStringAsync(
            Encoding? encoding = null)
        {
            ArgumentNullException.ThrowIfNull(request);

            encoding ??= Encoding.UTF8;

            // Allow the body to be read more than once so downstream model binding still works,
            // and start from the beginning in case model binding has already read it.
            request.EnableBuffering();
            request.Body.Position = 0;

            string body;
            using (var reader = new StreamReader(request.Body, encoding, leaveOpen: true))
            {
                body = await reader.ReadToEndAsync();
            }

            // Rewind so subsequent reads (e.g. model binding) start from the beginning.
            request.Body.Position = 0;

            return body;
        }

        /// <summary>
        /// Retrieves the raw body as a byte array from the Request.Body stream.
        /// </summary>
        /// <remarks>
        /// The body is buffered and read from the start, so this also works after model binding has read it,
        /// and the stream is rewound afterwards so later readers start from the beginning too.
        /// </remarks>
        /// <returns>A task representing the asynchronous operation, containing the request body as a byte array.</returns>
        public async Task<byte[]> GetRawBodyBytesAsync()
        {
            ArgumentNullException.ThrowIfNull(request);

            request.EnableBuffering();
            request.Body.Position = 0;

            using var ms = new MemoryStream(2048);
            await request.Body.CopyToAsync(ms);

            request.Body.Position = 0;
            return ms.ToArray();
        }
    }
}