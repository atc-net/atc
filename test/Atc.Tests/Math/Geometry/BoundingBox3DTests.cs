namespace Atc.Tests.Math.Geometry;

public class BoundingBox3DTests
{
    private static readonly BoundingBox3D Box = new(0, 0, 0, 10, 20, 30);

    [Fact]
    public void Empty()
    {
        Assert.True(BoundingBox3D.Empty.IsEmpty);
        Assert.False(Box.IsEmpty);
        Assert.Equal(0, BoundingBox3D.Empty.Depth);
    }

    [Fact]
    public void Of_PointArray()
    {
        // Arrange
        var points = new[] { new Point3D(5, 2, 3), new Point3D(-1, 8, 0) };

        // Act
        var actual = BoundingBox3D.Of(points);

        // Assert
        Assert.Equal(new BoundingBox3D(-1, 2, 0, 5, 8, 3), actual);
    }

    [Fact]
    public void Of_PointSequence()
    {
        // Arrange
        IEnumerable<Point3D> none = new List<Point3D>();

        // Act
        var actual = BoundingBox3D.Of(none);

        // Assert
        Assert.True(actual.IsEmpty);
    }

    [Fact]
    public void Of_NullPoints_Throws()
        => Assert.Throws<ArgumentNullException>(() => BoundingBox3D.Of((IEnumerable<Point3D>)null!));

    [Fact]
    public void Size_And_Corners()
    {
        Assert.Equal(10, Box.Width);
        Assert.Equal(20, Box.Height);
        Assert.Equal(30, Box.Depth);
        Assert.Equal(new Point3D(5, 10, 15), Box.Center);
        Assert.Equal(new Point3D(0, 0, 0), Box.Min);
        Assert.Equal(new Point3D(10, 20, 30), Box.Max);
    }

    [Fact]
    public void Union()
    {
        // Arrange
        var box = new BoundingBox3D(0, 0, 0, 10, 20, 30);
        var other = new BoundingBox3D(1, 1, -5, 2, 2, 2);
        var empty = BoundingBox3D.Empty;

        // Act & Assert
        Assert.Equal(new BoundingBox3D(0, 0, -5, 10, 20, 30), box.Union(other));
        Assert.Equal(box, box.Union(empty));
    }

    [Fact]
    public void Include()
    {
        // Arrange
        var box = new BoundingBox3D(0, 0, 0, 10, 20, 30);
        var point = new Point3D(1, 1, 31);

        // Act
        var actual = box.Include(point);

        // Assert
        Assert.Equal(new BoundingBox3D(0, 0, 0, 10, 20, 31), actual);
    }

    [Fact]
    public void Inflate()
        => Assert.Equal(new BoundingBox3D(-1, -1, -1, 11, 21, 31), Box.Inflate(1));

    [Fact]
    public void Contains()
    {
        // Arrange
        var box = new BoundingBox3D(0, 0, 0, 10, 20, 30);
        var onSurface = new Point3D(5, 5, 30);
        var outside = new Point3D(5, 5, 31);

        // Act & Assert
        Assert.True(box.Contains(onSurface));
        Assert.False(box.Contains(outside));
    }

    [Fact]
    public void Intersects()
    {
        // Arrange
        var box = new BoundingBox3D(0, 0, 0, 10, 20, 30);
        var touching = new BoundingBox3D(10, 20, 30, 40, 40, 40);
        var above = new BoundingBox3D(0, 0, 31, 5, 5, 40);
        var empty = BoundingBox3D.Empty;

        // Act & Assert
        Assert.True(box.Intersects(touching));
        Assert.False(box.Intersects(above));
        Assert.False(box.Intersects(empty));
    }
}