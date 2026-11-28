namespace Atc.Tests.Math.Geometry;

public class IntersectionHelperTests
{
    private static LineSegment2D Seg(
        double x1,
        double y1,
        double x2,
        double y2)
        => new(new Point2D(x1, y1), new Point2D(x2, y2));

    private static void AssertContainsPoint(
        IReadOnlyList<Point2D> points,
        double x,
        double y)
        => Assert.Contains(points, p => p.IsNear(new Point2D(x, y), 1e-9));

    [Fact]
    public void Intersect_Segments_Crossing()
    {
        // Act
        var actual = IntersectionHelper.Intersect(Seg(0, 0, 10, 10), Seg(0, 10, 10, 0));

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 5, 5);
    }

    [Fact]
    public void Intersect_Segments_TouchingAtEnd()
    {
        // Act
        var actual = IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(10, 0, 10, 5));

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 10, 0);
    }

    [Fact]
    public void Intersect_Segments_TouchingWithinTolerance()
    {
        // Act
        var near = IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(10.0004, 0, 10.0004, 5), 0.0005);
        var far = IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(10.0006, 0, 10.0006, 5), 0.0005);

        // Assert
        Assert.Single(near);
        Assert.Empty(far);
    }

    [Fact]
    public void Intersect_Segments_Parallel_ReturnsEmpty()
        => Assert.Empty(IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(0, 1, 10, 1)));

    [Fact]
    public void Intersect_Segments_NoHit_ReturnsEmpty()
        => Assert.Empty(IntersectionHelper.Intersect(Seg(0, 0, 1, 1), Seg(5, 0, 6, -1)));

    [Fact]
    public void Intersect_Segments_CollinearOverlap_ReturnsOverlapEnds()
    {
        // Act
        var actual = IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(15, 0, 5, 0));

        // Assert
        Assert.Equal(2, actual.Count);
        AssertContainsPoint(actual, 5, 0);
        AssertContainsPoint(actual, 10, 0);
    }

    [Fact]
    public void Intersect_Segments_CollinearTouching_ReturnsOnePoint()
    {
        // Act
        var actual = IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(10, 0, 20, 0));

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 10, 0);
    }

    [Fact]
    public void Intersect_Segments_CollinearApart_ReturnsEmpty()
        => Assert.Empty(IntersectionHelper.Intersect(Seg(0, 0, 10, 0), Seg(11, 0, 20, 0)));

    [Fact]
    public void Intersect_Segments_NegativeTolerance_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => IntersectionHelper.Intersect(Seg(0, 0, 1, 0), Seg(0, 0, 0, 1), -1));

    [Fact]
    public void Intersect_SegmentArc_TwoHits()
    {
        // Arrange: upper half circle, radius 5
        var arc = new Arc2D(new Point2D(0, 0), 5, 0, 180);
        var segment = new LineSegment2D(new Point2D(-10, 3), new Point2D(10, 3));

        // Act
        var actual = IntersectionHelper.Intersect(segment, arc);

        // Assert
        Assert.Equal(2, actual.Count);
        AssertContainsPoint(actual, -4, 3);
        AssertContainsPoint(actual, 4, 3);
    }

    [Fact]
    public void Intersect_SegmentArc_HitOutsideSweep_IsIgnored()
    {
        // Arrange: upper half circle, the line crosses only the missing lower half
        var arc = new Arc2D(new Point2D(0, 0), 5, 0, 180);

        // Act & Assert
        Assert.Empty(IntersectionHelper.Intersect(Seg(-10, -3, 10, -3), arc));
    }

    [Fact]
    public void Intersect_SegmentArc_Tangent()
    {
        // Arrange
        var arc = new Arc2D(new Point2D(0, 0), 5, 0, 180);

        // Act
        var actual = IntersectionHelper.Intersect(Seg(-10, 5, 10, 5), arc);

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 0, 5);
    }

    [Fact]
    public void Intersect_SegmentArc_SegmentTooShort_ReturnsEmpty()
        => Assert.Empty(IntersectionHelper.Intersect(Seg(-1, 3, 1, 3), new Arc2D(new Point2D(0, 0), 5, 0, 180)));

    [Fact]
    public void Intersect_Arcs_TwoCircles()
    {
        // Arrange
        var a = new Arc2D(new Point2D(0, 0), 5, 0, 360);
        var b = new Arc2D(new Point2D(8, 0), 5, 0, 360);

        // Act
        var actual = IntersectionHelper.Intersect(a, b);

        // Assert
        Assert.Equal(2, actual.Count);
        AssertContainsPoint(actual, 4, 3);
        AssertContainsPoint(actual, 4, -3);
    }

    [Fact]
    public void Intersect_Arcs_FiltersBySweep()
    {
        // Arrange: only the upper half of the first circle
        var a = new Arc2D(new Point2D(0, 0), 5, 0, 180);
        var b = new Arc2D(new Point2D(8, 0), 5, 0, 360);

        // Act
        var actual = IntersectionHelper.Intersect(a, b);

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 4, 3);
    }

    [Fact]
    public void Intersect_Arcs_Touching()
    {
        // Act
        var actual = IntersectionHelper.Intersect(
            new Arc2D(new Point2D(0, 0), 5, 0, 360),
            new Arc2D(new Point2D(10, 0), 5, 0, 360));

        // Assert
        Assert.Single(actual);
        AssertContainsPoint(actual, 5, 0);
    }

    [Fact]
    public void Intersect_Arcs_Apart_ReturnsEmpty()
        => Assert.Empty(IntersectionHelper.Intersect(
            new Arc2D(new Point2D(0, 0), 5, 0, 360),
            new Arc2D(new Point2D(20, 0), 5, 0, 360)));

    [Fact]
    public void Intersect_Arcs_SameCircleOverlapping_ReturnsOverlapEnds()
    {
        // Act
        var actual = IntersectionHelper.Intersect(
            new Arc2D(new Point2D(0, 0), 5, 0, 90),
            new Arc2D(new Point2D(0, 0), 5, 45, 90));

        // Assert
        Assert.Equal(2, actual.Count);
        AssertContainsPoint(actual, 0, 5);
        AssertContainsPoint(actual, 3.5355339059327378, 3.5355339059327378);
    }

    [Theory]
    [InlineData(true, 5, 5, 6, 6)]
    [InlineData(true, -5, 5, 15, 5)]
    [InlineData(true, -5, 0, 0, 0)]
    [InlineData(false, -5, -5, -1, 20)]
    [InlineData(false, 11, 11, 20, 20)]
    public void Intersects_SegmentBox(
        bool expected,
        double x1,
        double y1,
        double x2,
        double y2)
    {
        // Arrange
        var segment = new LineSegment2D(new Point2D(x1, y1), new Point2D(x2, y2));
        var box = new BoundingBox2D(0, 0, 10, 10);

        // Act
        var actual = IntersectionHelper.Intersects(segment, box);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Intersects_ArcBox()
    {
        // Arrange
        var box = new BoundingBox2D(0, 0, 10, 10);

        var inside = new Arc2D(new Point2D(5, 5), 2, 0, 90);
        var crossing = new Arc2D(new Point2D(5, -5), 7, 0, 180);
        var surrounding = new Arc2D(new Point2D(5, 5), 20, 0, 360);
        var below = new Arc2D(new Point2D(5, -5), 7, 180, 180);

        // Act & Assert
        Assert.True(IntersectionHelper.Intersects(inside, box));
        Assert.True(IntersectionHelper.Intersects(crossing, box));
        Assert.False(IntersectionHelper.Intersects(surrounding, box));
        Assert.False(IntersectionHelper.Intersects(below, box));
    }
}