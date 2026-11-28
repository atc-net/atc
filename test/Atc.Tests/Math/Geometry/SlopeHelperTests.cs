namespace Atc.Tests.Math.Geometry;

public class SlopeHelperTests
{
    [Theory]
    [InlineData(45, 100)]
    [InlineData(0, 0)]
    [InlineData(-45, -100)]
    [InlineData(1.1457628381751035, 2)]
    public void PercentToDegrees(
        double expected,
        double percent)
        => Assert.Equal(expected, SlopeHelper.PercentToDegrees(percent), 9);

    [Theory]
    [InlineData(100, 45)]
    [InlineData(0, 0)]
    [InlineData(2, 1.1457628381751035)]
    public void DegreesToPercent(
        double expected,
        double degrees)
        => Assert.Equal(expected, SlopeHelper.DegreesToPercent(degrees), 9);

    [Theory]
    [InlineData(2, 2, 100)]
    [InlineData(-2.5, -5, 200)]
    public void RiseOverRunToPercent(
        double expected,
        double rise,
        double run)
        => Assert.Equal(expected, SlopeHelper.RiseOverRunToPercent(rise, run), 12);

    [Fact]
    public void RiseOverRunToPercent_ZeroRun_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => SlopeHelper.RiseOverRunToPercent(1, 0));

    [Fact]
    public void PercentToRiseOverRun()
        => Assert.Equal(0.025, SlopeHelper.PercentToRiseOverRun(2.5), 12);

    [Theory]
    [InlineData(12, 10, 2, 100)]
    [InlineData(10, 10, 2, 0)]
    [InlineData(8.5, 10, -1.5, 100)]
    public void HeightAtDistance(
        double expected,
        double startHeight,
        double gradientPercent,
        double distance)
        => Assert.Equal(expected, SlopeHelper.HeightAtDistance(startHeight, gradientPercent, distance), 12);

    [Theory]
    [InlineData(4000, 100, 2.5)]
    [InlineData(4000, -100, -2.5)]
    public void RunForRise(
        double expected,
        double rise,
        double gradientPercent)
        => Assert.Equal(expected, SlopeHelper.RunForRise(rise, gradientPercent), 9);

    [Fact]
    public void RunForRise_ZeroGradient_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => SlopeHelper.RunForRise(10, 0));
}