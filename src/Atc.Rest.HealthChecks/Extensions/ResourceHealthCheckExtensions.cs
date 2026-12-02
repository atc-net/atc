namespace Atc.Rest.HealthChecks.Extensions;

/// <summary>
/// Extension methods for <see cref="ResourceHealthCheck"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ResourceHealthCheckExtensions
{
    /// <param name="resourceHealthCheck">The collection of resource health checks to convert.</param>
    extension(IEnumerable<ResourceHealthCheck> resourceHealthCheck)
    {
        /// <summary>
        /// Converts a collection of resource health checks to a read-only dictionary.
        /// </summary>
        /// <returns>A read-only dictionary where keys are resource names and values are anonymous objects containing status, duration, and description.</returns>
        public IReadOnlyDictionary<string, object> ToIReadOnlyDictionary()
            => resourceHealthCheck
                .GroupBy(e => e.Name, StringComparer.Ordinal)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var e = g.First();
                        return (object)new
                        {
                            e.Status,
                            e.Duration,
                            e.Description,
                        };
                    },
                    StringComparer.Ordinal);
    }
}