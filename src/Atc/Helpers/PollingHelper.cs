namespace Atc.Helpers;

/// <summary>
/// Polls an operation until it reports a final state, for example a long-running job, an export or a device
/// command that is started with one call and checked with another.
/// </summary>
public static class PollingHelper
{
    /// <summary>
    /// Calls <paramref name="fetch"/> until <paramref name="isTerminal"/> accepts the value or
    /// <paramref name="timeout"/> passes, waiting <paramref name="interval"/> between calls.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The first call is made at once. When the timeout is near, the last wait is shortened so that one final call is
    /// made at the deadline. An exception from <paramref name="fetch"/> ends the polling and is passed on; combine
    /// it with a retry policy if failed calls should be retried.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The type of the polled value, such as a job status.</typeparam>
    /// <param name="fetch">Fetches the current value.</param>
    /// <param name="isTerminal">Returns <see langword="true"/> when the value is final, such as Succeeded or Failed.</param>
    /// <param name="interval">How long to wait between calls; zero or more.</param>
    /// <param name="timeout">How long to poll in total, or <see cref="Timeout.InfiniteTimeSpan"/> to poll until the value is final.</param>
    /// <param name="progress">Receives every fetched value, final or not; for example to show the progress of a job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The last value and whether it was final; see <see cref="PollResult{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fetch"/> or <paramref name="isTerminal"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is negative, or <paramref name="timeout"/> is negative and not infinite.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public static Task<PollResult<T>> PollUntilAsync<T>(
        Func<CancellationToken, Task<T>> fetch,
        Func<T, bool> isTerminal,
        TimeSpan interval,
        TimeSpan timeout,
        IProgress<T>? progress = null,
        CancellationToken cancellationToken = default)
    {
        Validate(fetch, isTerminal, interval, timeout);

        var stopwatch = Stopwatch.StartNew();
        return PollCoreAsync(
            fetch,
            isTerminal,
            interval,
            timeout,
            progress,
            () => stopwatch.Elapsed,
            Task.Delay,
            cancellationToken);
    }

#if NET
    /// <summary>
    /// Calls <paramref name="fetch"/> until <paramref name="isTerminal"/> accepts the value or
    /// <paramref name="timeout"/> passes, waiting <paramref name="interval"/> between calls, measured with
    /// <paramref name="timeProvider"/> so tests can control the clock.
    /// </summary>
    /// <remarks>
    /// The first call is made at once. When the timeout is near, the last wait is shortened so that one final call is
    /// made at the deadline. An exception from <paramref name="fetch"/> ends the polling and is passed on.
    /// </remarks>
    /// <typeparam name="T">The type of the polled value, such as a job status.</typeparam>
    /// <param name="fetch">Fetches the current value.</param>
    /// <param name="isTerminal">Returns <see langword="true"/> when the value is final, such as Succeeded or Failed.</param>
    /// <param name="interval">How long to wait between calls; zero or more.</param>
    /// <param name="timeout">How long to poll in total, or <see cref="Timeout.InfiniteTimeSpan"/> to poll until the value is final.</param>
    /// <param name="timeProvider">The clock used for waiting and for measuring the timeout.</param>
    /// <param name="progress">Receives every fetched value, final or not.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The last value and whether it was final; see <see cref="PollResult{T}"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fetch"/>, <paramref name="isTerminal"/> or <paramref name="timeProvider"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="interval"/> is negative, or <paramref name="timeout"/> is negative and not infinite.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public static Task<PollResult<T>> PollUntilAsync<T>(
        Func<CancellationToken, Task<T>> fetch,
        Func<T, bool> isTerminal,
        TimeSpan interval,
        TimeSpan timeout,
        TimeProvider timeProvider,
        IProgress<T>? progress = null,
        CancellationToken cancellationToken = default)
    {
        Validate(fetch, isTerminal, interval, timeout);
        ArgumentNullException.ThrowIfNull(timeProvider);

        var start = timeProvider.GetTimestamp();
        return PollCoreAsync(
            fetch,
            isTerminal,
            interval,
            timeout,
            progress,
            () => timeProvider.GetElapsedTime(start),
            (delay, token) => Task.Delay(delay, timeProvider, token),
            cancellationToken);
    }
#endif

    private static void Validate<T>(
        Func<CancellationToken, Task<T>> fetch,
        Func<T, bool> isTerminal,
        TimeSpan interval,
        TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(fetch);
        ArgumentNullException.ThrowIfNull(isTerminal);

        if (interval < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), interval, "The interval must be zero or greater.");
        }

        if (timeout < TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), timeout, "The timeout must be zero or greater, or Timeout.InfiniteTimeSpan.");
        }
    }

    private static async Task<PollResult<T>> PollCoreAsync<T>(
        Func<CancellationToken, Task<T>> fetch,
        Func<T, bool> isTerminal,
        TimeSpan interval,
        TimeSpan timeout,
        IProgress<T>? progress,
        Func<TimeSpan> getElapsed,
        Func<TimeSpan, CancellationToken, Task> delay,
        CancellationToken cancellationToken)
    {
        var attempts = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var value = await fetch(cancellationToken).ConfigureAwait(false);
            attempts++;
            progress?.Report(value);

            if (isTerminal(value))
            {
                return new PollResult<T>(IsCompleted: true, value, attempts, getElapsed());
            }

            var wait = interval;

            if (timeout != Timeout.InfiniteTimeSpan)
            {
                var remaining = timeout - getElapsed();
                if (remaining <= TimeSpan.Zero)
                {
                    return new PollResult<T>(IsCompleted: false, value, attempts, getElapsed());
                }

                if (remaining < wait)
                {
                    wait = remaining;
                }
            }

            if (wait > TimeSpan.Zero)
            {
                await delay(wait, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}