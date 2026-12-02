// ReSharper disable once CheckNamespace
namespace Microsoft.OpenApi.Models;

/// <summary>
/// Extension methods for <see cref="OpenApiMediaType"/> dictionaries.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class OpenApiMediaTypeExtensions
{
    /// <param name="content">The dictionary of media types and their schemas.</param>
    extension(IDictionary<string, OpenApiMediaType> content)
    {
        /// <summary>
        /// Retrieves the <see cref="OpenApiSchema"/> from the content dictionary for the specified content type.
        /// </summary>
        /// <param name="contentType">The content type to retrieve the schema for. Defaults to application/json.</param>
        /// <returns>The <see cref="OpenApiSchema"/> for the specified content type, or null if not found.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="content"/> is null.</exception>
        public OpenApiSchema? GetSchema(
            string contentType = MediaTypeNames.Application.Json)
        {
            ArgumentNullException.ThrowIfNull(content);

            var (key, value) = content.FirstOrDefault(x => string.Equals(x.Key, contentType, StringComparison.Ordinal));
            return key is null
                ? null
                : value.Schema;
        }

        /// <summary>
        /// Retrieves the <see cref="OpenApiSchema"/> from the first media type in the content dictionary.
        /// </summary>
        /// <returns>The <see cref="OpenApiSchema"/> from the first media type, or null if the dictionary is empty.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="content"/> is null.</exception>
        public OpenApiSchema? GetSchemaByFirstMediaType()
        {
            if (content is null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            var (key, value) = content.FirstOrDefault();
            return key is null
                ? null
                : value.Schema;
        }
    }
}