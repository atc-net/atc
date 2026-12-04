namespace Atc.Helpers;

/// <summary>
/// Says how long to wait before each retry of a failed operation, for example a message that could not be delivered.
/// </summary>
/// <remarks>
/// Attempts are counted from 1: <see cref="GetDelay"/> with 1 gives the wait after the first failure. Past the end of
/// the list the last delay is used again, and every delay is capped by <see cref="MaxDelay"/>.
/// </remarks>
/// <example>
/// <code>
/// var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(10)]);
/// schedule.GetDelay(1); // 10 seconds
/// schedule.GetDelay(5); // 10 minutes
///
/// var exponential = RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(1), count: 10, maxDelay: TimeSpan.FromMinutes(1));
/// </code>
/// </example>
public sealed class RetryDelaySchedule
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RetryDelaySchedule"/> class.
    /// </summary>
    /// <param name="delays">The wait before each retry, in order; at least one.</param>
    /// <param name="maxDelay">The longest wait; no cap when <see langword="null"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="delays"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="delays"/> is empty or holds a negative delay.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDelay"/> is negative.</exception>
    public RetryDelaySchedule(
        IEnumerable<TimeSpan> delays,
        TimeSpan? maxDelay = null)
    {
        ArgumentNullException.ThrowIfNull(delays);

        var list = delays.ToList();
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one delay is needed.", nameof(delays));
        }

        if (list.Exists(x => x < TimeSpan.Zero))
        {
            throw new ArgumentException("Delays cannot be negative.", nameof(delays));
        }

        if (maxDelay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDelay), maxDelay, "The maximum delay cannot be negative.");
        }

        Delays = list.AsReadOnly();
        MaxDelay = maxDelay;
    }

    /// <summary>
    /// Gets the wait before each retry, in order.
    /// </summary>
    public IReadOnlyList<TimeSpan> Delays { get; }

    /// <summary>
    /// Gets the longest wait, or <see langword="null"/> when there is no cap.
    /// </summary>
    public TimeSpan? MaxDelay { get; }

    /// <summary>
    /// Creates a schedule whose delays grow by <paramref name="factor"/> each time:
    /// <paramref name="initialDelay"/>, <paramref name="initialDelay"/> x factor, x factor², and so on.
    /// </summary>
    /// <param name="initialDelay">The wait after the first failure.</param>
    /// <param name="count">How many different delays to make; later attempts reuse the last one.</param>
    /// <param name="factor">How much each delay grows; 2 doubles it.</param>
    /// <param name="maxDelay">The longest wait; no cap when <see langword="null"/>.</param>
    /// <returns>The schedule.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="initialDelay"/> or <paramref name="maxDelay"/> is negative, <paramref name="count"/> is less
    /// than 1, or <paramref name="factor"/> is less than 1.
    /// </exception>
    public static RetryDelaySchedule Exponential(
        TimeSpan initialDelay,
        int count,
        double factor = 2,
        TimeSpan? maxDelay = null)
    {
        if (initialDelay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(initialDelay), initialDelay, "The initial delay cannot be negative.");
        }

        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "At least one delay is needed.");
        }

        if (double.IsNaN(factor) || factor < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(factor), factor, "The factor must be 1 or more.");
        }

        var delays = new List<TimeSpan>(count);
        var ticks = (double)initialDelay.Ticks;

        for (var i = 0; i < count; i++)
        {
            delays.Add(ticks >= TimeSpan.MaxValue.Ticks ? TimeSpan.MaxValue : TimeSpan.FromTicks((long)ticks));
            ticks *= factor;
        }

        return new RetryDelaySchedule(delays, maxDelay);
    }

    /// <summary>
    /// Gets the wait after the given failed attempt.
    /// </summary>
    /// <param name="attempt">How many attempts have failed so far, from 1.</param>
    /// <returns>The wait before the next attempt.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="attempt"/> is less than 1.</exception>
    public TimeSpan GetDelay(int attempt)
    {
        if (attempt < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(attempt), attempt, "Attempts are counted from 1.");
        }

        var delay = Delays[System.Math.Min(attempt, Delays.Count) - 1];
        return MaxDelay is { } max && delay > max
            ? max
            : delay;
    }

    /// <summary>
    /// Gets when to make the next attempt, counted from when the given attempt failed.
    /// </summary>
    /// <param name="attempt">How many attempts have failed so far, from 1.</param>
    /// <param name="failedAt">When the last attempt failed.</param>
    /// <returns>When to try again.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="attempt"/> is less than 1.</exception>
    public DateTimeOffset GetNextAttemptAt(
        int attempt,
        DateTimeOffset failedAt)
    {
        var delay = GetDelay(attempt);
        return DateTimeOffset.MaxValue - failedAt < delay
            ? DateTimeOffset.MaxValue
            : failedAt + delay;
    }

#if NET
    /// <summary>
    /// Gets when to make the next attempt, counted from now on the given clock.
    /// </summary>
    /// <param name="attempt">How many attempts have failed so far, from 1.</param>
    /// <param name="timeProvider">The clock; a fake clock in tests.</param>
    /// <returns>When to try again.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="timeProvider"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="attempt"/> is less than 1.</exception>
    public DateTimeOffset GetNextAttemptAt(
        int attempt,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        return GetNextAttemptAt(attempt, timeProvider.GetUtcNow());
    }
#endif
}