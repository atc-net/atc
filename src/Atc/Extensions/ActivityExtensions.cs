#if NET
// ReSharper disable once CheckNamespace
namespace System.Diagnostics;

/// <summary>
/// Extensions for <see cref="Activity"/>, the .NET type behind an OpenTelemetry span.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ActivityExtensions
{
    /// <param name="activity">The activity to change; use <c>activity?.SetError(...)</c> when it may be <see langword="null"/>.</param>
    extension(Activity activity)
    {
        /// <summary>
        /// Marks the activity as failed and records the exception on it as an <c>exception</c> event, with its type,
        /// message and stack trace, as OpenTelemetry expects.
        /// </summary>
        /// <param name="exception">The exception that ended the operation.</param>
        /// <param name="description">The status description; the exception's message by default.</param>
        /// <returns>The activity, so calls can be chained.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="activity"/> or <paramref name="exception"/> is <see langword="null"/>.</exception>
        public Activity SetError(
            Exception exception,
            string? description = null)
        {
            ArgumentNullException.ThrowIfNull(activity);
            ArgumentNullException.ThrowIfNull(exception);

            activity.SetStatus(ActivityStatusCode.Error, description ?? exception.Message);
            activity.AddException(exception);
            return activity;
        }

        /// <summary>
        /// Marks the activity as failed without an exception, for example when a call returned an error result.
        /// </summary>
        /// <param name="description">What went wrong.</param>
        /// <returns>The activity, so calls can be chained.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="activity"/> is <see langword="null"/>.</exception>
        public Activity SetError(string description)
        {
            ArgumentNullException.ThrowIfNull(activity);

            return activity.SetStatus(ActivityStatusCode.Error, description);
        }

        /// <summary>
        /// Links the activity to another trace, such as the one that sent a queued message, when there is one.
        /// </summary>
        /// <param name="context">The context to link to; <see langword="null"/> or the default context adds nothing.</param>
        /// <returns>The activity, so calls can be chained.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="activity"/> is <see langword="null"/>.</exception>
        public Activity AddLinkIfNotNull(ActivityContext? context)
        {
            ArgumentNullException.ThrowIfNull(activity);

            if (context is { } linkContext && linkContext != default)
            {
                activity.AddLink(new ActivityLink(linkContext));
            }

            return activity;
        }
    }
}
#endif