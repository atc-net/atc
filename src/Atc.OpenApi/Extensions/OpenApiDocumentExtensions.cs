// ReSharper disable once CheckNamespace
namespace Microsoft.OpenApi.Models;

/// <summary>
/// Extension methods for <see cref="OpenApiDocument"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class OpenApiDocumentExtensions
{
    /// <param name="document">The <see cref="OpenApiDocument"/> to search.</param>
    extension(OpenApiDocument document)
    {
        /// <summary>
        /// Retrieves all paths from the <see cref="OpenApiDocument"/> that start with the specified base path segment name.
        /// The segment name is normalized to singular form before matching, and results are sorted alphabetically.
        /// </summary>
        /// <param name="basePathSegmentName">The base path segment name to filter paths by.</param>
        /// <returns>An ordered list of key-value pairs containing paths that start with the specified segment name.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="document"/> or <paramref name="basePathSegmentName"/> is null.</exception>
        public List<KeyValuePair<string, OpenApiPathItem>> GetPathsByBasePathSegmentName(
            string basePathSegmentName)
        {
            ArgumentNullException.ThrowIfNull(document);

            if (basePathSegmentName is null)
            {
                throw new ArgumentNullException(nameof(basePathSegmentName));
            }

            var startName = basePathSegmentName.EnsureSingular();
            return document.Paths
                .Where(x => x.IsPathStartingSegmentName(startName))
                .OrderBy(x => x.Key, StringComparer.Ordinal)
                .ToList();
        }
    }
}