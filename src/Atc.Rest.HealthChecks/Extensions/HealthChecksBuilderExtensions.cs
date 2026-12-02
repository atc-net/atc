// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Extension methods for <see cref="IHealthChecksBuilder"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HealthChecksBuilderExtensions
{
    /// <param name="builder">The health checks builder.</param>
    extension(IHealthChecksBuilder builder)
    {
        /// <summary>
        /// Publishes the health check results as metrics with <see cref="MetricsHealthCheckPublisher"/>
        /// (meter <see cref="MetricsHealthCheckPublisher.MeterName"/>). Calling it more than once registers the publisher once.
        /// </summary>
        /// <returns>The <paramref name="builder"/>, for chaining.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
        public IHealthChecksBuilder AddMetricsPublisher()
        {
            ArgumentNullException.ThrowIfNull(builder);

            builder.Services.AddMetrics();
            builder.Services.TryAddEnumerable(
                ServiceDescriptor.Singleton<IHealthCheckPublisher, MetricsHealthCheckPublisher>());

            return builder;
        }
    }
}