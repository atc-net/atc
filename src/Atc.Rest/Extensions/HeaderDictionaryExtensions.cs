// ReSharper disable once CheckNamespace
namespace Microsoft.AspNetCore.Http;

/// <summary>
/// Extension methods for <see cref="IHeaderDictionary"/> to manage request correlation and identity headers.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HeaderDictionaryExtensions
{
    /// <param name="headers">The headers.</param>
    extension(IHeaderDictionary headers)
    {
        /// <summary>
        /// Gets the correlation ID from the header, or generates and adds a new one if not found.
        /// </summary>
        /// <returns>The correlation ID for the request.</returns>
        public string GetOrAddCorrelationId()
        {
            ArgumentNullException.ThrowIfNull(headers);

            if (headers.TryGetValue(WellKnownHttpHeaders.CorrelationId, out var header))
            {
                var value = header.FirstOrDefault();
                if (!string.IsNullOrEmpty(value) && IsValidCorrelationId(value))
                {
                    return value;
                }
            }

            return headers.AddCorrelationId(
                Guid
                    .NewGuid()
                    .ToString()
                    .ToUpperInvariant());
        }

        /// <summary>
        /// Adds a correlation ID to the header dictionary.
        /// </summary>
        /// <param name="correlationId">The correlation ID to add.</param>
        /// <returns>The correlation ID that was added.</returns>
        public string AddCorrelationId(string correlationId)
        {
            ArgumentNullException.ThrowIfNull(headers);

            headers[WellKnownHttpHeaders.CorrelationId] = correlationId;
            return correlationId;
        }

        /// <summary>
        /// Gets the request ID from the header, or generates and adds a new one if not found.
        /// </summary>
        /// <returns>The request ID for the request.</returns>
        public string? GetOrAddRequestId()
        {
            ArgumentNullException.ThrowIfNull(headers);

            if (headers.TryGetValue(WellKnownHttpHeaders.RequestId, out var header))
            {
                var value = header.FirstOrDefault();
                if (!string.IsNullOrEmpty(value) && IsSafeRequestId(value!))
                {
                    return value;
                }
            }

            var requestId = Guid
                .NewGuid()
                .ToStringUpper();
            headers[WellKnownHttpHeaders.RequestId] = requestId;
            return requestId;
        }

        /// <summary>
        /// Gets the on-behalf-of identity from the x-on-behalf-of header.
        /// </summary>
        /// <returns>The on-behalf-of identity if present; otherwise, null.</returns>
        /// <remarks>
        /// This header is used in scenarios where a service acts on behalf of a user or another service.
        /// </remarks>
        public string? GetCallingOnBehalfOfIdentity()
        {
            ArgumentNullException.ThrowIfNull(headers);

            return headers.TryGetValue(WellKnownHttpHeaders.OnBehalfOf, out var header)
                ? header.FirstOrDefault()
                : null;
        }
    }

    /// <summary>
    /// Validates that a correlation ID value is safe to use (GUID format, no control characters).
    /// </summary>
    private static bool IsValidCorrelationId(string value)
        => value.Length <= 68 &&
           !value.AsSpan().ContainsAny('\r', '\n') &&
           Guid.TryParse(value, out _);

    /// <summary>
    /// Validates that a request ID value is safe to echo and log: bounded length and free of
    /// CR/LF control characters, guarding against header-injection and log-forging. Unlike the
    /// correlation ID, a non-GUID format is permitted so legitimate upstream request IDs pass through.
    /// </summary>
    private static bool IsSafeRequestId(string value)
        => value.Length <= 128 &&
           !value.AsSpan().ContainsAny('\r', '\n');
}