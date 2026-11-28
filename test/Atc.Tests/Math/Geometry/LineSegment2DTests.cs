namespace Atc.Tests.Math.Geometry;

public class LineSegment2DTests
{
    private static readonly LineSegment2D Segment = new(new Point2D(0, 0), new Point2D(10, 0));

    [Fact]
    public void Length()
        => Assert.Equal(5, new LineSegment2D(new Point2D(1, 1), new Point2D(4, 5)).Length);

    [Fact]
    public void HeadingDegrees()
        => Assert.Equal(90, new LineSegment2D(new Point2D(1, 1), new Point2D(1, 5)).HeadingDegrees, 9);

    [Fact]
    public void Direction()
        => Assert.Equal(new Point2D(0, -1), new LineSegment2D(new Point2D(1, 5), new Point2D(1, 1)).Direction);

    [Fact]
    public void Midpoint()
        => Assert.Equal(new Point2D(5, 0), Segment.Midpoint);

    [Theory]
    [InlineData(5, 0, 5, 5)]
    [InlineData(0, 0, -5, 5)]
    [InlineData(10, 0, 15, -1)]
    [InlineData(3, 0, 3, 0)]
    public void ClosestPoint(
        double expectedX,
        double expectedY,
        double x,
        double y)
    {
        // Arrange
        var segment = new LineSegment2D(new Point2D(0, 0), new Point2D(10, 0));
        var point = new Point2D(x, y);

        // Act
        var actual = segment.ClosestPoint(point);

        // Assert
        Assert.Equal(expectedX, actual.X, 12);
        Assert.Equal(expectedY, actual.Y, 12);
    }

    [Fact]
    public void ClosestPoint_ZeroLength_ReturnsStart()
    {
        // Arrange
        var segment = new LineSegment2D(new Point2D(2, 2), new Point2D(2, 2));
        var point = new Point2D(9, 9);

        // Act
        var actual = segment.ClosestPoint(point);

        // Assert
        Assert.Equal(new Point2D(2, 2), actual);
    }

    [Theory]
    [InlineData(5, 5, 5)]
    [InlineData(5, 15, 0)]
    [InlineData(0, 4, 0)]
    public void DistanceTo(
        double expected,
        double x,
        double y)
    {
        // Arrange
        var segment = new LineSegment2D(new Point2D(0, 0), new Point2D(10, 0));
        var point = new Point2D(x, y);

        // Act
        var actual = segment.DistanceTo(point);

        // Assert
        Assert.Equal(expected, actual, 12);
    }

    [Fact]
    public void Bounds()
        => Assert.Equal(
            new BoundingBox2D(-1, 2, 3, 4),
            new LineSegment2D(new Point2D(3, 4), new Point2D(-1, 2)).Bounds);

    [Fact]
    public void Reverse()
        => Assert.Equal(new LineSegment2D(new Point2D(10, 0), new Point2D(0, 0)), Segment.Reverse());
}