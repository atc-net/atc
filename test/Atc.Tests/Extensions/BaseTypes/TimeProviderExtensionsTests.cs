namespace Atc.Tests.Extensions.BaseTypes;

public class TimeProviderExtensionsTests
{
    private static readonly TimeZoneInfo Copenhagen = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    [Theory]
    [InlineData("2025-12-31T22:30:00+00:00", 2025, 12, 31)]
    [InlineData("2025-12-31T23:30:00+00:00", 2026, 1, 1)]
    public void GetToday_ReturnsTheDateInTheTimeZone(
        string now,
        int year,
        int month,
        int day)
    {
        // Arrange
        var timeProvider = new FixedTimeProvider(DateTimeOffset.Parse(now, CultureInfo.InvariantCulture));

        // Act
        var actual = timeProvider.GetToday(Copenhagen);

        // Assert
        Assert.Equal(new DateOnly(year, month, day), actual);
    }

    [Fact]
    public void GetToday_NullTimeProvider_Throws()
    {
        // Arrange
        TimeProvider? timeProvider = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => timeProvider!.GetToday(Copenhagen));
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
            => utcNow;
    }
}