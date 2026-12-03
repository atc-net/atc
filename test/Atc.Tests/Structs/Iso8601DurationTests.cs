namespace Atc.Tests.Structs;

public class Iso8601DurationTests
{
    [Theory]
    [InlineData("P1Y", 1, 0, 0, 0L, false)]
    [InlineData("P1M", 0, 1, 0, 0L, false)]
    [InlineData("P2W", 0, 0, 14, 0L, false)]
    [InlineData("P1W3D", 0, 0, 10, 0L, false)]
    [InlineData("P1DT12H", 0, 0, 1, 12 * TimeSpan.TicksPerHour, false)]
    [InlineData("PT15M", 0, 0, 0, 15 * TimeSpan.TicksPerMinute, false)]
    [InlineData("PT1.5H", 0, 0, 0, 90 * TimeSpan.TicksPerMinute, false)]
    [InlineData("PT0,25S", 0, 0, 0, TimeSpan.TicksPerSecond / 4, false)]
    [InlineData("P1Y2M3DT4H5M6.5S", 1, 2, 3, (4 * TimeSpan.TicksPerHour) + (5 * TimeSpan.TicksPerMinute) + (65 * TimeSpan.TicksPerSecond / 10), false)]
    [InlineData("-P1D", 0, 0, 1, 0L, true)]
    [InlineData("PT36H", 0, 0, 0, 36 * TimeSpan.TicksPerHour, false)]
    [InlineData("PT0S", 0, 0, 0, 0L, false)]
    public void TryParse_Valid(
        string input,
        int expectedYears,
        int expectedMonths,
        int expectedDays,
        long expectedTimeTicks,
        bool expectedIsNegative)
    {
        // Act
        var actual = Iso8601Duration.TryParse(input, out var duration);

        // Assert
        Assert.True(actual);
        Assert.Equal(expectedYears, duration.Years);
        Assert.Equal(expectedMonths, duration.Months);
        Assert.Equal(expectedDays, duration.Days);
        Assert.Equal(expectedTimeTicks, duration.Time.Ticks);
        Assert.Equal(expectedIsNegative, duration.IsNegative);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("P")]
    [InlineData("-P")]
    [InlineData("PT")]
    [InlineData("P1DT")]
    [InlineData("1D")]
    [InlineData("P1H")]
    [InlineData("PT1D")]
    [InlineData("P1.5Y")]
    [InlineData("P1.5D")]
    [InlineData("PT1.5H30M")]
    [InlineData("P-1D")]
    [InlineData("P1D ")]
    [InlineData("p1d")]
    [InlineData("P99999999999Y")]
    [InlineData("P400000000W")]
    [InlineData("PT99999999999999999H")]
    public void TryParse_Invalid(string? input)
    {
        // Act
        var actual = Iso8601Duration.TryParse(input, out var duration);

        // Assert
        Assert.False(actual);
        Assert.Equal(Iso8601Duration.Zero, duration);
    }

    [Fact]
    public void Parse_Valid()
    {
        // Act
        var actual = Iso8601Duration.Parse("P1M");

        // Assert
        Assert.Equal(new Iso8601Duration(0, 1, 0, TimeSpan.Zero), actual);
    }

    [Fact]
    public void Parse_Invalid_ThrowsFormatException()
    {
        // Act & Assert
        var exception = Assert.Throws<FormatException>(() => Iso8601Duration.Parse("1 month"));
        Assert.Contains("1 month", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("P1Y", "P1Y")]
    [InlineData("P2W", "P14D")]
    [InlineData("P1Y2M3DT4H5M6.5S", "P1Y2M3DT4H5M6.5S")]
    [InlineData("PT1.5H", "PT1H30M")]
    [InlineData("PT90M", "PT1H30M")]
    [InlineData("PT36H", "PT36H")]
    [InlineData("PT0.0000001S", "PT0.0000001S")]
    [InlineData("-P1DT1S", "-P1DT1S")]
    [InlineData("PT0S", "PT0S")]
    [InlineData("-PT0S", "PT0S")]
    [InlineData("P0D", "PT0S")]
    public void ToString_IsCanonical(
        string input,
        string expected)
    {
        // Act
        var actual = Iso8601Duration.Parse(input).ToString();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Equality_WeeksEqualDays()
    {
        // Act & Assert
        Assert.Equal(Iso8601Duration.Parse("P2W"), Iso8601Duration.Parse("P14D"));
        Assert.NotEqual(Iso8601Duration.Parse("P1D"), Iso8601Duration.Parse("PT24H"));
        Assert.Equal(Iso8601Duration.Parse("-PT0S"), Iso8601Duration.Zero);
    }

    [Fact]
    public void Constructor_NegativeComponent_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Iso8601Duration(-1, 0, 0, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Iso8601Duration(0, -1, 0, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Iso8601Duration(0, 0, -1, TimeSpan.Zero));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Iso8601Duration(0, 0, 0, TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void IsZero_And_HasYearsOrMonths()
    {
        // Act & Assert
        Assert.True(Iso8601Duration.Zero.IsZero);
        Assert.False(Iso8601Duration.Parse("PT1S").IsZero);
        Assert.True(Iso8601Duration.Parse("P1M").HasYearsOrMonths);
        Assert.False(Iso8601Duration.Parse("P30D").HasYearsOrMonths);
    }

    [Theory]
    [InlineData(90)]
    [InlineData(-90)]
    [InlineData(0)]
    public void FromTimeSpan_RoundTrips(int minutes)
    {
        // Arrange
        var timeSpan = TimeSpan.FromMinutes(minutes);

        // Act
        var duration = Iso8601Duration.FromTimeSpan(timeSpan);

        // Assert
        Assert.Equal(minutes < 0, duration.IsNegative);
        Assert.True(duration.TryGetTimeSpan(out var actual));
        Assert.Equal(timeSpan, actual);
    }

    [Fact]
    public void FromTimeSpan_MinValue_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Iso8601Duration.FromTimeSpan(TimeSpan.MinValue));
    }

    [Theory]
    [InlineData("P1DT2H", true, 26 * 60)]
    [InlineData("-PT15M", true, -15)]
    [InlineData("P1M", false, 0)]
    [InlineData("P1Y", false, 0)]
    public void TryGetTimeSpan(
        string input,
        bool expected,
        int expectedMinutes)
    {
        // Act
        var actual = Iso8601Duration.Parse(input).TryGetTimeSpan(out var timeSpan);

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), timeSpan);
    }
}