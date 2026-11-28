namespace Atc.Tests.Units.Length;

public class LengthUnitTypeHelperTests
{
    [Theory]
    [InlineData("mm", LengthUnitType.Millimeter)]
    [InlineData("cm", LengthUnitType.Centimeter)]
    [InlineData("m", LengthUnitType.Meter)]
    [InlineData("km", LengthUnitType.Kilometer)]
    [InlineData("in", LengthUnitType.Inch)]
    [InlineData("ft", LengthUnitType.Foot)]
    [InlineData("yd", LengthUnitType.Yard)]
    [InlineData("mi", LengthUnitType.Mile)]
    public void GetSymbol(
        string expected,
        LengthUnitType unit)
        => Assert.Equal(expected, LengthUnitTypeHelper.GetSymbol(unit));

    [Theory]
    [InlineData(MeasurementSystemType.Metric, LengthUnitType.Millimeter)]
    [InlineData(MeasurementSystemType.Metric, LengthUnitType.Kilometer)]
    [InlineData(MeasurementSystemType.Imperial, LengthUnitType.Inch)]
    [InlineData(MeasurementSystemType.Imperial, LengthUnitType.Mile)]
    public void GetMeasurementSystem(
        MeasurementSystemType expected,
        LengthUnitType unit)
        => Assert.Equal(expected, LengthUnitTypeHelper.GetMeasurementSystem(unit));

    [Theory]
    [InlineData(1, LengthUnitType.Millimeter)]
    [InlineData(10, LengthUnitType.Centimeter)]
    [InlineData(1000, LengthUnitType.Meter)]
    [InlineData(1000000, LengthUnitType.Kilometer)]
    [InlineData(25.4, LengthUnitType.Inch)]
    [InlineData(304.8, LengthUnitType.Foot)]
    [InlineData(914.4, LengthUnitType.Yard)]
    [InlineData(1609344, LengthUnitType.Mile)]
    public void ToMillimeters(
        double expected,
        LengthUnitType unit)
        => Assert.Equal(expected, LengthUnitTypeHelper.ToMillimeters(1, unit), 9);

    [Theory]
    [InlineData(LengthUnitType.Millimeter)]
    [InlineData(LengthUnitType.Centimeter)]
    [InlineData(LengthUnitType.Meter)]
    [InlineData(LengthUnitType.Kilometer)]
    [InlineData(LengthUnitType.Inch)]
    [InlineData(LengthUnitType.Foot)]
    [InlineData(LengthUnitType.Yard)]
    [InlineData(LengthUnitType.Mile)]
    public void FromMillimeters_RoundTrips(LengthUnitType unit)
    {
        // Arrange
        var millimeters = LengthUnitTypeHelper.ToMillimeters(3.75, unit);

        // Act
        var actual = LengthUnitTypeHelper.FromMillimeters(millimeters, unit);

        // Assert
        Assert.Equal(3.75, actual, 9);
    }

    [Theory]
    [InlineData(7.413385826771654, 188.3, LengthUnitType.Inch)]
    [InlineData(18.83, 188.3, LengthUnitType.Centimeter)]
    [InlineData(3, 3000, LengthUnitType.Meter)]
    public void FromMillimeters(
        double expected,
        double millimeters,
        LengthUnitType unit)
        => Assert.Equal(expected, LengthUnitTypeHelper.FromMillimeters(millimeters, unit), 9);

    [Theory]
    [InlineData(1, 12, LengthUnitType.Inch, LengthUnitType.Foot)]
    [InlineData(1.609344, 1, LengthUnitType.Mile, LengthUnitType.Kilometer)]
    [InlineData(250, 25, LengthUnitType.Centimeter, LengthUnitType.Millimeter)]
    public void Convert(
        double expected,
        double value,
        LengthUnitType fromUnit,
        LengthUnitType toUnit)
        => Assert.Equal(expected, LengthUnitTypeHelper.Convert(value, fromUnit, toUnit), 9);

    [Fact]
    public void GetSymbol_UnknownUnit_Throws()
        => Assert.Throws<SwitchCaseDefaultException>(() => LengthUnitTypeHelper.GetSymbol((LengthUnitType)999));
}