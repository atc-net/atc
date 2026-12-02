namespace Atc.Rest.HealthChecks.Extensions;

/// <summary>
/// Extension methods for <see cref="HealthReportEntry"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HealthReportEntryExtensions
{
    /// <param name="kvp">The key-value pair containing the health check name and entry details.</param>
    extension(KeyValuePair<string, HealthReportEntry> kvp)
    {
        /// <summary>
        /// Converts a key-value pair of health report entry to a <see cref="HealthCheck"/> instance.
        /// </summary>
        /// <param name="includeExceptionDetails">
        /// When <see langword="true"/>, copies <c>entry.Exception?.Message</c> into
        /// <see cref="HealthCheck.ExceptionMessage"/>. Defaults to <see langword="false"/> because
        /// raw exception messages can leak sensitive information (connection strings, file paths,
        /// internal hostnames) to untrusted callers.
        /// </param>
        /// <returns>A <see cref="HealthCheck"/> instance representing the health report entry.</returns>
        public HealthCheck ToHealthCheck(bool includeExceptionDetails = false)
        {
            var entry = kvp.Value;

            var data = entry.Data.Count > 0
                ? SanitizeData(entry.Data)
                : null;

            var exceptionMessage = includeExceptionDetails
                ? entry.Exception?.Message
                : null;

            return new HealthCheck(
                Name: kvp.Key,
                Status: entry.Status,
                Duration: entry.Duration,
                Description: entry.Description,
                ExceptionMessage: exceptionMessage,
                Data: data);
        }
    }

    /// <param name="entries">The dictionary of health report entries to convert.</param>
    extension(IReadOnlyDictionary<string, HealthReportEntry> entries)
    {
        /// <summary>
        /// Converts a collection of health report entries to a list of <see cref="HealthCheck"/> instances.
        /// </summary>
        /// <param name="includeExceptionDetails">
        /// When <see langword="true"/>, copies <c>entry.Exception?.Message</c> into
        /// <see cref="HealthCheck.ExceptionMessage"/> for each entry. Defaults to
        /// <see langword="false"/> for security; see <see cref="ToHealthCheck"/> for details.
        /// </param>
        /// <returns>A list of <see cref="HealthCheck"/> instances.</returns>
        public IList<HealthCheck> ToHealthChecks(
            bool includeExceptionDetails = false)
            => entries
                .Select(kvp => kvp.ToHealthCheck(includeExceptionDetails))
                .ToList();
    }

    private static IReadOnlyDictionary<string, object> SanitizeData(
        IReadOnlyDictionary<string, object> data)
        => data.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value switch
            {
                null => (object)string.Empty,
                Exception ex => ex.Message,
                string s => s,
                _ => kvp.Value.ToString() ?? string.Empty,
            },
            StringComparer.Ordinal);
}