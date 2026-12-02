// ReSharper disable once CheckNamespace
namespace Swashbuckle.AspNetCore.SwaggerGen;

/// <summary>
/// Extension methods for <see cref="SwaggerGenOptions"/> to apply common operation filters.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class SwaggerGenOptionsExtensions
{
    /// <param name="options">The <see cref="SwaggerGenOptions"/> instance.</param>
    extension(SwaggerGenOptions options)
    {
        /// <summary>
        /// Applies API versioning filters to Swagger generation, including operation and document filters.
        /// Removes any existing <see cref="ApiVersionOperationFilter"/> before adding the custom one.
        /// </summary>
        public void ApplyApiVersioningFilters()
        {
            ArgumentNullException.ThrowIfNull(options);

            options.OperationFilterDescriptors.RemoveAll(f => typeof(ApiVersionOperationFilter).IsAssignableFrom(f.Type));
            options.OperationFilter<ApiVersionOperationFilter>();
            options.DocumentFilter<ApiVersionDocumentFilter>();
        }

        /// <summary>
        /// Adds default 401 and 403 response codes to operations that require authorization.
        /// </summary>
        public void DefaultResponseForSecuredOperations()
            => options.OperationFilter<AuthorizeResponseOperationFilter>();

        /// <summary>
        /// Adds a default response with <see cref="ProblemDetails"/> schema for operations that don't have one.
        /// </summary>
        public void TreatBadRequestAsDefaultResponse()
            => options.OperationFilter<DefaultResponseOperationFilter>();
    }
}