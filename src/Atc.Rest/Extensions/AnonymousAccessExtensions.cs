// ReSharper disable once CheckNamespace
namespace Microsoft.AspNetCore.Http;

/// <summary>
/// Extension methods for configuring anonymous access in development environments.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class AnonymousAccessExtensions
{
    /// <param name="services">The service collection.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers an authorization handler that allows anonymous access to all endpoints in Development mode.
        /// </summary>
        /// <returns>The service collection for method chaining.</returns>
        public IServiceCollection AddAnonymousAccessForDevelopment()
        {
            services.AddSingleton<IAuthorizationHandler, AllowAnonymousAccessForDevelopmentHandler>();
            return services;
        }
    }
}