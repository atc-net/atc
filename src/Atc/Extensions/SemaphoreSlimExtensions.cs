// ReSharper disable once CheckNamespace
namespace System.Threading;

/// <summary>
/// Extensions for the <see cref="SemaphoreSlim"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class SemaphoreSlimExtensions
{
    /// <param name="semaphore">The semaphore to enter, typically created with a count of 1 to act as an async lock.</param>
    extension(SemaphoreSlim semaphore)
    {
        /// <summary>
        /// Waits to enter the semaphore and returns a lock that releases it when disposed, so the release cannot be
        /// forgotten: <c>using (await semaphore.LockAsync()) { … }</c>.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The lock; disposing it releases the semaphore once.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="semaphore"/> is <see langword="null"/>.</exception>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled while waiting.</exception>
        public Task<IDisposable> LockAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(semaphore);

            return LockCoreAsync(semaphore, cancellationToken);
        }

        /// <summary>
        /// Tries to enter the semaphore within <paramref name="timeout"/>, for example to report "busy" instead of waiting,
        /// and returns a lock that releases it when disposed.
        /// </summary>
        /// <param name="timeout">How long to wait; <see cref="TimeSpan.Zero"/> to try once without waiting.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The lock, whose disposal releases the semaphore once; or <see langword="null"/> when the timeout passed first.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="semaphore"/> is <see langword="null"/>.</exception>
        /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled while waiting.</exception>
        public Task<IDisposable?> TryLockAsync(
            TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(semaphore);

            return TryLockCoreAsync(semaphore, timeout, cancellationToken);
        }
    }

    private static async Task<IDisposable> LockCoreAsync(
        SemaphoreSlim semaphore,
        CancellationToken cancellationToken)
    {
        await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        return new Releaser(semaphore);
    }

    private static async Task<IDisposable?> TryLockCoreAsync(
        SemaphoreSlim semaphore,
        TimeSpan timeout,
        CancellationToken cancellationToken)
        => await semaphore.WaitAsync(timeout, cancellationToken).ConfigureAwait(false)
            ? new Releaser(semaphore)
            : null;

    private sealed class Releaser(SemaphoreSlim semaphore) : IDisposable
    {
        private int released;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref released, 1) == 0)
            {
                semaphore.Release();
            }
        }
    }
}