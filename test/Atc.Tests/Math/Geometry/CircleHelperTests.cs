namespace Atc.Tests.Math.Geometry;

public class CircleHelperTests
{
    [Fact]
    public void ArcLength()
    {
        double radius = 50;
        double angle = 50;
        Assert.Equal(43.633231299858238, CircleHelper.ArcLength(radius, angle));
    }

    [Fact]
    public void ArcLengthRound12()
    {
        double radius = 50;
        double angle = 50;
        Assert.Equal(43.633231299858, System.Math.Round(CircleHelper.ArcLength(radius, angle), 12));
    }

    [Fact]
    public void Area()
    {
        double radius = 50;
        Assert.Equal(7853.981633974483, CircleHelper.Area(radius));
    }

    [Fact]
    public void Circumference()
    {
        double radius = 50;
        Assert.Equal(314.15926535897933, CircleHelper.Circumference(radius));
    }

    [Fact]
    public void ChordLength()
    {
        double radius = 50;
        double angle = 50;
        Assert.Equal(42.26182617407, System.Math.Round(CircleHelper.ChordLength(radius, angle), 12));
    }

    [Theory]
    [InlineData(0, 100, 0)]
    [InlineData(100, 100, 180)]
    [InlineData(29.28932188134524, 100, 90)]
    [InlineData(12.266702535935408, 360, 30)]
    public void Sagitta(
        double expected,
        double radius,
        double sweepDegrees)
    {
        // Act
        var actual = CircleHelper.Sagitta(radius, sweepDegrees);

        // Assert
        Assert.Equal(expected, actual, 9);
    }

    [Theory]
    [InlineData(0, 360, 0, true)]
    [InlineData(0, -360, 0, false)]
    [InlineData(-360, 0, 90, true)]
    [InlineData(360, 0, 90, false)]
    public void ArcCenter(
        double expectedX,
        double expectedY,
        double headingDegrees,
        bool turnLeft)
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = CircleHelper.ArcCenter(start, headingDegrees, 360, turnLeft);

        // Assert
        Assert.Equal(expectedX, actual.X, 9);
        Assert.Equal(expectedY, actual.Y, 9);
    }

    [Fact]
    public void ArcCenter_InvalidRadius_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => CircleHelper.ArcCenter(default, 0, 0, turnLeft: true));

    [Theory]
    [InlineData(180, 48.23085463760, 0, 30, true)]
    [InlineData(180, -48.23085463760, 0, 30, false)]
    [InlineData(360, 360, 0, 90, true)]
    [InlineData(0, 0, 0, 0, true)]
    [InlineData(0, 720, 0, 180, true)]
    public void ArcPoint(
        double expectedX,
        double expectedY,
        double headingDegrees,
        double sweepDegrees,
        bool turnLeft)
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = CircleHelper.ArcPoint(start, headingDegrees, 360, sweepDegrees, turnLeft);

        // Assert
        Assert.Equal(expectedX, actual.X, 9);
        Assert.Equal(expectedY, actual.Y, 9);
    }

    [Fact]
    public void ArcPoint_ChordMatchesChordLength()
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var end = CircleHelper.ArcPoint(start, 0, 360, 30, turnLeft: true);

        // Assert
        Assert.Equal(186.35, end.Length, 2);
        Assert.Equal(CircleHelper.ChordLength(360, 30), end.Length, 9);
    }

    [Theory]
    [InlineData(30, 0, 30, true)]
    [InlineData(330, 0, 30, false)]
    [InlineData(0, 270, 90, true)]
    public void ArcEndHeading(
        double expected,
        double headingDegrees,
        double sweepDegrees,
        bool turnLeft)
    {
        // Act
        var actual = CircleHelper.ArcEndHeading(headingDegrees, sweepDegrees, turnLeft);

        // Assert
        Assert.Equal(expected, actual, 9);
    }

    [Theory]
    [InlineData(4, 90, 30)]
    [InlineData(3, 90, 45)]
    [InlineData(2, 10, 45)]
    [InlineData(2, 0, 5)]
    public void ArcPoints_Count(
        int expectedCount,
        double sweepDegrees,
        double maxStepDegrees)
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = CircleHelper.ArcPoints(start, 0, 100, sweepDegrees, turnLeft: true, maxStepDegrees);

        // Assert
        Assert.Equal(expectedCount, actual.Count);
    }

    [Fact]
    public void ArcPoints_StartAndEndAreOnTheArc()
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var actual = CircleHelper.ArcPoints(start, 0, 360, 90, turnLeft: true, 10);

        // Assert
        Assert.Equal(new Point2D(0, 0), actual[0]);
        Assert.Equal(360, actual[^1].X, 9);
        Assert.Equal(360, actual[^1].Y, 9);
        Assert.All(actual, p => Assert.Equal(360, p.DistanceTo(new Point2D(0, 360)), 9));
    }

    [Fact]
    public void ArcPoints_InvalidStep_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => CircleHelper.ArcPoints(default, 0, 10, 90, turnLeft: true, 0));

    [Fact]
    public void TryGetCircleFromThreePoints()
    {
        // Arrange
        var point1 = new Point2D(5, 0);
        var point2 = new Point2D(0, 5);
        var point3 = new Point2D(-5, 0);

        // Act
        var found = CircleHelper.TryGetCircleFromThreePoints(
            point1,
            point2,
            point3,
            out var center,
            out var radius);

        // Assert
        Assert.True(found);
        Assert.Equal(0, center.X, 9);
        Assert.Equal(0, center.Y, 9);
        Assert.Equal(5, radius, 9);
    }

    [Fact]
    public void TryGetCircleFromThreePoints_Collinear_ReturnsFalse()
    {
        // Arrange
        var point1 = new Point2D(0, 0);
        var point2 = new Point2D(1, 1);
        var point3 = new Point2D(2, 2);

        // Act
        var found = CircleHelper.TryGetCircleFromThreePoints(
            point1,
            point2,
            point3,
            out _,
            out var radius);

        // Assert
        Assert.False(found);
        Assert.Equal(0, radius);
    }

    [Theory]
    [InlineData(5, 10, 5)]
    [InlineData(360, 186.34971247381492, 12.266702535935408)]
    public void RadiusFromChordAndSagitta(
        double expected,
        double chord,
        double sagitta)
    {
        // Act
        var actual = CircleHelper.RadiusFromChordAndSagitta(chord, sagitta);

        // Assert
        Assert.Equal(expected, actual, 6);
    }

    [Fact]
    public void RadiusFromChordAndSagitta_ZeroSagitta_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => CircleHelper.RadiusFromChordAndSagitta(10, 0));

    [Fact]
    public void ArcPoints_TooManyPoints_Throws()
    {
        // Arrange
        var start = new Point2D(0, 0);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => CircleHelper.ArcPoints(start, 0, 10, 1e12, turnLeft: true, 1e-3));

        // Assert
        Assert.Equal("maxStepDegrees", exception.ParamName);
    }
}