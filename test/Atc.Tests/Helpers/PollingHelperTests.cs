namespace Atc.Tests.Helpers;

public class PollingHelperTests
{
    [Fact]
    public async Task PollUntilAsync_ReturnsTheFinalValue()
    {
        // Arrange
        var statuses = new Queue<string>(["Queued", "Running", "Succeeded", "Never"]);
        var reported = new List<string>();

        // Act
        var result = await PollingHelper.PollUntilAsync(
            _ => Task.FromResult(statuses.Dequeue()),
            status => status is "Succeeded" or "Failed",
            TimeSpan.Zero,
            TimeSpan.FromMinutes(1),
            new SynchronousProgress<string>(reported.Add),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.True(result.IsCompleted);
        Assert.False(result.IsTimedOut);
        Assert.Equal("Succeeded", result.Value);
        Assert.Equal(3, result.Attempts);
        Assert.Equal(["Queued", "Running", "Succeeded"], reported);
    }

    [Fact]
    public async Task PollUntilAsync_Timeout_ReturnsTheLastValue()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var calls = 0;

        // Act
        var task = PollingHelper.PollUntilAsync(
            _ => Task.FromResult(++calls),
            _ => false,
            TimeSpan.FromSeconds(10),
            TimeSpan.FromSeconds(25),
            timeProvider,
            cancellationToken: TestContext.Current.CancellationToken);
        await AdvanceUntilCompletedAsync(timeProvider, task, TimeSpan.FromSeconds(5));
        var result = await task;

        // Assert: calls at 0 s, 10 s, 20 s and a final one at the 25 s deadline
        Assert.True(result.IsTimedOut);
        Assert.Equal(4, result.Attempts);
        Assert.Equal(4, result.Value);
        Assert.Equal(TimeSpan.FromSeconds(25), result.Elapsed);
    }

    [Fact]
    public async Task PollUntilAsync_WaitsTheIntervalBetweenCalls()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        var callTimes = new List<TimeSpan>();
        var start = timeProvider.GetUtcNow();

        // Act
        var task = PollingHelper.PollUntilAsync(
            _ =>
            {
                callTimes.Add(timeProvider.GetUtcNow() - start);
                return Task.FromResult(callTimes.Count);
            },
            count => count == 3,
            TimeSpan.FromSeconds(30),
            Timeout.InfiniteTimeSpan,
            timeProvider,
            cancellationToken: TestContext.Current.CancellationToken);
        await AdvanceUntilCompletedAsync(timeProvider, task, TimeSpan.FromSeconds(10));
        var result = await task;

        // Assert
        Assert.True(result.IsCompleted);
        Assert.Equal([TimeSpan.Zero, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(60)], callTimes);
    }

    [Fact]
    public async Task PollUntilAsync_Cancelled_Throws()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => PollingHelper.PollUntilAsync(
                _ => Task.FromResult(1),
                _ => true,
                TimeSpan.Zero,
                TimeSpan.FromSeconds(1),
                cancellationToken: cancellationTokenSource.Token));
    }

    [Fact]
    public Task PollUntilAsync_FetchThrows_PassesTheExceptionOn()
        => Assert.ThrowsAsync<InvalidOperationException>(
            () => PollingHelper.PollUntilAsync<int>(
                _ => throw new InvalidOperationException("Boom"),
                _ => true,
                TimeSpan.Zero,
                TimeSpan.FromSeconds(1),
                cancellationToken: TestContext.Current.CancellationToken));

    [Fact]
    public void PollUntilAsync_InvalidArguments_Throw()
    {
        // Arrange
        Func<CancellationToken, Task<int>> fetch = _ => Task.FromResult(1);
        Func<int, bool> isTerminal = _ => true;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => { _ = PollingHelper.PollUntilAsync(null!, isTerminal, TimeSpan.Zero, TimeSpan.Zero); });
        Assert.Throws<ArgumentNullException>(() => { _ = PollingHelper.PollUntilAsync(fetch, null!, TimeSpan.Zero, TimeSpan.Zero); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = PollingHelper.PollUntilAsync(fetch, isTerminal, TimeSpan.FromSeconds(-1), TimeSpan.Zero); });
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = PollingHelper.PollUntilAsync(fetch, isTerminal, TimeSpan.Zero, TimeSpan.FromSeconds(-2)); });
        Assert.Throws<ArgumentNullException>(() => { _ = PollingHelper.PollUntilAsync(fetch, isTerminal, TimeSpan.Zero, TimeSpan.Zero, (TimeProvider)null!); });
    }

    private static async Task AdvanceUntilCompletedAsync(
        FakeTimeProvider timeProvider,
        Task task,
        TimeSpan step)
    {
        for (var i = 0; i < 1000 && !task.IsCompleted; i++)
        {
            await Task.Yield();
            timeProvider.Advance(step);
        }
    }

    private sealed class SynchronousProgress<T>(Action<T> report) : IProgress<T>
    {
        public void Report(T value)
            => report(value);
    }

    [Fact]
    public void PollUntilAsync_WithTypedArguments_CompletesAtOnce()
    {
        // Arrange
        Func<CancellationToken, Task<int>> fetch = _ => Task.FromResult(1);
        Func<int, bool> isTerminal = _ => true;
        var interval = TimeSpan.Zero;
        var timeout = TimeSpan.FromSeconds(1);
        TimeProvider timeProvider = new FakeTimeProvider();
        IProgress<int>? progress = null;
        var cancellationToken = CancellationToken.None;

        // Act
        var withClock = PollingHelper.PollUntilAsync(fetch, isTerminal, interval, timeout, timeProvider, progress, cancellationToken);
        var withoutClock = PollingHelper.PollUntilAsync(fetch, isTerminal, interval, timeout, progress, cancellationToken);

        // Assert
        Assert.True(withClock.IsCompletedSuccessfully);
        Assert.True(withoutClock.IsCompletedSuccessfully);
    }
}