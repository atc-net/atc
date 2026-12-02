// ReSharper disable once CheckNamespace
namespace Microsoft.OpenApi.Models;

/// <summary>
/// Extension methods for <see cref="OpenApiPaths"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class OpenApiPathsExtensions
{
    /// <param name="urlPaths">The <see cref="OpenApiPaths"/> collection to filter.</param>
    extension(OpenApiPaths urlPaths)
    {
        /// <summary>
        /// Retrieves all paths from the <see cref="OpenApiPaths"/> collection that start with the specified segment name.
        /// </summary>
        /// <param name="segmentName">The segment name to match at the beginning of paths.</param>
        /// <returns>A list of key-value pairs containing paths that start with the specified segment name.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="segmentName"/> is null.</exception>
        public List<KeyValuePair<string, OpenApiPathItem>> GetPathsStartingWithSegmentName(
            string segmentName)
        {
            if (segmentName is null)
            {
                throw new ArgumentNullException(nameof(segmentName));
            }

            return urlPaths
                .Where(x => x.IsPathStartingSegmentName(segmentName))
                .ToList();
        }
    }
}