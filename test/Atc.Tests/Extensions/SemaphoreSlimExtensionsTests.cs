namespace Atc.Tests.Extensions;

public class SemaphoreSlimExtensionsTests
{
    [Fact]
    public async Task LockAsync_HoldsTheSemaphoreUntilDisposed()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(1, 1);

        // Act
        var handle = await semaphore.LockAsync();
        var countWhileHeld = semaphore.CurrentCount;
        handle.Dispose();

        // Assert
        Assert.Equal(0, countWhileHeld);
        Assert.Equal(1, semaphore.CurrentCount);
    }

    [Fact]
    public async Task LockAsync_DisposingTwice_ReleasesOnce()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(1, 2);
        var handle = await semaphore.LockAsync();

        // Act
        handle.Dispose();
        handle.Dispose();

        // Assert
        Assert.Equal(1, semaphore.CurrentCount);
    }

    [Fact]
    public async Task LockAsync_Cancelled_Throws()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(0, 1);
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => semaphore.LockAsync(cancellationTokenSource.Token));
    }

    [Fact]
    public async Task TryLockAsync_Free_ReturnsALock()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(1, 1);

        // Act
        var handle = await semaphore.TryLockAsync(TimeSpan.Zero);

        // Assert
        Assert.NotNull(handle);
        Assert.Equal(0, semaphore.CurrentCount);
        handle.Dispose();
        Assert.Equal(1, semaphore.CurrentCount);
    }

    [Fact]
    public async Task TryLockAsync_Busy_ReturnsNull()
    {
        // Arrange
        using var semaphore = new SemaphoreSlim(1, 1);
        using var held = await semaphore.LockAsync();

        // Act
        var handle = await semaphore.TryLockAsync(TimeSpan.FromMilliseconds(10));

        // Assert
        Assert.Null(handle);
    }

    [Fact]
    public async Task NullSemaphore_Throws()
    {
        // Arrange
        SemaphoreSlim? semaphore = null;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => semaphore!.LockAsync());
        await Assert.ThrowsAsync<ArgumentNullException>(() => semaphore!.TryLockAsync(TimeSpan.Zero));
    }
}