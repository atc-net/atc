namespace Atc.Tests.Extensions.BaseTypes;

/// <summary>
/// Unit tests for the calendar, bucketing and time-zone members of <see cref="DateTimeOffsetExtensions"/>.
/// The older members are tested in <see cref="DateTimeOffsetExtensionsTests"/>.
/// </summary>
public class DateTimeOffsetCalendarExtensionsTests
{
    // Copenhagen in 2025: clocks jump from 02:00 to 03:00 on 30 March and from 03:00 back to 02:00 on 26 October.
    private static readonly TimeZoneInfo Copenhagen = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    // A zone whose clocks jump from 00:00 to 01:00 on the first Sunday of April (6 April in 2025),
    // so that day has no midnight, and fall back from 01:00 to 00:00 on the last Sunday of October
    // (26 October in 2025), so that day has two midnights.
    private static readonly TimeZoneInfo MidnightGapZone = TimeZoneInfo.CreateCustomTimeZone(
        "Test/MidnightGap",
        TimeSpan.Zero,
        "Midnight gap",
        "Midnight gap standard",
        "Midnight gap daylight",
        [
            TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
                new DateTime(2000, 1, 1),
                new DateTime(2099, 12, 31),
                TimeSpan.FromHours(1),
                TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 0, 0, 0), 4, 1, DayOfWeek.Sunday),
                TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 1, 0, 0), 10, 5, DayOfWeek.Sunday)),
        ]);

    private static readonly TimeSpan PlusOne = TimeSpan.FromHours(1);
    private static readonly TimeSpan PlusTwo = TimeSpan.FromHours(2);

    [Theory]
    [InlineData(15, 10, 30)]
    [InlineData(60, 10, 0)]
    [InlineData(1, 10, 37)]
    public void FloorTo_RoundsDownAndKeepsTheOffset(
        int intervalMinutes,
        int expectedHour,
        int expectedMinute)
    {
        // Arrange
        var value = new DateTimeOffset(2025, 1, 1, 10, 37, 12, PlusTwo);

        // Act
        var actual = value.FloorTo(TimeSpan.FromMinutes(intervalMinutes));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 1, expectedHour, expectedMinute, 0, PlusTwo), actual);
        Assert.Equal(PlusTwo, actual.Offset);
    }

    [Fact]
    public void FloorTo_AlignsBucketsInUtc()
    {
        // Arrange: 10:37 at +05:30 is 05:07 UTC, so its hour bucket starts at 05:00 UTC.
        var offset = new TimeSpan(5, 30, 0);
        var value = new DateTimeOffset(2025, 1, 1, 10, 37, 0, offset);

        // Act
        var actual = value.FloorTo(TimeSpan.FromHours(1));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 1, 10, 30, 0, offset), actual);
    }

    [Fact]
    public void CeilingTo_RoundsUpAndKeepsABoundaryUnchanged()
    {
        // Arrange
        var between = new DateTimeOffset(2025, 1, 1, 10, 37, 0, PlusTwo);
        var onBoundary = new DateTimeOffset(2025, 1, 1, 10, 45, 0, PlusTwo);

        // Act & Assert
        Assert.Equal(onBoundary, between.CeilingTo(TimeSpan.FromMinutes(15)));
        Assert.Equal(onBoundary, onBoundary.CeilingTo(TimeSpan.FromMinutes(15)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void FloorTo_IntervalNotPositive_Throws(int seconds)
    {
        // Arrange
        var value = new DateTimeOffset(2025, 1, 1, 10, 37, 0, TimeSpan.Zero);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => value.FloorTo(TimeSpan.FromSeconds(seconds)));
        Assert.Throws<ArgumentOutOfRangeException>(() => value.CeilingTo(TimeSpan.FromSeconds(seconds)));
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, 6)]
    [InlineData(DayOfWeek.Sunday, 5)]
    [InlineData(DayOfWeek.Wednesday, 8)]
    public void StartOfWeek_ReturnsMidnightOnTheFirstDayOfTheWeek(
        DayOfWeek firstDayOfWeek,
        int expectedDay)
    {
        // Arrange: Wednesday 8 January 2025
        var value = new DateTimeOffset(2025, 1, 8, 15, 20, 0, PlusOne);

        // Act
        var actual = value.StartOfWeek(firstDayOfWeek);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, expectedDay, 0, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void EndOfWeek_ReturnsTheLastTickOfTheWeek()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 1, 8, 15, 20, 0, PlusOne);

        // Act
        var actual = value.EndOfWeek();

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 13, 0, 0, 0, PlusOne).AddTicks(-1), actual);
    }

    [Fact]
    public void StartOfYear_And_EndOfYear_KeepTheOffset()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 7, 8, 15, 20, 0, PlusTwo);

        // Act & Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 1, 0, 0, 0, PlusTwo), value.StartOfYear());
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, PlusTwo).AddTicks(-1), value.EndOfYear());
    }

    [Fact]
    public void StartOfDay_TimeZone_UsesTheOffsetAtMidnightOnADaylightSavingDay()
    {
        // Arrange: noon UTC on the day Copenhagen moves from +01:00 to +02:00
        var value = new DateTimeOffset(2025, 3, 30, 12, 0, 0, TimeSpan.Zero);

        // Act
        var actual = value.StartOfDay(Copenhagen);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 0, 0, 0, PlusOne), actual);
        Assert.Equal(PlusOne, actual.Offset);
    }

    [Fact]
    public void StartOfDay_TimeZone_UsesTheLocalDateNotTheUtcDate()
    {
        // Arrange: 23:30 UTC on 31 December is already 1 January in Copenhagen
        var value = new DateTimeOffset(2025, 12, 31, 23, 30, 0, TimeSpan.Zero);

        // Act
        var actual = value.StartOfDay(Copenhagen);

        // Assert
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void StartOfWeek_TimeZone_ReturnsLocalMidnightOnMonday()
    {
        // Arrange: Wednesday 2 April 2025, after the change to summer time; the week started on Monday 31 March
        var value = new DateTimeOffset(2025, 4, 2, 9, 0, 0, TimeSpan.Zero);

        // Act
        var actual = value.StartOfWeek(Copenhagen);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 3, 31, 0, 0, 0, PlusTwo), actual);
    }

    [Fact]
    public void StartOfMonth_TimeZone_UsesTheOffsetAtTheStartOfTheMonth()
    {
        // Arrange: 1 November 2025 at noon; the month started in winter time, after the October change
        var value = new DateTimeOffset(2025, 11, 1, 12, 0, 0, PlusOne);

        // Act
        var actual = value.StartOfMonth(Copenhagen);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 11, 1, 0, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void StartOfMonth_TimeZone_MonthThatStartedInADifferentOffset()
    {
        // Arrange: 15 October 2025 is summer time (+02:00) and so was 1 October
        var october = new DateTimeOffset(2025, 10, 30, 12, 0, 0, PlusOne);

        // Act
        var actual = october.StartOfMonth(Copenhagen);

        // Assert: the month started at +02:00 even though the instant is at +01:00
        Assert.Equal(new DateTimeOffset(2025, 10, 1, 0, 0, 0, PlusTwo), actual);
        Assert.Equal(PlusTwo, actual.Offset);
    }

    [Fact]
    public void StartOfYear_TimeZone_ReturnsLocalMidnightOnTheFirstOfJanuary()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 7, 1, 12, 0, 0, TimeSpan.Zero);

        // Act
        var actual = value.StartOfYear(Copenhagen);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 1, 0, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void StartOfPeriod_DayWithoutMidnight_StartsAfterTheGap()
    {
        // Arrange: noon on 6 April 2025 in a zone that skips from 00:00 to 01:00 that day
        var value = new DateTimeOffset(2025, 4, 6, 12, 0, 0, PlusOne);

        // Act
        var actual = value.StartOfPeriod(CalendarPeriod.Day, MidnightGapZone);

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 4, 6, 1, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void StartOfPeriod_SystemZoneDayWithoutMidnight_StartsAfterTheGap()
    {
        // Arrange: noon on 1 October 2023 in Asuncion, where the clocks jumped from 00:00 to 01:00 that day
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Asuncion");
        var value = new DateTimeOffset(2023, 10, 1, 12, 0, 0, TimeSpan.FromHours(-3));

        // Act
        var actual = value.StartOfPeriod(CalendarPeriod.Day, timeZone);

        // Assert
        Assert.Equal(new DateTimeOffset(2023, 10, 1, 4, 0, 0, TimeSpan.Zero), actual.ToUniversalTime());
        Assert.True(actual.IsStartOfPeriod(CalendarPeriod.Day, timeZone));
    }

    [Fact]
    public void StartOfPeriod_DayWithTwoMidnights_StartsAtTheFirst()
    {
        // Arrange: noon on 26 October 2025, when the clocks fall back from 01:00 to 00:00
        var value = new DateTimeOffset(2025, 10, 26, 12, 0, 0, TimeSpan.Zero);

        // Act
        var actual = value.StartOfPeriod(CalendarPeriod.Day, MidnightGapZone);

        // Assert: the first midnight is still in summer time, one hour before the second
        Assert.Equal(new DateTimeOffset(2025, 10, 26, 0, 0, 0, PlusOne), actual);
        Assert.Equal(new DateTimeOffset(2025, 10, 25, 23, 0, 0, TimeSpan.Zero), actual.ToUniversalTime());
    }

    [Theory]
    [InlineData(CalendarPeriod.Day, 2025, 3, 30)]
    [InlineData(CalendarPeriod.Week, 2025, 3, 24)]
    [InlineData(CalendarPeriod.Month, 2025, 3, 1)]
    [InlineData(CalendarPeriod.Year, 2025, 1, 1)]
    public void StartOfPeriod_ReturnsLocalMidnightOfThePeriodStart(
        CalendarPeriod period,
        int year,
        int month,
        int day)
    {
        // Arrange: Sunday 30 March 2025, 15:00 in Copenhagen
        var value = new DateTimeOffset(2025, 3, 30, 15, 0, 0, PlusTwo);

        // Act
        var actual = value.StartOfPeriod(period, Copenhagen);

        // Assert
        Assert.Equal(Copenhagen.ToDateTimeOffset(new DateTime(year, month, day)), actual);
    }

    [Fact]
    public void StartOfPeriod_UnknownPeriod_Throws()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 3, 30, 15, 0, 0, PlusTwo);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => value.StartOfPeriod((CalendarPeriod)42, Copenhagen));
    }

    [Fact]
    public void StartOfPeriod_NullTimeZone_Throws()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 3, 30, 15, 0, 0, PlusTwo);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => value.StartOfPeriod(CalendarPeriod.Day, null!));
    }

    [Theory]
    [InlineData("2025-03-30T00:00:00+01:00", CalendarPeriod.Day, true)]
    [InlineData("2025-03-29T23:00:00+00:00", CalendarPeriod.Day, true)]
    [InlineData("2025-03-30T00:00:00+02:00", CalendarPeriod.Day, false)]
    [InlineData("2025-03-31T00:00:00+02:00", CalendarPeriod.Week, true)]
    [InlineData("2025-03-30T00:00:00+01:00", CalendarPeriod.Week, false)]
    [InlineData("2025-11-01T00:00:00+01:00", CalendarPeriod.Month, true)]
    [InlineData("2025-11-01T00:00:00+02:00", CalendarPeriod.Month, false)]
    [InlineData("2026-01-01T00:00:00+01:00", CalendarPeriod.Year, true)]
    [InlineData("2026-01-01T00:00:00+00:00", CalendarPeriod.Year, false)]
    public void IsStartOfPeriod_ComparesWithTheLocalPeriodStart(
        string instant,
        CalendarPeriod period,
        bool expected)
    {
        // Arrange
        var value = DateTimeOffset.Parse(instant, CultureInfo.InvariantCulture);

        // Act
        var actual = value.IsStartOfPeriod(period, Copenhagen);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("2025-01-15T12:00:00+00:00", "2025-01-15T13:00:00+01:00")]
    [InlineData("2025-07-15T12:00:00+00:00", "2025-07-15T14:00:00+02:00")]
    [InlineData("2025-07-15T12:00:00-05:00", "2025-07-15T19:00:00+02:00")]
    public void ToTimeZone_KeepsTheInstantAndUsesTheZoneOffset(
        string instant,
        string expected)
    {
        // Arrange
        var value = DateTimeOffset.Parse(instant, CultureInfo.InvariantCulture);
        var expectedValue = DateTimeOffset.Parse(expected, CultureInfo.InvariantCulture);

        // Act
        var actual = value.ToTimeZone(Copenhagen);

        // Assert
        Assert.Equal(expectedValue, actual);
        Assert.Equal(expectedValue.Offset, actual.Offset);
        Assert.Equal(expectedValue.DateTime, actual.DateTime);
    }

    [Fact]
    public void ToTimeZone_NullTimeZone_Throws()
    {
        // Arrange
        var value = new DateTimeOffset(2025, 1, 15, 12, 0, 0, TimeSpan.Zero);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => value.ToTimeZone(null!));
    }

    [Fact]
    public void SplitIntoPeriods_SplitsIntoFullPeriodsAndARemainder()
    {
        // Arrange
        var from = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var to = from.AddDays(10);

        // Act
        var actual = from.SplitIntoPeriods(to, TimeSpan.FromDays(3));

        // Assert
        Assert.Equal(
            [
                (from, from.AddDays(3)),
                (from.AddDays(3), from.AddDays(6)),
                (from.AddDays(6), from.AddDays(9)),
                (from.AddDays(9), to),
            ],
            actual);
    }

    [Fact]
    public void SplitIntoPeriods_RangeNotLongerThanMaxLength_IsOnePeriod()
    {
        // Arrange
        var from = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var to = from.AddDays(3);

        // Act
        var actual = from.SplitIntoPeriods(to, TimeSpan.FromDays(3));

        // Assert
        Assert.Equal([(from, to)], actual);
    }

    [Fact]
    public void SplitIntoPeriods_EmptyRange_ReturnsNoPeriods()
    {
        // Arrange
        var from = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        // Act & Assert
        Assert.Empty(from.SplitIntoPeriods(from, TimeSpan.FromDays(1)));
        Assert.Empty(from.SplitIntoPeriods(from.AddDays(-1), TimeSpan.FromDays(1)));
    }

    [Fact]
    public void SplitIntoPeriods_MaxLengthNotPositive_Throws()
    {
        // Arrange
        var from = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => from.SplitIntoPeriods(from.AddDays(1), TimeSpan.Zero));
    }

    [Theory]
    [InlineData("2025-12-31T22:30:00+00:00", 2025, 12, 31)]
    [InlineData("2025-12-31T23:30:00+00:00", 2026, 1, 1)]
    public void ToDateOnly_ReturnsTheLocalDate(
        string instant,
        int year,
        int month,
        int day)
    {
        // Arrange
        var value = DateTimeOffset.Parse(instant, CultureInfo.InvariantCulture);

        // Act
        var actual = value.ToDateOnly(Copenhagen);

        // Assert
        Assert.Equal(new DateOnly(year, month, day), actual);
    }

    [Theory]
    [InlineData("P1M", 1, "2025-02-28T10:00:00+01:00")]
    [InlineData("P1M", 3, "2025-04-30T10:00:00+01:00")]
    [InlineData("P1Y", 1, "2026-01-31T10:00:00+01:00")]
    [InlineData("P1W", 2, "2025-02-14T10:00:00+01:00")]
    [InlineData("PT15M", 4, "2025-01-31T11:00:00+01:00")]
    [InlineData("P1DT1H", 1, "2025-02-01T11:00:00+01:00")]
    [InlineData("P1D", -1, "2025-01-30T10:00:00+01:00")]
    [InlineData("-P1D", 1, "2025-01-30T10:00:00+01:00")]
    [InlineData("-P1D", -1, "2025-02-01T10:00:00+01:00")]
    [InlineData("P1M", 0, "2025-01-31T10:00:00+01:00")]
    public void Add_Iso8601Duration(
        string duration,
        int count,
        string expected)
    {
        // Arrange
        var start = new DateTimeOffset(2025, 1, 31, 10, 0, 0, PlusOne);

        // Act
        var actual = start.Add(Iso8601Duration.Parse(duration), count);

        // Assert
        Assert.Equal(DateTimeOffset.Parse(expected, CultureInfo.InvariantCulture), actual);
        Assert.Equal(PlusOne, actual.Offset);
    }

    [Fact]
    public void Add_Iso8601Duration_WithoutTimeZone_ADayIs24Hours()
    {
        // Arrange: 10:00 in Copenhagen the day before summer time starts
        var start = new DateTimeOffset(2025, 3, 29, 10, 0, 0, PlusOne);

        // Act
        var actual = start.Add(Iso8601Duration.Parse("P1D"));

        // Assert: same offset, so 11:00 on the local clock
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 10, 0, 0, PlusOne), actual);
    }

    [Fact]
    public void Add_Iso8601Duration_WithTimeZone_KeepsTheLocalTimeAcrossDaylightSaving()
    {
        // Arrange
        var start = new DateTimeOffset(2025, 3, 29, 10, 0, 0, PlusOne);

        // Act
        var actual = start.Add(Iso8601Duration.Parse("P1D"), timeZone: Copenhagen);

        // Assert: 10:00 local the next day, now in summer time
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 10, 0, 0, PlusTwo), actual);
        Assert.Equal(TimeSpan.FromHours(23), actual - start);
    }

    [Fact]
    public void Add_Iso8601Duration_WithTimeZone_StepsThroughMonthsOfLocalMidnights()
    {
        // Arrange
        var start = new DateTimeOffset(2025, 1, 1, 0, 0, 0, PlusOne);
        var month = Iso8601Duration.Parse("P1M");

        // Act
        var starts = Enumerable.Range(0, 12).Select(i => start.Add(month, i, Copenhagen)).ToList();

        // Assert
        Assert.All(starts, x => Assert.Equal(TimeSpan.Zero, x.TimeOfDay));
        Assert.Equal(new DateTimeOffset(2025, 4, 1, 0, 0, 0, PlusTwo), starts[3]);
        Assert.Equal(new DateTimeOffset(2025, 11, 1, 0, 0, 0, PlusOne), starts[10]);
    }

    [Fact]
    public void Add_Iso8601Duration_WithTimeZone_TimePartIsElapsedTime()
    {
        // Arrange: 01:00 local on the night summer time starts
        var start = new DateTimeOffset(2025, 3, 30, 1, 0, 0, PlusOne);

        // Act
        var actual = start.Add(Iso8601Duration.Parse("PT2H"), timeZone: Copenhagen);

        // Assert: two hours later is 04:00 local, because 02:00-03:00 does not exist
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 4, 0, 0, PlusTwo), actual);
        Assert.Equal(PlusTwo, actual.Offset);
    }

    [Fact]
    public void Add_Iso8601Duration_OutOfRange_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeOffset.MaxValue.Add(Iso8601Duration.Parse("P1D")));
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTimeOffset.UtcNow.Add(Iso8601Duration.Parse("P20000Y")));
        Assert.Throws<OverflowException>(() => DateTimeOffset.UtcNow.Add(Iso8601Duration.Parse("P1000000000D"), 10));
    }

    [Fact]
    public void Add_Iso8601Duration_ZeroWithTimeZone_ReturnsTheZonesOffset()
    {
        // Arrange
        var start = new DateTimeOffset(2025, 7, 1, 10, 0, 0, TimeSpan.Zero);

        // Act
        var actual = start.Add(Iso8601Duration.Parse("P1D"), 0, Copenhagen);

        // Assert
        Assert.Equal(start, actual);
        Assert.Equal(PlusTwo, actual.Offset);
    }
}