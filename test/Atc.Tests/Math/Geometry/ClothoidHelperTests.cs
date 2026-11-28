namespace Atc.Tests.Math.Geometry;

public class ClothoidHelperTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(3.580986219567645, 50)]
    [InlineData(14.32394487827058, 100)]
    public void HeadingAt_TurnLeft(
        double expected,
        double distance)
        => Assert.Equal(expected, ClothoidHelper.HeadingAt(0, 100, 200, distance, turnLeft: true), 9);

    [Fact]
    public void HeadingAt_TurnRight()
        => Assert.Equal(360 - 14.32394487827058, ClothoidHelper.HeadingAt(0, 100, 200, 100, turnLeft: false), 9);

    [Theory]
    [InlineData(99.37680584424729, 8.296204848663097, 100)]
    [InlineData(49.98047228184951, 1.041376058537264, 50)]
    [InlineData(0, 0, 0)]
    public void PointAt_TurnLeft(
        double expectedX,
        double expectedY,
        double distance)
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = ClothoidHelper.PointAt(start, 0, 100, 200, distance, turnLeft: true);

        // Assert
        Assert.Equal(expectedX, actual.X, 6);
        Assert.Equal(expectedY, actual.Y, 6);
    }

    [Fact]
    public void PointAt_RotatedAndTurningRight()
    {
        // Arrange
        var start = new Point2D(10, 10);

        // Act: start at (10, 10) heading +y, turning right; the result is the left-turn result mirrored and rotated
        var actual = ClothoidHelper.PointAt(start, 90, 100, 200, 100, turnLeft: false);

        // Assert
        Assert.Equal(10 + 8.296204848663097, actual.X, 6);
        Assert.Equal(10 + 99.37680584424729, actual.Y, 6);
    }

    [Theory]
    [InlineData(0, 200, 10)]
    [InlineData(100, 0, 10)]
    [InlineData(100, 200, -1)]
    [InlineData(100, 200, 101)]
    public void PointAt_InvalidArguments_Throw(
        double length,
        double endRadius,
        double distance)
        => Assert.Throws<ArgumentOutOfRangeException>(() => ClothoidHelper.PointAt(default, 0, length, endRadius, distance, turnLeft: true));
}