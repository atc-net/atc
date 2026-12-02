// ReSharper disable once CheckNamespace
namespace Microsoft.AspNetCore.Http;

/// <summary>
/// Extension methods for <see cref="HttpContext"/> to retrieve request correlation identifiers.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HttpContextExExtensions
{
    /// <param name="context">The HTTP context.</param>
    extension(HttpContext context)
    {
        /// <summary>
        /// Gets the correlation ID from the request headers.
        /// </summary>
        /// <returns>The correlation ID if present in the request headers; otherwise, null.</returns>
        public string? GetCorrelationId()
        {
            ArgumentNullException.ThrowIfNull(context);

            return context.Request.Headers.TryGetValue(WellKnownHttpHeaders.CorrelationId, out var header)
                ? header.FirstOrDefault()
                : null;
        }

        /// <summary>
        /// Gets the request ID from the request headers.
        /// </summary>
        /// <returns>The request ID if present in the request headers; otherwise, null.</returns>
        public string? GetRequestId()
        {
            ArgumentNullException.ThrowIfNull(context);

            return context.Request.Headers.TryGetValue(WellKnownHttpHeaders.RequestId, out var header)
                ? header.FirstOrDefault()
                : null;
        }
    }
}