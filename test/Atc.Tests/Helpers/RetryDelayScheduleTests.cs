namespace Atc.Tests.Helpers;

public class RetryDelayScheduleTests
{
    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 60)]
    [InlineData(3, 600)]
    [InlineData(4, 600)]
    [InlineData(100, 600)]
    public void GetDelay_UsesTheListAndRepeatsTheLastDelay(
        int attempt,
        int expectedSeconds)
    {
        // Arrange
        var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(10)]);

        // Act
        var actual = schedule.GetDelay(attempt);

        // Assert
        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), actual);
    }

    [Fact]
    public void GetDelay_IsCappedByMaxDelay()
    {
        // Arrange
        var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(10), TimeSpan.FromHours(1)], TimeSpan.FromMinutes(5));

        // Act & Assert
        Assert.Equal(TimeSpan.FromSeconds(10), schedule.GetDelay(1));
        Assert.Equal(TimeSpan.FromMinutes(5), schedule.GetDelay(2));
        Assert.Equal(TimeSpan.FromMinutes(5), schedule.MaxDelay);
        Assert.Equal(2, schedule.Delays.Count);
    }

    [Fact]
    public void Exponential_GrowsByTheFactor_UpToTheCap()
    {
        // Act
        var schedule = RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(1), count: 6, factor: 3, maxDelay: TimeSpan.FromMinutes(1));

        // Assert
        Assert.Equal(
            [1, 3, 9, 27, 60, 60, 60],
            Enumerable.Range(1, 7).Select(x => (int)schedule.GetDelay(x).TotalSeconds).ToArray());
    }

    [Fact]
    public void Exponential_HugeGrowth_StopsAtTheLargestTimeSpan()
    {
        // Act
        var schedule = RetryDelaySchedule.Exponential(TimeSpan.FromDays(1000), count: 50, factor: 10);

        // Assert
        Assert.Equal(TimeSpan.MaxValue, schedule.GetDelay(50));
        Assert.Equal(DateTimeOffset.MaxValue, schedule.GetNextAttemptAt(50, DateTimeOffset.UnixEpoch));
    }

    [Fact]
    public void GetNextAttemptAt_AddsTheDelay()
    {
        // Arrange
        var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(30)]);
        var failedAt = new DateTimeOffset(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);
        var timeProvider = new FakeTimeProvider(failedAt);

        // Act & Assert
        Assert.Equal(failedAt.AddSeconds(30), schedule.GetNextAttemptAt(1, failedAt));
        Assert.Equal(failedAt.AddSeconds(30), schedule.GetNextAttemptAt(1, timeProvider));
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Arrange
        var schedule = new RetryDelaySchedule([TimeSpan.FromSeconds(1)]);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new RetryDelaySchedule(null!));
        Assert.Throws<ArgumentException>(() => new RetryDelaySchedule([]));
        Assert.Throws<ArgumentException>(() => new RetryDelaySchedule([TimeSpan.FromSeconds(-1)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => new RetryDelaySchedule([TimeSpan.Zero], TimeSpan.FromSeconds(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => schedule.GetDelay(0));
        Assert.Throws<ArgumentNullException>(() => schedule.GetNextAttemptAt(1, (TimeProvider)null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(-1), 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(1), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => RetryDelaySchedule.Exponential(TimeSpan.FromSeconds(1), 3, 0.5));
    }

    [Fact]
    public void Exponential_WithAllArguments()
    {
        // Arrange
        var initialDelay = TimeSpan.FromSeconds(2);
        var count = 3;
        var factor = 2d;
        TimeSpan? maxDelay = TimeSpan.FromSeconds(5);

        // Act
        var schedule = RetryDelaySchedule.Exponential(initialDelay, count, factor, maxDelay);

        // Assert
        Assert.Equal(TimeSpan.FromSeconds(2), schedule.GetDelay(1));
        Assert.Equal(TimeSpan.FromSeconds(4), schedule.GetDelay(2));
        Assert.Equal(TimeSpan.FromSeconds(5), schedule.GetDelay(3));
    }
}