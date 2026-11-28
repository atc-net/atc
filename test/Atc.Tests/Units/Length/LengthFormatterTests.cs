namespace Atc.Tests.Units.Length;

public class LengthFormatterTests
{
    [Theory]
    [InlineData("188.3 mm", 188.3, LengthUnitType.Millimeter, 1, "en-US")]
    [InlineData("188,3 mm", 188.3, LengthUnitType.Millimeter, 1, "da-DK")]
    [InlineData("18.83 cm", 188.3, LengthUnitType.Centimeter, 2, "en-US")]
    [InlineData("3.00 m", 3000, LengthUnitType.Meter, 2, "en-US")]
    [InlineData("7.41 in", 188.3, LengthUnitType.Inch, 2, "en-US")]
    [InlineData("188.3 mm", 188.25, LengthUnitType.Millimeter, 1, "en-US")]
    [InlineData("-188.3 mm", -188.25, LengthUnitType.Millimeter, 1, "en-US")]
    [InlineData("1235 m", 1234567, LengthUnitType.Meter, 0, "en-US")]
    [InlineData("0.0 mm", -0.001, LengthUnitType.Millimeter, 1, "en-US")]
    public void Format(
        string expected,
        double millimeters,
        LengthUnitType unit,
        int decimals,
        string cultureName)
    {
        // Arrange
        var provider = new CultureInfo(cultureName);

        // Act
        var actual = LengthFormatter.Format(millimeters, unit, decimals, provider);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("NaN mm", double.NaN)]
    [InlineData("Infinity mm", double.PositiveInfinity)]
    [InlineData("-Infinity mm", double.NegativeInfinity)]
    public void Format_NonFinite_UsesTheProviderSymbols(
        string expected,
        double millimeters)
    {
        // Arrange
        var provider = CultureInfo.InvariantCulture;

        // Act
        var actual = LengthFormatter.Format(millimeters, LengthUnitType.Millimeter, 1, provider);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(16)]
    public void Format_InvalidDecimals_Throws(int decimals)
        => Assert.Throws<ArgumentOutOfRangeException>(() => LengthFormatter.Format(1, LengthUnitType.Millimeter, decimals, CultureInfo.InvariantCulture));

    [Theory]
    [InlineData("9 ft 10 in", 3000, 0, "en-US")]
    [InlineData("12 ft 0 in", 3657, 0, "en-US")]
    [InlineData("1 ft 0 in", 304.8, 0, "en-US")]
    [InlineData("0 ft 4 in", 100, 0, "en-US")]
    [InlineData("9 ft 10.1 in", 3000, 1, "en-US")]
    [InlineData("9 ft 10,1 in", 3000, 1, "da-DK")]
    [InlineData("-9 ft 10 in", -3000, 0, "en-US")]
    public void FormatFeetAndInches(
        string expected,
        double millimeters,
        int inchDecimals,
        string cultureName)
    {
        // Arrange
        var provider = new CultureInfo(cultureName);

        // Act
        var actual = LengthFormatter.FormatFeetAndInches(millimeters, inchDecimals, provider);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void FormatFeetAndInches_NonFinite_FormatsAsInches()
    {
        // Arrange
        var provider = CultureInfo.InvariantCulture;

        // Act
        var actual = LengthFormatter.FormatFeetAndInches(double.NaN, 0, provider);

        // Assert
        Assert.Equal("NaN in", actual);
    }
}