namespace Atc.Tests.Extensions.BaseTypes;

public class DateOnlyExtensionsTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, 6, 12)]
    [InlineData(DayOfWeek.Sunday, 5, 11)]
    [InlineData(DayOfWeek.Wednesday, 8, 14)]
    public void StartOfWeek_And_EndOfWeek(
        DayOfWeek firstDayOfWeek,
        int expectedStartDay,
        int expectedEndDay)
    {
        // Arrange: Wednesday 8 January 2025
        var date = new DateOnly(2025, 1, 8);

        // Act & Assert
        Assert.Equal(new DateOnly(2025, 1, expectedStartDay), date.StartOfWeek(firstDayOfWeek));
        Assert.Equal(new DateOnly(2025, 1, expectedEndDay), date.EndOfWeek(firstDayOfWeek));
    }

    [Theory]
    [InlineData(2024, 2, 29)]
    [InlineData(2025, 2, 28)]
    [InlineData(2025, 4, 30)]
    public void StartOfMonth_And_EndOfMonth(
        int year,
        int month,
        int expectedLastDay)
    {
        // Arrange
        var date = new DateOnly(year, month, 15);

        // Act & Assert
        Assert.Equal(new DateOnly(year, month, 1), date.StartOfMonth());
        Assert.Equal(new DateOnly(year, month, expectedLastDay), date.EndOfMonth());
    }

    [Fact]
    public void StartOfYear_And_EndOfYear()
    {
        // Arrange
        var date = new DateOnly(2025, 7, 8);

        // Act & Assert
        Assert.Equal(new DateOnly(2025, 1, 1), date.StartOfYear());
        Assert.Equal(new DateOnly(2025, 12, 31), date.EndOfYear());
    }

    [Fact]
    public void SplitIntoPeriods_MonthEndStart_KeepsLandingOnMonthEnds()
    {
        // Arrange
        var from = new DateOnly(2025, 1, 31);
        var to = new DateOnly(2025, 4, 15);

        // Act
        var actual = from.SplitIntoPeriods(to, maxMonths: 1);

        // Assert
        Assert.Equal(
            [
                (new DateOnly(2025, 1, 31), new DateOnly(2025, 2, 28)),
                (new DateOnly(2025, 2, 28), new DateOnly(2025, 3, 31)),
                (new DateOnly(2025, 3, 31), to),
            ],
            actual);
    }

    [Fact]
    public void SplitIntoPeriods_SeveralMonthsPerPeriod()
    {
        // Arrange
        var from = new DateOnly(2024, 1, 1);
        var to = new DateOnly(2025, 1, 1);

        // Act
        var actual = from.SplitIntoPeriods(to, maxMonths: 5);

        // Assert
        Assert.Equal(
            [
                (new DateOnly(2024, 1, 1), new DateOnly(2024, 6, 1)),
                (new DateOnly(2024, 6, 1), new DateOnly(2024, 11, 1)),
                (new DateOnly(2024, 11, 1), to),
            ],
            actual);
    }

    [Fact]
    public void SplitIntoPeriods_RangeEndingNearTheLastDate_DoesNotOverflow()
    {
        // Arrange
        var from = new DateOnly(9999, 6, 1);
        var to = DateOnly.MaxValue;

        // Act
        var actual = from.SplitIntoPeriods(to, maxMonths: 12);

        // Assert
        Assert.Equal([(from, to)], actual);
    }

    [Fact]
    public void SplitIntoPeriods_EmptyRange_ReturnsNoPeriods()
    {
        // Arrange
        var date = new DateOnly(2025, 1, 1);

        // Act & Assert
        Assert.Empty(date.SplitIntoPeriods(date, maxMonths: 1));
        Assert.Empty(date.SplitIntoPeriods(date.AddDays(-1), maxMonths: 1));
    }

    [Fact]
    public void SplitIntoPeriods_MaxMonthsLessThanOne_Throws()
    {
        // Arrange
        var date = new DateOnly(2025, 1, 1);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => date.SplitIntoPeriods(date.AddMonths(2), maxMonths: 0));
    }
}