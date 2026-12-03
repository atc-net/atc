namespace Atc.Tests.Helpers;

public class TimeBucketHelperTests
{
    private static readonly DateTimeOffset Start = new(2025, 1, 1, 10, 7, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset End = new(2025, 1, 1, 11, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Quarter = TimeSpan.FromMinutes(15);

    [Theory]
    [InlineData(60, 200, 1)]
    [InlineData(60 * 60 * 24, 200, 60 * 10)]
    [InlineData(60 * 60 * 24, 24, 60 * 60)]
    [InlineData(60 * 60 * 24 * 30, 200, 60 * 60 * 6)]
    [InlineData(60 * 60 * 24 * 7, 7, 60 * 60 * 24)]
    public void GetBucketSize_PicksTheSmallestRoundSizeThatFits(
        int windowSeconds,
        int maxBuckets,
        int expectedSeconds)
    {
        // Act
        var actual = TimeBucketHelper.GetBucketSize(TimeSpan.FromSeconds(windowSeconds), maxBuckets);

        // Assert
        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), actual);
    }

    [Fact]
    public void GetBucketSize_WindowTooLongForWeeklyBuckets_UsesWholeWeeks()
    {
        // Arrange: about 1,826 days into at most 200 buckets needs more than 9 days each
        var window = TimeSpan.FromDays(1826);

        // Act
        var actual = TimeBucketHelper.GetBucketSize(window, maxBuckets: 200);

        // Assert
        Assert.Equal(TimeSpan.FromDays(14), actual);
    }

    [Fact]
    public void GetBucketSize_MaximumWindow_DoesNotOverflow()
    {
        // Act
        var actual = TimeBucketHelper.GetBucketSize(TimeSpan.MaxValue, maxBuckets: 1);

        // Assert
        Assert.True(actual > TimeSpan.Zero);
        Assert.Equal(0, actual.Ticks % TimeSpan.FromDays(7).Ticks);
    }

    [Fact]
    public void GetBucketSize_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TimeBucketHelper.GetBucketSize(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => TimeBucketHelper.GetBucketSize(TimeSpan.FromDays(1), maxBuckets: 0));
    }

    [Fact]
    public void Fill_InsertsEmptyBucketsWhereTheSeriesHasNoData()
    {
        // Arrange
        var items = new[]
        {
            new Point(new DateTimeOffset(2025, 1, 1, 10, 50, 0, TimeSpan.Zero), 2),
            new Point(new DateTimeOffset(2025, 1, 1, 10, 15, 0, TimeSpan.Zero), 1),
        };

        // Act
        var actual = TimeBucketHelper.Fill(items, x => x.Time, Start, End, Quarter, time => new Point(time, 0));

        // Assert
        Assert.Equal(
            [
                new Point(new DateTimeOffset(2025, 1, 1, 10, 0, 0, TimeSpan.Zero), 0),
                items[1],
                new Point(new DateTimeOffset(2025, 1, 1, 10, 30, 0, TimeSpan.Zero), 0),
                items[0],
            ],
            actual);
    }

    [Fact]
    public void Fill_LeavesOutItemsOutsideTheRange()
    {
        // Arrange
        var items = new[]
        {
            new Point(new DateTimeOffset(2025, 1, 1, 9, 59, 0, TimeSpan.Zero), 1),
            new Point(End, 2),
        };

        // Act
        var actual = TimeBucketHelper.Fill(items, x => x.Time, Start, End, Quarter, time => new Point(time, 0));

        // Assert
        Assert.Equal(4, actual.Count);
        Assert.All(actual, x => Assert.Equal(0, x.Value));
    }

    [Fact]
    public void Fill_ItemsWithOtherOffsets_LandInTheSameBucketAsTheirInstant()
    {
        // Arrange: 11:20 at +01:00 is 10:20 UTC, so it belongs to the 10:15 UTC bucket
        var items = new[] { new Point(new DateTimeOffset(2025, 1, 1, 11, 20, 0, TimeSpan.FromHours(1)), 7) };

        // Act
        var actual = TimeBucketHelper.Fill(items, x => x.Time, Start, End, Quarter, time => new Point(time, 0));

        // Assert
        Assert.Equal(7, actual[1].Value);
    }

    [Fact]
    public void Fill_TwoItemsInOneBucket_Throws()
    {
        // Arrange
        var items = new[]
        {
            new Point(new DateTimeOffset(2025, 1, 1, 10, 15, 0, TimeSpan.Zero), 1),
            new Point(new DateTimeOffset(2025, 1, 1, 10, 20, 0, TimeSpan.Zero), 2),
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => TimeBucketHelper.Fill(items, x => x.Time, Start, End, Quarter, time => new Point(time, 0)));
    }

    [Fact]
    public void Fill_EmptyRange_ReturnsNoBuckets()
    {
        // Act
        var actual = TimeBucketHelper.Fill(Array.Empty<Point>(), x => x.Time, End, Start, Quarter, time => new Point(time, 0));

        // Assert
        Assert.Empty(actual);
    }

    [Fact]
    public void Fill_InvalidArguments_Throw()
    {
        // Arrange
        var items = Array.Empty<Point>();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => TimeBucketHelper.Fill(null!, x => x.Time, Start, End, Quarter, time => new Point(time, 0)));
        Assert.Throws<ArgumentNullException>(
            () => TimeBucketHelper.Fill(items, null!, Start, End, Quarter, time => new Point(time, 0)));
        Assert.Throws<ArgumentNullException>(
            () => TimeBucketHelper.Fill(items, x => x.Time, Start, End, Quarter, null!));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => TimeBucketHelper.Fill(items, x => x.Time, Start, End, TimeSpan.Zero, time => new Point(time, 0)));
    }

    private sealed record Point(DateTimeOffset Time, int Value);
}