#if NET
// ReSharper disable once CheckNamespace
namespace System.Diagnostics.Metrics;

/// <summary>
/// Extensions for <see cref="Histogram{T}"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HistogramExtensions
{
    /// <param name="histogram">The histogram that receives the duration, in seconds.</param>
    extension(Histogram<double> histogram)
    {
        /// <summary>
        /// Starts measuring an operation; the duration is recorded in seconds when the returned scope is disposed.
        /// </summary>
        /// <example>
        /// <code>
        /// using var scope = requestDuration.MeasureDuration(new KeyValuePair&lt;string, object?&gt;("operation", "import"));
        /// try
        /// {
        ///     await ImportAsync();
        /// }
        /// catch (Exception ex)
        /// {
        ///     scope.SetError(ex);
        ///     throw;
        /// }
        /// </code>
        /// </example>
        /// <param name="tags">Tags to record with the duration; more can be added with <see cref="DurationScope.SetTag"/>.</param>
        /// <returns>The scope to dispose when the operation ends.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="histogram"/> is <see langword="null"/>.</exception>
        public DurationScope MeasureDuration(
            params ReadOnlySpan<KeyValuePair<string, object?>> tags)
            => histogram.MeasureDuration(TimeProvider.System, tags);

        /// <summary>
        /// Starts measuring an operation with the given clock; the duration is recorded in seconds when the returned
        /// scope is disposed.
        /// </summary>
        /// <param name="timeProvider">The clock that measures the duration; a fake clock in tests.</param>
        /// <param name="tags">Tags to record with the duration; more can be added with <see cref="DurationScope.SetTag"/>.</param>
        /// <returns>The scope to dispose when the operation ends.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="histogram"/> or <paramref name="timeProvider"/> is <see langword="null"/>.</exception>
        public DurationScope MeasureDuration(
            TimeProvider timeProvider,
            params ReadOnlySpan<KeyValuePair<string, object?>> tags)
        {
            ArgumentNullException.ThrowIfNull(histogram);
            ArgumentNullException.ThrowIfNull(timeProvider);

            return new DurationScope(histogram, timeProvider, tags);
        }
    }
}
#endif