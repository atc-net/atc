#if NET
namespace Atc.Data;

/// <summary>
/// Keeps a value that is expensive to load, such as a lookup table or a configuration document, and reloads it in
/// the background once it gets older than a set age.
/// </summary>
/// <remarks>
/// <para>
/// Only the first call waits for the value. After that, a call made once the value has expired gets the old value
/// at once and starts a reload in the background ("stale while revalidate"); later calls get the new value when it
/// arrives. Only one load runs at a time, however many callers ask.
/// </para>
/// <para>
/// When a background reload fails, the old value stays in use, the failure is logged as a warning, and the next
/// reload is tried after <c>retryAfterFailure</c>. When the first load fails, the exception goes to the callers that
/// waited for it, and the next call tries again.
/// </para>
/// </remarks>
/// <typeparam name="T">The type of the value.</typeparam>
public sealed class RefreshingSnapshot<T> : IDisposable
{
    [SuppressMessage("Major Code Smell", "S2743:Static fields should not be used in generic types", Justification = "One cached delegate per closed type is fine.")]
    private static readonly Action<ILogger, Exception?> LogRefreshFailed = LoggerMessage.Define(
        LogLevel.Warning,
        new EventId(1, "RefreshFailed"),
        "Reloading the snapshot failed; the previous value stays in use until a reload succeeds.");

    private readonly Func<CancellationToken, Task<T>> loader;
    private readonly TimeSpan timeToLive;
    private readonly TimeSpan retryAfterFailure;
    private readonly TimeProvider timeProvider;
    private readonly ILogger? logger;
    private readonly CancellationTokenSource disposeTokenSource = new();
    private readonly Lock sync = new();
    private T value = default!;
    private bool hasValue;
    private DateTimeOffset expiresAt;
    private DateTimeOffset nextAttemptAt;
    private DateTimeOffset? lastRefreshed;
    private Task<T>? load;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="RefreshingSnapshot{T}"/> class. Nothing is loaded until the first
    /// call to <see cref="GetAsync"/>.
    /// </summary>
    /// <param name="loader">Loads the value; the token is cancelled when the snapshot is disposed.</param>
    /// <param name="timeToLive">How long a loaded value counts as fresh.</param>
    /// <param name="retryAfterFailure">
    /// How long to wait after a failed background reload before trying again; by default 30 seconds, or
    /// <paramref name="timeToLive"/> if that is shorter.
    /// </param>
    /// <param name="timeProvider">The clock; <see cref="TimeProvider.System"/> by default, a fake clock in tests.</param>
    /// <param name="logger">Receives a warning when a background reload fails.</param>
    /// <exception cref="ArgumentNullException"><paramref name="loader"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeToLive"/> is not positive, or <paramref name="retryAfterFailure"/> is negative.</exception>
    public RefreshingSnapshot(
        Func<CancellationToken, Task<T>> loader,
        TimeSpan timeToLive,
        TimeSpan? retryAfterFailure = null,
        TimeProvider? timeProvider = null,
        ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(loader);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeToLive, TimeSpan.Zero);

        if (retryAfterFailure < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(retryAfterFailure), retryAfterFailure, "The retry delay cannot be negative.");
        }

        this.loader = loader;
        this.timeToLive = timeToLive;
        this.retryAfterFailure = retryAfterFailure ?? (timeToLive < TimeSpan.FromSeconds(30) ? timeToLive : TimeSpan.FromSeconds(30));
        this.timeProvider = timeProvider ?? TimeProvider.System;
        this.logger = logger;
    }

    /// <summary>
    /// Gets a value indicating whether a value has been loaded.
    /// </summary>
    public bool HasValue
    {
        get
        {
            lock (sync)
            {
                return hasValue;
            }
        }
    }

    /// <summary>
    /// Gets when the current value was loaded, or <see langword="null"/> before the first successful load.
    /// </summary>
    public DateTimeOffset? LastRefreshed
    {
        get
        {
            lock (sync)
            {
                return lastRefreshed;
            }
        }
    }

    /// <summary>
    /// Gets the value: the current one if there is one (starting a background reload when it has expired), or the
    /// result of the first load.
    /// </summary>
    /// <param name="cancellationToken">Stops this caller waiting for the first load; the load itself goes on for other callers.</param>
    /// <returns>The value.</returns>
    /// <exception cref="ObjectDisposedException">The snapshot has been disposed.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled while waiting for the first load.</exception>
    public Task<T> GetAsync(CancellationToken cancellationToken = default)
    {
        Task<T> pending;

        lock (sync)
        {
            ObjectDisposedException.ThrowIf(disposed, this);

            if (hasValue)
            {
                var now = timeProvider.GetUtcNow();
                if (now >= expiresAt && load is null && now >= nextAttemptAt)
                {
                    load = Task.Run(LoadAsync, CancellationToken.None);
                }

                return Task.FromResult(value);
            }

            pending = load ??= Task.Run(LoadAsync, CancellationToken.None);
        }

        return pending.WaitAsync(cancellationToken);
    }

    /// <summary>
    /// Marks the current value as expired, so the next call to <see cref="GetAsync"/> starts a reload, even within
    /// the retry delay after a failure. The current value is still returned until the reload succeeds.
    /// </summary>
    public void Invalidate()
    {
        lock (sync)
        {
            expiresAt = DateTimeOffset.MinValue;
            nextAttemptAt = DateTimeOffset.MinValue;
        }
    }

    /// <summary>
    /// Cancels a running load and stops the snapshot from being used.
    /// </summary>
    public void Dispose()
    {
        lock (sync)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
        }

        disposeTokenSource.Cancel();
        disposeTokenSource.Dispose();
    }

    private async Task<T> LoadAsync()
    {
        CancellationToken token;

        lock (sync)
        {
            if (disposed)
            {
                load = null;

                if (hasValue)
                {
                    // A background reload that started just before Dispose: nobody waits for it, so it must not fault.
                    return value;
                }

                throw new ObjectDisposedException(GetType().FullName);
            }

            token = disposeTokenSource.Token;
        }

        try
        {
            var loaded = await loader(token).ConfigureAwait(false);

            lock (sync)
            {
                var now = timeProvider.GetUtcNow();
                value = loaded;
                hasValue = true;
                lastRefreshed = now;
                expiresAt = now + timeToLive;
                load = null;
            }

            return loaded;
        }
        catch (Exception ex)
        {
            if (TryKeepPreviousValue(ex, out var previous))
            {
                return previous;
            }

            throw;
        }
    }

    /// <summary>
    /// Handles a failed load: keeps the current value when there is one, so a background reload never faults.
    /// </summary>
    /// <returns><see langword="false"/> when there is no value yet, so the first load's waiters see the failure.</returns>
    private bool TryKeepPreviousValue(
        Exception exception,
        out T previous)
    {
        lock (sync)
        {
            load = null;

            if (disposed)
            {
                // Cancelled by Dispose: not a failure worth a warning.
                if (hasValue)
                {
                    previous = value;
                    return true;
                }

                throw new ObjectDisposedException(GetType().FullName, exception);
            }

            if (!hasValue)
            {
                previous = default!;
                return false;
            }

            nextAttemptAt = timeProvider.GetUtcNow() + retryAfterFailure;
            previous = value;
        }

        if (logger is not null)
        {
            LogRefreshFailed(logger, exception);
        }

        return true;
    }
}
#endif