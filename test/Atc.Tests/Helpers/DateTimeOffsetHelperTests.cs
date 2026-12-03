namespace Atc.Tests.Helpers;

public class DateTimeOffsetHelperTests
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
        var actual = DateTimeOffsetHelper.TryParseUi(value, out _);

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
        var actual = DateTimeOffsetHelper.TryParseShortDateUi(value, out _);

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
        var actual = DateTimeOffsetHelper.TryParseShortTimeUi(value, out _);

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
        var actual = DateTimeOffsetHelper.TryParseShortTimeUiUtc(value, out _);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10-15-2023")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "20/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15/20/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "15.20.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseUsingSpecificCulture(
        bool expected,
        int lcid,
        string value)
    {
        var actual = DateTimeOffsetHelper.TryParseUsingSpecificCulture(
            value,
            new CultureInfo(lcid, useUserOverride: false),
            out _);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "10-15-2023")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "20/15/2023")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15/10/2023")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "15/20/2023")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "15.20.2023")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15.10.2023")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "15.20.2023")]
    public void TryParseShortDateUsingSpecificCulture(
        bool expected,
        int lcid,
        string value)
    {
        var actual = DateTimeOffsetHelper.TryParseShortDateUsingSpecificCulture(
            value,
            new CultureInfo(lcid, useUserOverride: false),
            out _);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 PM")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "3:30 X")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "24:30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.30")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "24.30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    public void TryParseShortTimeUsingSpecificCulture(
        bool expected,
        int lcid,
        string value)
    {
        var actual = DateTimeOffsetHelper.TryParseShortTimeUsingSpecificCulture(
            value,
            new CultureInfo(lcid, useUserOverride: false),
            out _);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 AM")]
    [InlineData(true, GlobalizationLcidConstants.UnitedStates, "3:30 PM")]
    [InlineData(false, GlobalizationLcidConstants.UnitedStates, "3:30 X")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.GreatBritain, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.GreatBritain, "24:30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "03.30")]
    [InlineData(true, GlobalizationLcidConstants.Denmark, "15.30")]
    [InlineData(false, GlobalizationLcidConstants.Denmark, "24.30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "03:30")]
    [InlineData(true, GlobalizationLcidConstants.Germany, "15:30")]
    [InlineData(false, GlobalizationLcidConstants.Germany, "24:30")]
    public void TryParseShortTimeUsingSpecificCultureUtc(
        bool expected,
        int lcid,
        string value)
    {
        var actual = DateTimeOffsetHelper.TryParseShortTimeUsingSpecificCultureUtc(
            value,
            new CultureInfo(lcid, useUserOverride: false),
            out _);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, null, null, null)]
    [InlineData(true, 0, 24, null)]
    [InlineData(true, 0, 0, null)]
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
        var start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset? from = fromHours is null ? null : start.AddHours(fromHours.Value);
        DateTimeOffset? to = toHours is null ? null : start.AddHours(toHours.Value);
        TimeSpan? maxWindow = maxWindowHours is null ? null : TimeSpan.FromHours(maxWindowHours.Value);

        // Act
        var actual = DateTimeOffsetHelper.TryValidateRange(from, to, maxWindow, out var errorMessage);

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expected, errorMessage is null);
    }

    [Fact]
    public void TryValidateRange_ExplainsWhatIsWrong()
    {
        // Arrange
        DateTimeOffset? start = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset? later = start.Value.AddDays(2);
        DateTimeOffset? none = null;
        TimeSpan? noLimit = null;
        TimeSpan? oneDay = TimeSpan.FromDays(1);

        // Act
        DateTimeOffsetHelper.TryValidateRange(start, none, noLimit, out var missingTo);
        DateTimeOffsetHelper.TryValidateRange(none, start, noLimit, out var missingFrom);
        DateTimeOffsetHelper.TryValidateRange(later, start, noLimit, out var reversed);
        DateTimeOffsetHelper.TryValidateRange(start, later, oneDay, out var tooLong);

        // Assert
        Assert.Equal("'to' is required when 'from' is given.", missingTo);
        Assert.Equal("'from' is required when 'to' is given.", missingFrom);
        Assert.Equal("'from' must not be after 'to'.", reversed);
        Assert.Equal("The range must not be longer than 1.00:00:00.", tooLong);
    }
}