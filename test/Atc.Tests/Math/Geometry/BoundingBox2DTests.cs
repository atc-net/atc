namespace Atc.Tests.Math.Geometry;

public class BoundingBox2DTests
{
    private static readonly BoundingBox2D Box = new(0, 0, 10, 20);

    [Fact]
    public void Empty()
    {
        Assert.True(BoundingBox2D.Empty.IsEmpty);
        Assert.False(Box.IsEmpty);
        Assert.Equal(0, BoundingBox2D.Empty.Width);
        Assert.Equal(0, BoundingBox2D.Empty.Height);
    }

    [Fact]
    public void Of_PointArray()
    {
        // Arrange
        var points = new[] { new Point2D(5, 2), new Point2D(-1, 8), new Point2D(0, 3) };

        // Act
        var actual = BoundingBox2D.Of(points);

        // Assert
        Assert.Equal(new BoundingBox2D(-1, 2, 5, 8), actual);
    }

    [Fact]
    public void Of_PointSequence()
    {
        // Arrange
        IEnumerable<Point2D> single = new List<Point2D> { new(1, 1) };
        IEnumerable<Point2D> none = new List<Point2D>();

        // Act
        var actual = BoundingBox2D.Of(single);
        var empty = BoundingBox2D.Of(none);

        // Assert
        Assert.Equal(new BoundingBox2D(1, 1, 1, 1), actual);
        Assert.True(empty.IsEmpty);
    }

    [Fact]
    public void Of_NullPoints_Throws()
        => Assert.Throws<ArgumentNullException>(() => BoundingBox2D.Of((IEnumerable<Point2D>)null!));

    [Fact]
    public void Size_And_Corners()
    {
        Assert.Equal(10, Box.Width);
        Assert.Equal(20, Box.Height);
        Assert.Equal(new Point2D(5, 10), Box.Center);
        Assert.Equal(new Point2D(0, 0), Box.Min);
        Assert.Equal(new Point2D(10, 20), Box.Max);
    }

    [Fact]
    public void Union()
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 20);
        var other = new BoundingBox2D(-5, 5, 1, 25);
        var empty = BoundingBox2D.Empty;

        // Act & Assert
        Assert.Equal(new BoundingBox2D(-5, 0, 10, 25), box.Union(other));
        Assert.Equal(box, box.Union(empty));
        Assert.Equal(box, empty.Union(box));
    }

    [Fact]
    public void Include()
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 20);
        var empty = BoundingBox2D.Empty;
        var outside = new Point2D(12, -3);
        var point = new Point2D(4, 4);

        // Act & Assert
        Assert.Equal(new BoundingBox2D(0, -3, 12, 20), box.Include(outside));
        Assert.Equal(new BoundingBox2D(4, 4, 4, 4), empty.Include(point));
    }

    [Fact]
    public void Inflate()
    {
        Assert.Equal(new BoundingBox2D(-1, -1, 11, 21), Box.Inflate(1));
        Assert.True(BoundingBox2D.Empty.Inflate(5).IsEmpty);
    }

    [Theory]
    [InlineData(true, 5, 5)]
    [InlineData(true, 0, 20)]
    [InlineData(false, -0.1, 5)]
    [InlineData(false, 5, 21)]
    public void Contains_Point(
        bool expected,
        double x,
        double y)
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 20);
        var point = new Point2D(x, y);

        // Act
        var actual = box.Contains(point);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Contains_Box()
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 20);
        var inside = new BoundingBox2D(1, 1, 9, 19);
        var sticksOut = new BoundingBox2D(1, 1, 11, 19);
        var empty = BoundingBox2D.Empty;

        // Act & Assert
        Assert.True(box.Contains(inside));
        Assert.False(box.Contains(sticksOut));
        Assert.False(box.Contains(empty));
    }

    [Theory]
    [InlineData(true, 5, 5, 15, 15)]
    [InlineData(true, 10, 20, 30, 30)]
    [InlineData(false, 11, 0, 20, 5)]
    [InlineData(false, 0, 21, 5, 30)]
    public void Intersects(
        bool expected,
        double minX,
        double minY,
        double maxX,
        double maxY)
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 20);
        var other = new BoundingBox2D(minX, minY, maxX, maxY);

        // Act
        var actual = box.Intersects(other);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Intersects_Empty_ReturnsFalse()
        => Assert.False(Box.Intersects(BoundingBox2D.Empty));
}