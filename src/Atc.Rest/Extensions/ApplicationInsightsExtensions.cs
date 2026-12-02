// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for configuring Application Insights telemetry.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ApplicationInsightsExtensions
{
    /// <param name="services">The service collection.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers telemetry initializers for enriching Application Insights telemetry with request context information.
        /// </summary>
        /// <returns>The service collection for method chaining.</returns>
        /// <remarks>
        /// This method registers the following telemetry initializers:
        /// <list type="bullet">
        /// <item><see cref="CallingIdentityTelemetryInitializer"/> - Adds calling identity and request correlation IDs to telemetry.</item>
        /// <item><see cref="Accept4xxResponseAsSuccessInitializer"/> - Treats certain 4xx responses (BadRequest, NotFound) as successful requests.</item>
        /// </list>
        /// </remarks>
        public IServiceCollection AddCallingIdentityTelemetryInitializer()
        {
            services.AddSingleton<ITelemetryInitializer, CallingIdentityTelemetryInitializer>();
            services.AddSingleton<ITelemetryInitializer, Accept4xxResponseAsSuccessInitializer>();
            return services;
        }
    }
}