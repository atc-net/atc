namespace Atc.Tests.Data;

public class RefreshingSnapshotTests
{
    private static readonly TimeSpan TimeToLive = TimeSpan.FromMinutes(1);

    [Fact]
    public async Task GetAsync_FirstCall_LoadsOnce_AndLaterCallsUseTheValue()
    {
        // Arrange
        var loader = new CountingLoader();
        using var snapshot = new RefreshingSnapshot<int>(loader.LoadAsync, TimeToLive, timeProvider: new FakeTimeProvider());

        // Act
        var first = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        var second = await snapshot.GetAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(1, first);
        Assert.Equal(1, second);
        Assert.Equal(1, loader.Calls);
        Assert.True(snapshot.HasValue);
        Assert.NotNull(snapshot.LastRefreshed);
    }

    [Fact]
    public async Task GetAsync_ConcurrentFirstCalls_ShareOneLoad()
    {
        // Arrange
        var gate = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        using var snapshot = new RefreshingSnapshot<int>(
            _ =>
            {
                Interlocked.Increment(ref calls);
                return gate.Task;
            },
            TimeToLive,
            timeProvider: new FakeTimeProvider());

        // Act
        var first = snapshot.GetAsync(TestContext.Current.CancellationToken);
        var second = snapshot.GetAsync(TestContext.Current.CancellationToken);
        gate.SetResult(42);

        // Assert
        Assert.Equal(42, await first);
        Assert.Equal(42, await second);
        Assert.Equal(1, Volatile.Read(ref calls));
    }

    [Fact]
    public async Task GetAsync_Expired_ReturnsTheOldValue_AndReloadsInTheBackground()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var loader = new CountingLoader();
        using var snapshot = new RefreshingSnapshot<int>(loader.LoadAsync, TimeToLive, timeProvider: timeProvider);
        await snapshot.GetAsync(TestContext.Current.CancellationToken);
        var firstRefresh = snapshot.LastRefreshed;

        // Act
        timeProvider.Advance(TimeToLive + TimeSpan.FromSeconds(1));
        var stale = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => snapshot.LastRefreshed != firstRefresh);
        var fresh = await snapshot.GetAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(1, stale);
        Assert.Equal(2, fresh);
        Assert.Equal(2, loader.Calls);
    }

    [Fact]
    public async Task GetAsync_BackgroundReloadFails_KeepsTheValue_AndWaitsBeforeRetrying()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var logger = new ListLogger();
        var loader = new CountingLoader(failFromCall: 2);
        using var snapshot = new RefreshingSnapshot<int>(
            loader.LoadAsync,
            TimeToLive,
            retryAfterFailure: TimeSpan.FromSeconds(10),
            timeProvider: timeProvider,
            logger: logger);
        await snapshot.GetAsync(TestContext.Current.CancellationToken);
        timeProvider.Advance(TimeToLive);

        // Act
        var afterExpiry = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => logger.Count == 1);
        var withinRetryDelay = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        var callsWithinRetryDelay = loader.Calls;
        timeProvider.Advance(TimeSpan.FromSeconds(10));
        var afterRetryDelay = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => logger.Count == 2);

        // Assert
        Assert.Equal(1, afterExpiry);
        Assert.Equal(1, withinRetryDelay);
        Assert.Equal(1, afterRetryDelay);
        Assert.Equal(2, callsWithinRetryDelay);
        Assert.Equal(3, loader.Calls);
        Assert.All(logger.Levels, x => Assert.Equal(LogLevel.Warning, x));
    }

    [Fact]
    public async Task GetAsync_FirstLoadFails_Throws_AndTheNextCallTriesAgain()
    {
        // Arrange
        var calls = 0;
        using var snapshot = new RefreshingSnapshot<int>(
            _ => Interlocked.Increment(ref calls) == 1
                ? throw new InvalidOperationException("Boom")
                : Task.FromResult(7),
            TimeToLive,
            timeProvider: new FakeTimeProvider());

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(() => snapshot.GetAsync(TestContext.Current.CancellationToken));
        var actual = await snapshot.GetAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(7, actual);
        Assert.Equal(2, calls);
    }

    [Fact]
    public async Task GetAsync_CallerCancels_TheSharedLoadGoesOn()
    {
        // Arrange
        var gate = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var snapshot = new RefreshingSnapshot<int>(_ => gate.Task, TimeToLive, timeProvider: new FakeTimeProvider());
        using var cancellation = new CancellationTokenSource();

        // Act
        var cancelled = snapshot.GetAsync(cancellation.Token);
        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled);
        gate.SetResult(5);
        var actual = await snapshot.GetAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(5, actual);
    }

    [Fact]
    public async Task Invalidate_ReloadsOnTheNextCall()
    {
        // Arrange
        var loader = new CountingLoader();
        using var snapshot = new RefreshingSnapshot<int>(loader.LoadAsync, TimeToLive, timeProvider: new FakeTimeProvider());
        await snapshot.GetAsync(TestContext.Current.CancellationToken);

        // Act
        snapshot.Invalidate();
        var stale = await snapshot.GetAsync(TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => loader.Calls == 2);

        // Assert
        Assert.Equal(1, stale);
        Assert.Equal(2, loader.Calls);
    }

    [Fact]
    public void Dispose_CancelsTheLoad_AndStopsFurtherUse()
    {
        // Arrange
        var loadStarted = new ManualResetEventSlim();
        var token = CancellationToken.None;
        var snapshot = new RefreshingSnapshot<int>(
            ct =>
            {
                token = ct;
                loadStarted.Set();
                return Task.Delay(Timeout.Infinite, ct).ContinueWith(_ => 0, TaskScheduler.Default);
            },
            TimeToLive);
        _ = snapshot.GetAsync(TestContext.Current.CancellationToken);
        Assert.True(loadStarted.Wait(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken));

        // Act
        snapshot.Dispose();
        snapshot.Dispose();

        // Assert
        Assert.True(token.IsCancellationRequested);
        Assert.Throws<ObjectDisposedException>(() => { _ = snapshot.GetAsync(); });
        snapshot.Invalidate();
        loadStarted.Dispose();
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Arrange
        Func<CancellationToken, Task<int>> loader = _ => Task.FromResult(1);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new RefreshingSnapshot<int>(null!, TimeToLive));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RefreshingSnapshot<int>(loader, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RefreshingSnapshot<int>(loader, TimeToLive, TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public async Task Dispose_DuringABackgroundReload_LogsNothing()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var logger = new ListLogger();
        var reloadStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var reloadCancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var snapshot = new RefreshingSnapshot<int>(
            async cancellationToken =>
            {
                if (Interlocked.Increment(ref calls) == 1)
                {
                    return 1;
                }

                reloadStarted.TrySetResult();

                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                    return 2;
                }
                finally
                {
                    reloadCancelled.TrySetResult();
                }
            },
            TimeToLive,
            timeProvider: timeProvider,
            logger: logger);
        await snapshot.GetAsync(TestContext.Current.CancellationToken);
        timeProvider.Advance(TimeToLive);
        await snapshot.GetAsync(TestContext.Current.CancellationToken);
        await reloadStarted.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Act
        snapshot.Dispose();
        await reloadCancelled.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await Task.Delay(100, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(0, logger.Count);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => snapshot.GetAsync(TestContext.Current.CancellationToken));
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();

        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(10), "The condition was not met in time.");
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }
    }

    private sealed class CountingLoader(int failFromCall = int.MaxValue)
    {
        private int calls;

        public int Calls => Volatile.Read(ref calls);

        public Task<int> LoadAsync(CancellationToken cancellationToken)
        {
            var call = Interlocked.Increment(ref calls);
            return call >= failFromCall
                ? Task.FromException<int>(new InvalidOperationException("Reload failed"))
                : Task.FromResult(call);
        }
    }

    private sealed class ListLogger : ILogger
    {
        private readonly List<LogLevel> levels = [];

        public int Count
        {
            get
            {
                lock (levels)
                {
                    return levels.Count;
                }
            }
        }

        public IReadOnlyList<LogLevel> Levels
        {
            get
            {
                lock (levels)
                {
                    return [.. levels];
                }
            }
        }

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
            => null;

        public bool IsEnabled(LogLevel logLevel)
            => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            lock (levels)
            {
                levels.Add(logLevel);
            }
        }
    }
}