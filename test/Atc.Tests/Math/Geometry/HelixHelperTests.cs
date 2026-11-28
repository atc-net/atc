namespace Atc.Tests.Math.Geometry;

public class HelixHelperTests
{
    [Theory]
    [InlineData(628.3185307179587, 100, 0)]
    [InlineData(630.3048278758258, 100, 50)]
    public void LengthPerTurn(
        double expected,
        double radius,
        double risePerTurn)
        => Assert.Equal(expected, HelixHelper.LengthPerTurn(radius, risePerTurn), 9);

    [Fact]
    public void GradientPercent()
        => Assert.Equal(50 / (200 * System.Math.PI) * 100, HelixHelper.GradientPercent(100, 50), 12);

    [Fact]
    public void PointAt_QuarterTurnCounterClockwise()
    {
        // Arrange
        var center = new Point3D(0, 0, 10);

        // Act
        var actual = HelixHelper.PointAt(center, 100, 50, 0, 157.57620696895645, counterClockwise: true);

        // Assert
        Assert.Equal(0, actual.X, 9);
        Assert.Equal(100, actual.Y, 9);
        Assert.Equal(22.5, actual.Z, 9);
    }

    [Fact]
    public void PointAt_HalfTurnClockwiseFrom90()
    {
        // Arrange
        var center = new Point3D(5, 5, 0);

        // Act
        var actual = HelixHelper.PointAt(center, 100, 0, 90, 314.1592653589793, counterClockwise: false);

        // Assert
        Assert.Equal(5, actual.X, 9);
        Assert.Equal(-95, actual.Y, 9);
        Assert.Equal(0, actual.Z, 9);
    }

    [Fact]
    public void PointAt_InvalidRadius_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => HelixHelper.PointAt(default, 0, 10, 0, 1, counterClockwise: true));
}