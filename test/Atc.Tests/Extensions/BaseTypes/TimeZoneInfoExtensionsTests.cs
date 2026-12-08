namespace Atc.Tests.Extensions.BaseTypes;

public class TimeZoneInfoExtensionsTests
{
    // Copenhagen in 2025: clocks jump from 02:00 to 03:00 on 30 March and from 03:00 back to 02:00 on 26 October.
    private static readonly TimeZoneInfo Copenhagen = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    [Fact]
    public void ToDateTimeOffset_OrdinaryTime_UsesTheOffsetInEffect()
    {
        // Act
        var actual = Copenhagen.ToDateTimeOffset(new DateTime(2025, 6, 1, 12, 0, 0));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 6, 1, 12, 0, 0, TimeSpan.FromHours(2)), actual);
        Assert.Equal(TimeSpan.FromHours(2), actual.Offset);
    }

    [Fact]
    public void ToDateTimeOffset_TimeInTheSpringForwardGap_MovesForwardByTheGap()
    {
        // Act
        var actual = Copenhagen.ToDateTimeOffset(new DateTime(2025, 3, 30, 2, 30, 0));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 3, 30, 0, TimeSpan.FromHours(2)), actual);
        Assert.Equal(TimeSpan.FromHours(2), actual.Offset);
    }

    [Fact]
    public void ToDateTimeOffset_TimeThatOccursTwice_ResolvesToTheFirstOccurrence()
    {
        // Act
        var actual = Copenhagen.ToDateTimeOffset(new DateTime(2025, 10, 26, 2, 30, 0));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 10, 26, 0, 30, 0, TimeSpan.Zero), actual.ToUniversalTime());
        Assert.Equal(TimeSpan.FromHours(2), actual.Offset);
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void ToDateTimeOffset_IgnoresTheKind(DateTimeKind kind)
    {
        // Act
        var actual = Copenhagen.ToDateTimeOffset(new DateTime(2025, 1, 15, 8, 0, 0, kind));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 1, 15, 8, 0, 0, TimeSpan.FromHours(1)), actual);
    }

    [Fact]
    public void ToDateTimeOffset_DateAndTime_MatchesTheDateTimeOverload()
    {
        // Act
        var actual = Copenhagen.ToDateTimeOffset(new DateOnly(2025, 3, 30), new TimeOnly(2, 30));

        // Assert
        Assert.Equal(new DateTimeOffset(2025, 3, 30, 3, 30, 0, TimeSpan.FromHours(2)), actual);
    }

    [Theory]
    [InlineData("America/Vancouver", "2026-03-08T02:30:00", "2026-03-08T03:30:00-07:00")]
    [InlineData("America/Vancouver", "2026-11-01T01:30:00", "2026-11-01T01:30:00-07:00")]
    [InlineData("America/Asuncion", "2023-10-01T00:00:00", "2023-10-01T01:00:00-03:00")]
    public void ToDateTimeOffset_ClockChangeStoredAsBaseOffsetChange_ResolvesLikeAnyOther(
        string timeZoneId,
        string localDateTime,
        string expected)
    {
        // Arrange
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

        // Act
        var actual = timeZone.ToDateTimeOffset(DateTime.Parse(localDateTime, CultureInfo.InvariantCulture));

        // Assert
        var expectedValue = DateTimeOffset.Parse(expected, CultureInfo.InvariantCulture);
        Assert.Equal(expectedValue, actual);
        Assert.Equal(expectedValue.Offset, actual.Offset);
    }

    [Fact]
    public void ToDateTimeOffset_NullTimeZone_Throws()
    {
        // Arrange
        TimeZoneInfo? timeZone = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => timeZone!.ToDateTimeOffset(new DateTime(2025, 1, 1)));
    }
}