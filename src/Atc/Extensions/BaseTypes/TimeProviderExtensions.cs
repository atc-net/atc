#if NET
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="TimeProvider"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class TimeProviderExtensions
{
    /// <param name="timeProvider">The time provider to read the current time from.</param>
    extension(TimeProvider timeProvider)
    {
        /// <summary>
        /// Returns today's date in a time zone, for example the business day a job runs for.
        /// </summary>
        /// <param name="timeZone">The time zone whose calendar date to return.</param>
        /// <returns>The calendar date in <paramref name="timeZone"/> at the provider's current time.</returns>
        public DateOnly GetToday(TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(timeProvider);

            return timeProvider
                .GetUtcNow()
                .ToDateOnly(timeZone);
        }
    }
}
#endif