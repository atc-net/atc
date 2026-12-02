namespace Atc.Tests.Extensions.BaseTypes;

/// <summary>
/// Unit tests for the calendar and bucketing members of <see cref="DateTimeExtensions"/>.
/// The older members are tested in <see cref="DateTimeExtensionsTests"/>.
/// </summary>
public class DateTimeCalendarExtensionsTests
{
    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void FloorTo_RoundsDownAndKeepsTheKind(DateTimeKind kind)
    {
        // Arrange
        var value = new DateTime(2025, 1, 1, 10, 37, 12, kind);

        // Act
        var actual = value.FloorTo(TimeSpan.FromMinutes(15));

        // Assert
        Assert.Equal(new DateTime(2025, 1, 1, 10, 30, 0, kind), actual);
        Assert.Equal(kind, actual.Kind);
    }

    [Fact]
    public void FloorTo_SevenDays_StartsOnMonday()
    {
        // Arrange: Wednesday 8 January 2025
        var value = new DateTime(2025, 1, 8, 10, 0, 0);

        // Act
        var actual = value.FloorTo(TimeSpan.FromDays(7));

        // Assert
        Assert.Equal(new DateTime(2025, 1, 6), actual);
    }

    [Fact]
    public void CeilingTo_RoundsUpAndKeepsABoundaryUnchanged()
    {
        // Arrange
        var between = new DateTime(2025, 1, 1, 10, 37, 0);
        var onBoundary = new DateTime(2025, 1, 1, 10, 45, 0);

        // Act & Assert
        Assert.Equal(onBoundary, between.CeilingTo(TimeSpan.FromMinutes(15)));
        Assert.Equal(onBoundary, onBoundary.CeilingTo(TimeSpan.FromMinutes(15)));
    }

    [Fact]
    public void FloorTo_IntervalNotPositive_Throws()
    {
        // Arrange
        var value = new DateTime(2025, 1, 1, 10, 37, 0);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => value.FloorTo(TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => value.CeilingTo(TimeSpan.FromTicks(-1)));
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
        var value = new DateTime(2025, 1, 8, 15, 20, 0, DateTimeKind.Utc);

        // Act
        var actual = value.StartOfWeek(firstDayOfWeek);

        // Assert
        Assert.Equal(new DateTime(2025, 1, expectedDay, 0, 0, 0, DateTimeKind.Utc), actual);
        Assert.Equal(DateTimeKind.Utc, actual.Kind);
    }

    [Fact]
    public void EndOfWeek_ReturnsTheLastTickOfTheWeek()
    {
        // Arrange
        var value = new DateTime(2025, 1, 8, 15, 20, 0);

        // Act
        var actual = value.EndOfWeek();

        // Assert
        Assert.Equal(new DateTime(2025, 1, 13).AddTicks(-1), actual);
    }

    [Fact]
    public void StartOfYear_And_EndOfYear_KeepTheKind()
    {
        // Arrange
        var value = new DateTime(2025, 7, 8, 15, 20, 0, DateTimeKind.Utc);

        // Act
        var start = value.StartOfYear();
        var end = value.EndOfYear();

        // Assert
        Assert.Equal(new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), start);
        Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddTicks(-1), end);
        Assert.Equal(DateTimeKind.Utc, end.Kind);
    }

    [Fact]
    public void EndOfYear_LastYear_DoesNotOverflow()
    {
        // Act
        var actual = new DateTime(9999, 6, 1).EndOfYear();

        // Assert
        Assert.Equal(DateTime.MaxValue, actual);
    }
}