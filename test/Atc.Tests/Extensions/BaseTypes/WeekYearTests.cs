namespace Atc.Tests.Extensions.BaseTypes;

/// <summary>
/// Tests the ISO 8601 week-numbering year extensions. Atc.NetStandard.Tests runs the same tests against the netstandard2.0 build of Atc.
/// </summary>
public class WeekYearTests
{
    [Theory]
    [InlineData(2025, 2025, 12, 28)]
    [InlineData(2026, 2025, 12, 29)]
    [InlineData(2026, 2025, 12, 31)]
    [InlineData(2026, 2026, 1, 1)]
    [InlineData(2020, 2021, 1, 3)]
    [InlineData(2021, 2021, 1, 4)]
    [InlineData(1, 1, 1, 1)]
    [InlineData(9999, 9999, 12, 31)]
    public void GetWeekYear_AtYearBoundary(
        int expected,
        int year,
        int month,
        int day)
    {
        // Arrange
        var date = new DateTime(year, month, day);
        var dateTimeOffset = new DateTimeOffset(date, TimeSpan.Zero);

        // Act
        var actual = date.GetWeekYear();
        var actualOffset = dateTimeOffset.GetWeekYear();

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expected, actualOffset);
    }

    [Fact]
    public void GetWeekYear_MatchesIsoWeek()
    {
        // Arrange
        var firstDate = new DateTime(2000, 1, 1);
        var dates = Enumerable
            .Range(0, (new DateTime(2101, 1, 1) - firstDate).Days)
            .Select(days => firstDate.AddDays(days))
            .ToList();

        // Act
        var actual = dates.ConvertAll(date => date.GetWeekYear());

        // Assert
        var expected = dates.ConvertAll(ISOWeek.GetYear);
        Assert.Equal(expected, actual);
    }
}