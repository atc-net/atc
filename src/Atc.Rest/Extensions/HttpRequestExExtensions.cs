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
        /// The body is buffered and read from the start, and the stream is rewound afterwards so later readers
        /// (such as model binding) start from the beginning too. To read the body after model binding has read it,
        /// buffering must have been turned on before binding, e.g. with <c>request.EnableBuffering()</c> in a
        /// middleware: a server request body can only be read once, so an unbuffered body that has already been
        /// read cannot be read again.
        /// </remarks>
        /// <param name="encoding">The encoding to use for reading the stream. Defaults to UTF8 if not specified.</param>
        /// <returns>A task representing the asynchronous operation, containing the request body as a string.</returns>
        /// <exception cref="InvalidOperationException">
        /// The body was read before buffering was turned on, so fewer bytes are left than the request's Content-Length.
        /// </exception>
        public async Task<string> GetRawBodyStringAsync(
            Encoding? encoding = null)
        {
            ArgumentNullException.ThrowIfNull(request);

            var bytes = await request.GetRawBodyBytesAsync();
            using var stream = new MemoryStream(bytes, writable: false);
            using var reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }

        /// <summary>
        /// Retrieves the raw body as a byte array from the Request.Body stream.
        /// </summary>
        /// <remarks>
        /// The body is buffered and read from the start, and the stream is rewound afterwards so later readers
        /// (such as model binding) start from the beginning too. To read the body after model binding has read it,
        /// buffering must have been turned on before binding, e.g. with <c>request.EnableBuffering()</c> in a
        /// middleware: a server request body can only be read once, so an unbuffered body that has already been
        /// read cannot be read again.
        /// </remarks>
        /// <returns>A task representing the asynchronous operation, containing the request body as a byte array.</returns>
        /// <exception cref="InvalidOperationException">
        /// The body was read before buffering was turned on, so fewer bytes are left than the request's Content-Length.
        /// </exception>
        public async Task<byte[]> GetRawBodyBytesAsync()
        {
            ArgumentNullException.ThrowIfNull(request);

            var wasBuffered = request.Body.CanSeek;
            request.EnableBuffering();
            request.Body.Position = 0;

            using var ms = new MemoryStream(2048);
            await request.Body.CopyToAsync(ms, request.HttpContext.RequestAborted);
            request.Body.Position = 0;

            if (!wasBuffered &&
                request.ContentLength is { } contentLength &&
                ms.Length < contentLength)
            {
                throw new InvalidOperationException(
                    $"The request body was read before buffering was turned on: {ms.Length} of {contentLength} bytes are left. Call request.EnableBuffering() before model binding, e.g. in a middleware.");
            }

            return ms.ToArray();
        }
    }
}