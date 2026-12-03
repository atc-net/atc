namespace Atc.Tests.Helpers;

public class DateTimeHelperTests
{
    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10-15-2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10.15.2023")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "20/15/2023")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "20152023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15/20/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "15.20.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15.10.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseUi(
        bool expected,
        int arrangeUiLcid,
        string value)
    {
        // Arrange
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(arrangeUiLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseUi(value, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseUsingSpecificCulture(
        bool expected,
        int cultureLcid,
        string value)
    {
        // Arrange
        var cultureInfo = new CultureInfo(cultureLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseUsingSpecificCulture(value, cultureInfo, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10-15-2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10.15.2023")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "20/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15/20/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "15.20.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15.10.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15-10-2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseShortDateUi(
        bool expected,
        int arrangeUiLcid,
        string value)
    {
        // Arrange
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(arrangeUiLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortDateUi(value, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseShortDateUsingSpecificCulture(
        bool expected,
        int cultureLcid,
        string value)
    {
        // Arrange
        var cultureInfo = new CultureInfo(cultureLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortDateUsingSpecificCulture(value, cultureInfo, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 PM")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "3:30 X")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3.30 PM")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "24:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.30")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "24.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.30")]
    public void TryParseShortTimeUi(
        bool expected,
        int arrangeUiLcid,
        string value)
    {
        // Arrange
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(arrangeUiLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortTimeUi(value, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    public void TryParseShortTimeUsingSpecificCulture(
        bool expected,
        int cultureLcid,
        string value)
    {
        // Arrange
        var cultureInfo = new CultureInfo(cultureLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortTimeUsingSpecificCulture(value, cultureInfo, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 PM")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "3:30 X")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3.30 PM")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "24:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.30")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "24.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.30")]
    public void TryParseShortTimeUiUtc(
        bool expected,
        int arrangeUiLcid,
        string value)
    {
        // Arrange
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(arrangeUiLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortTimeUiUtc(value, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    public void TryParseShortTimeUsingSpecificCultureUtc(
        bool expected,
        int cultureLcid,
        string value)
    {
        // Arrange
        var cultureInfo = new CultureInfo(cultureLcid, useUserOverride: false);

        // Act
        var actual = DateTimeHelper.TryParseShortTimeUsingSpecificCultureUtc(value, cultureInfo, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, null, null, null)]
    [InlineData(true, 0, 24, null)]
    [InlineData(true, 0, 24, 24)]
    [InlineData(false, 0, 25, 24)]
    [InlineData(false, 24, 0, null)]
    [InlineData(false, 0, null, null)]
    [InlineData(false, null, 24, null)]
    public void TryValidateRange(
        bool expected,
        int? fromHours,
        int? toHours,
        int? maxWindowHours)
    {
        // Arrange
        var start = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime? from = fromHours is null ? null : start.AddHours(fromHours.Value);
        DateTime? to = toHours is null ? null : start.AddHours(toHours.Value);
        TimeSpan? maxWindow = maxWindowHours is null ? null : TimeSpan.FromHours(maxWindowHours.Value);

        // Act
        var actual = DateTimeHelper.TryValidateRange(from, to, maxWindow, out var errorMessage);

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expected, errorMessage is null);
    }

    [Fact]
    public void TryValidateRange_WithTypedArguments()
    {
        // Arrange
        DateTime? from = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime? to = from.Value.AddHours(1);
        TimeSpan? maxWindow = TimeSpan.FromHours(2);
        string? errorMessage;

        // Act
        var actual = DateTimeHelper.TryValidateRange(from, to, maxWindow, out errorMessage);

        // Assert
        Assert.True(actual);
        Assert.Null(errorMessage);
    }
}