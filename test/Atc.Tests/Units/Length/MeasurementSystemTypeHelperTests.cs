namespace Atc.Tests.Units.Length;

public class MeasurementSystemTypeHelperTests
{
    [Theory]
    [InlineData(MeasurementSystemType.Metric, "da-DK")]
    [InlineData(MeasurementSystemType.Metric, "en-GB")]
    [InlineData(MeasurementSystemType.Imperial, "en-US")]
    [InlineData(MeasurementSystemType.Imperial, "en")]
    [InlineData(MeasurementSystemType.Metric, "")]
    public void FromCulture(
        MeasurementSystemType expected,
        string cultureName)
    {
        // Arrange
        var culture = new CultureInfo(cultureName);

        // Act
        var actual = MeasurementSystemTypeHelper.FromCulture(culture);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void FromCulture_Null_Throws()
        => Assert.Throws<ArgumentNullException>(() => MeasurementSystemTypeHelper.FromCulture(null!));

    [Theory]
    [InlineData(MeasurementSystemType.Metric, "DK")]
    [InlineData(MeasurementSystemType.Imperial, "US")]
    public void FromRegion(
        MeasurementSystemType expected,
        string regionName)
    {
        // Arrange
        var region = new RegionInfo(regionName);

        // Act
        var actual = MeasurementSystemTypeHelper.FromRegion(region);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void FromRegion_Null_Throws()
        => Assert.Throws<ArgumentNullException>(() => MeasurementSystemTypeHelper.FromRegion(null!));
}