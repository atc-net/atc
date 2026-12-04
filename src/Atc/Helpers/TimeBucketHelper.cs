namespace Atc.Helpers;

/// <summary>
/// Helps turn time-series data into evenly spaced buckets, for example for a chart or a histogram.
/// </summary>
public static class TimeBucketHelper
{
    private static readonly TimeSpan[] RoundBucketSizes =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(10),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30),
        TimeSpan.FromMinutes(1),
        TimeSpan.FromMinutes(5),
        TimeSpan.FromMinutes(10),
        TimeSpan.FromMinutes(15),
        TimeSpan.FromMinutes(30),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(2),
        TimeSpan.FromHours(3),
        TimeSpan.FromHours(6),
        TimeSpan.FromHours(12),
        TimeSpan.FromDays(1),
        TimeSpan.FromDays(7),
    ];

    /// <summary>
    /// Picks a round bucket size (such as 5 minutes, 1 hour or 1 day) that splits a time window into
    /// at most <paramref name="maxBuckets"/> buckets.
    /// </summary>
    /// <remarks>
    /// The sizes tried, smallest first, are 1, 5, 10, 15 and 30 seconds; 1, 5, 10, 15 and 30 minutes;
    /// 1, 2, 3, 6 and 12 hours; 1 day and 1 week. A window too long for one week per bucket gets a
    /// whole number of weeks.
    /// </remarks>
    /// <param name="window">The length of the time window.</param>
    /// <param name="maxBuckets">The most buckets the window may be split into.</param>
    /// <returns>The smallest round bucket size that gives at most <paramref name="maxBuckets"/> buckets.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="window"/> is zero or negative, or <paramref name="maxBuckets"/> is less than 1.
    /// </exception>
    public static TimeSpan GetBucketSize(
        TimeSpan window,
        int maxBuckets = 200)
    {
        var windowTicks = CalendarMath.GetPositiveTicks(window, nameof(window));

        if (maxBuckets < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxBuckets), maxBuckets, "At least one bucket is needed.");
        }

        foreach (var size in RoundBucketSizes)
        {
            if (CountBuckets(windowTicks, size.Ticks) <= maxBuckets)
            {
                return size;
            }
        }

        var weekTicks = TimeSpan.FromDays(7).Ticks;
        var weeks = CountBuckets(CountBuckets(windowTicks, maxBuckets), weekTicks);

        // A window near TimeSpan.MaxValue would overflow; the largest whole number of weeks is the limit.
        return TimeSpan.FromTicks(System.Math.Min(weeks, long.MaxValue / weekTicks) * weekTicks);
    }

    /// <summary>
    /// Turns a sparse, bucketed time series (for example the result of a query that groups by time)
    /// into a complete series: one item for every bucket from <paramref name="start"/> up to
    /// <paramref name="end"/>, with an empty item where the series has no data.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The first bucket starts at <paramref name="start"/> rounded down to a whole bucket
    /// (see <see cref="DateTimeOffsetExtensions.FloorTo(DateTimeOffset, TimeSpan)"/>), and buckets
    /// follow every <paramref name="bucketSize"/> while they start before <paramref name="end"/>.
    /// </para>
    /// <para>
    /// An item belongs to the bucket its time falls in. Items before the first bucket or from
    /// <paramref name="end"/> on are left out.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The type of the items in the series.</typeparam>
    /// <param name="items">The items of the series, in any order.</param>
    /// <param name="timeSelector">Returns the time of an item.</param>
    /// <param name="start">The start of the range (inclusive).</param>
    /// <param name="end">The end of the range (exclusive).</param>
    /// <param name="bucketSize">The length of each bucket.</param>
    /// <param name="createEmpty">Creates the item for a bucket without data, given the bucket's start.</param>
    /// <returns>One item per bucket, in time order; empty when <paramref name="end"/> is not after <paramref name="start"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/>, <paramref name="timeSelector"/> or <paramref name="createEmpty"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bucketSize"/> is zero or negative.</exception>
    /// <exception cref="ArgumentException">Two items fall in the same bucket.</exception>
    public static IReadOnlyList<T> Fill<T>(
        IEnumerable<T> items,
        Func<T, DateTimeOffset> timeSelector,
        DateTimeOffset start,
        DateTimeOffset end,
        TimeSpan bucketSize,
        Func<DateTimeOffset, T> createEmpty)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(timeSelector);
        ArgumentNullException.ThrowIfNull(createEmpty);
        var bucketTicks = CalendarMath.GetPositiveTicks(bucketSize, nameof(bucketSize));

        var firstBucket = start.FloorTo(bucketSize);
        var itemsByBucket = new Dictionary<long, T>();

        foreach (var item in items)
        {
            var time = timeSelector(item);
            if (time < firstBucket || time >= end)
            {
                continue;
            }

            var bucket = time.FloorTo(bucketSize).UtcTicks;
            if (itemsByBucket.ContainsKey(bucket))
            {
                throw new ArgumentException(
                    $"More than one item falls in the bucket starting at {time.FloorTo(bucketSize):O}.",
                    nameof(items));
            }

            itemsByBucket.Add(bucket, item);
        }

        var result = new List<T>();

        for (var bucketStart = firstBucket; bucketStart < end; bucketStart = bucketStart.AddTicks(bucketTicks))
        {
            result.Add(itemsByBucket.TryGetValue(bucketStart.UtcTicks, out var item)
                ? item
                : createEmpty(bucketStart));
        }

        return result;
    }

    private static long CountBuckets(
        long windowTicks,
        long bucketTicks)
        => (windowTicks / bucketTicks) + (windowTicks % bucketTicks == 0 ? 0 : 1);
}