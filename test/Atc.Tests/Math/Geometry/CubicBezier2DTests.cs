namespace Atc.Tests.Math.Geometry;

public class CubicBezier2DTests
{
    private const double K = 0.5522847498;

    private static readonly CubicBezier2D Straight = new(new Point2D(0, 0), new Point2D(1, 0), new Point2D(2, 0), new Point2D(3, 0));
    private static readonly CubicBezier2D Hump = new(new Point2D(0, 0), new Point2D(0, 1), new Point2D(1, 1), new Point2D(1, 0));

    [Fact]
    public void PointAt()
    {
        Assert.Equal(new Point2D(1.5, 0), Straight.PointAt(0.5));
        Assert.Equal(new Point2D(0.5, 0.75), Hump.PointAt(0.5));
        Assert.Equal(Hump.P0, Hump.PointAt(0));
        Assert.Equal(Hump.P3, Hump.PointAt(1));
    }

    [Fact]
    public void TangentAt()
    {
        Assert.True(Straight.TangentAt(0.3).IsNear(new Point2D(3, 0), 1e-12));
        Assert.True(Hump.TangentAt(0).IsNear(new Point2D(0, 3), 1e-12));
        Assert.True(Hump.TangentAt(0.5).IsNear(new Point2D(1.5, 0), 1e-12));
    }

    [Fact]
    public void HeadingAt()
    {
        Assert.Equal(90, Hump.HeadingAt(0), 9);
        Assert.Equal(0, Hump.HeadingAt(0.5), 9);
        Assert.Equal(270, Hump.HeadingAt(1), 9);
    }

    [Fact]
    public void Length()
    {
        // Arrange: the usual cubic approximation of a quarter circle with radius 1
        var quarter = new CubicBezier2D(new Point2D(1, 0), new Point2D(1, K), new Point2D(K, 1), new Point2D(0, 1));

        // Act & Assert
        Assert.Equal(3, Straight.Length(), 9);
        Assert.Equal(1.5710166980443152, quarter.Length(), 6);
    }

    [Fact]
    public void Length_InvalidSegments_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => Straight.Length(0));

    [Fact]
    public void Split()
    {
        // Act
        var (first, second) = Hump.Split(0.5);

        // Assert
        Assert.Equal(new CubicBezier2D(new Point2D(0, 0), new Point2D(0, 0.5), new Point2D(0.25, 0.75), new Point2D(0.5, 0.75)), first);
        Assert.Equal(new CubicBezier2D(new Point2D(0.5, 0.75), new Point2D(0.75, 0.75), new Point2D(1, 0.5), new Point2D(1, 0)), second);
    }

    [Fact]
    public void Bounds()
    {
        // Act
        var actual = Hump.Bounds;

        // Assert
        Assert.Equal(0, actual.MinX, 12);
        Assert.Equal(0, actual.MinY, 12);
        Assert.Equal(1, actual.MaxX, 12);
        Assert.Equal(0.75, actual.MaxY, 12);
    }
}