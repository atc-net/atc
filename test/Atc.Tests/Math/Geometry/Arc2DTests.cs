namespace Atc.Tests.Math.Geometry;

public class Arc2DTests
{
    private static readonly Arc2D QuarterLeft = new(new Point2D(0, 0), 10, 0, 90);
    private static readonly Arc2D QuarterRight = new(new Point2D(0, 0), 10, 0, -90);

    private static void AssertPoint(
        double expectedX,
        double expectedY,
        Point2D actual)
    {
        Assert.Equal(expectedX, actual.X, 9);
        Assert.Equal(expectedY, actual.Y, 9);
    }

    [Fact]
    public void StartPoint_And_EndPoint()
    {
        AssertPoint(10, 0, QuarterLeft.StartPoint);
        AssertPoint(0, 10, QuarterLeft.EndPoint);
        AssertPoint(0, -10, QuarterRight.EndPoint);
    }

    [Fact]
    public void Length()
        => Assert.Equal(5 * System.Math.PI, QuarterRight.Length, 12);

    [Fact]
    public void StartHeading_And_EndHeading()
    {
        Assert.Equal(90, QuarterLeft.StartHeadingDegrees, 9);
        Assert.Equal(180, QuarterLeft.EndHeadingDegrees, 9);
        Assert.Equal(270, QuarterRight.StartHeadingDegrees, 9);
        Assert.Equal(180, QuarterRight.EndHeadingDegrees, 9);
    }

    [Fact]
    public void PointAt()
    {
        AssertPoint(10, 0, QuarterLeft.PointAt(0));
        AssertPoint(7.0710678118654755, 7.0710678118654755, QuarterLeft.PointAt(0.5));
        AssertPoint(0, -10, QuarterRight.PointAt(1));
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, 45)]
    [InlineData(true, 90)]
    [InlineData(true, 450)]
    [InlineData(false, 100)]
    [InlineData(false, 315)]
    public void ContainsAngle_CounterClockwise(
        bool expected,
        double degrees)
        => Assert.Equal(expected, QuarterLeft.ContainsAngle(degrees));

    [Theory]
    [InlineData(true, 315)]
    [InlineData(true, -45)]
    [InlineData(false, 45)]
    public void ContainsAngle_Clockwise(
        bool expected,
        double degrees)
        => Assert.Equal(expected, QuarterRight.ContainsAngle(degrees));

    [Fact]
    public void ContainsAngle_FullCircle()
        => Assert.True(new Arc2D(default, 1, 10, 360).ContainsAngle(5));

    [Theory]
    [InlineData(7.0710678118654755, 7.0710678118654755, 20, 20)]
    [InlineData(0, 10, -10, -1)]
    [InlineData(10, 0, 0, 0)]
    public void ClosestPoint(
        double expectedX,
        double expectedY,
        double x,
        double y)
    {
        // Arrange
        var arc = new Arc2D(new Point2D(0, 0), 10, 0, 90);
        var point = new Point2D(x, y);

        // Act
        var actual = arc.ClosestPoint(point);

        // Assert
        AssertPoint(expectedX, expectedY, actual);
    }

    [Theory]
    [InlineData(18.284271247461902, 20, 20)]
    [InlineData(5, 0, 5)]
    public void DistanceTo(
        double expected,
        double x,
        double y)
    {
        // Arrange
        var arc = new Arc2D(new Point2D(0, 0), 10, 0, 90);
        var point = new Point2D(x, y);

        // Act
        var actual = arc.DistanceTo(point);

        // Assert
        Assert.Equal(expected, actual, 9);
    }

    [Fact]
    public void Bounds()
    {
        // Arrange
        var top = new Arc2D(new Point2D(0, 0), 10, 45, 90);

        // Act
        var quarter = QuarterLeft.Bounds;
        var topBounds = top.Bounds;

        // Assert
        Assert.Equal(0, quarter.MinX, 9);
        Assert.Equal(0, quarter.MinY, 9);
        Assert.Equal(10, quarter.MaxX, 9);
        Assert.Equal(10, quarter.MaxY, 9);
        Assert.Equal(-7.0710678118654755, topBounds.MinX, 9);
        Assert.Equal(7.0710678118654755, topBounds.MinY, 9);
        Assert.Equal(7.0710678118654755, topBounds.MaxX, 9);
        Assert.Equal(10, topBounds.MaxY, 9);
    }

    [Fact]
    public void Reverse()
    {
        // Act
        var actual = QuarterLeft.Reverse();

        // Assert
        AssertPoint(0, 10, actual.StartPoint);
        AssertPoint(10, 0, actual.EndPoint);
        Assert.Equal(-90, actual.SweepDegrees);
    }

    [Fact]
    public void FromStartHeading()
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = Arc2D.FromStartHeading(start, 0, 360, 30, turnLeft: true);

        // Assert
        AssertPoint(0, 360, actual.Center);
        Assert.Equal(360, actual.Radius);
        Assert.Equal(30, actual.SweepDegrees);
        AssertPoint(0, 0, actual.StartPoint);
        AssertPoint(180, 48.23085463760208, actual.EndPoint);
        Assert.Equal(0, actual.StartHeadingDegrees, 9);
        Assert.Equal(30, actual.EndHeadingDegrees, 9);
    }

    [Fact]
    public void FromStartHeading_TurnRight()
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = Arc2D.FromStartHeading(start, 0, 360, 30, turnLeft: false);

        // Assert
        AssertPoint(180, -48.23085463760208, actual.EndPoint);
        Assert.Equal(330, actual.EndHeadingDegrees, 9);
    }
}