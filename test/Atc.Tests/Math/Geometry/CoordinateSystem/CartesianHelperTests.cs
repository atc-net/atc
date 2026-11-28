namespace Atc.Tests.Math.Geometry.CoordinateSystem;

public class CartesianHelperTests
{
    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0)]
    public void ComputeCoordinateFromPolar(
        double expectedX,
        double expectedY,
        double angle,
        double radius)
    {
        // Act
        var actual = CartesianHelper.ComputeCoordinateFromPolar(angle, radius);

        // Assert
        Assert.Equal(new Point2D(expectedX, expectedY), actual);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0)]
    public void DistanceBetweenTwoPoints_Point2D(
        double expected,
        double x1,
        double y1,
        double x2,
        double y2)
    {
        // Arrange
        Point2D pointA = new Point2D(x1, y1);
        Point2D pointB = new Point2D(x2, y2);

        // Act
        var actual = CartesianHelper.DistanceBetweenTwoPoints(pointA, pointB);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)]
    public void DistanceBetweenTwoPoints_Point3D(
        double expected,
        double x1,
        double y1,
        double z1,
        double x2,
        double y2,
        double z2)
    {
        // Arrange
        Point3D pointA = new Point3D(x1, y1, z1);
        Point3D pointB = new Point3D(x2, y2, z2);

        // Act
        var actual = CartesianHelper.DistanceBetweenTwoPoints(pointA, pointB);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0)]
    public void DistanceBetweenTwoPoints_CartesianCoordinate(
        double expected,
        double x1,
        double y1,
        double x2,
        double y2)
    {
        // Arrange
        CartesianCoordinate coordinate1 = new CartesianCoordinate(x1, y1);
        CartesianCoordinate coordinate2 = new CartesianCoordinate(x2, y2);

        // Act
        var actual = CartesianHelper.DistanceBetweenTwoPoints(coordinate1, coordinate2);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0)]
    public void DistanceBetweenTwoPoints_2(
        double expected,
        double x1,
        double y1,
        double x2,
        double y2)
    {
        // Act
        var actual = CartesianHelper.DistanceBetweenTwoPoints(x1, y1, x2, y2);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0)]
    public void DistanceBetweenTwoPoints_3(
        double expected,
        double x1,
        double y1,
        double z1,
        double x2,
        double y2,
        double z2)
    {
        // Act
        var actual = CartesianHelper.DistanceBetweenTwoPoints(x1, y1, z1, x2, y2, z2);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0, 0, 0, 5, 0)]
    [InlineData(90, 1, 1, 1, 4)]
    [InlineData(135, 0, 0, -1, 1)]
    [InlineData(270, 0, 0, 0, -2)]
    [InlineData(0, 3, 3, 3, 3)]
    public void HeadingDegrees(
        double expected,
        double fromX,
        double fromY,
        double toX,
        double toY)
    {
        // Arrange
        var from = new Point2D(fromX, fromY);
        var to = new Point2D(toX, toY);

        // Act
        var actual = CartesianHelper.HeadingDegrees(from, to);

        // Assert
        Assert.Equal(expected, actual, 9);
    }

    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(0, 1, 90)]
    [InlineData(-1, 0, 180)]
    [InlineData(0, -1, -90)]
    [InlineData(0.5, 0.8660254037844386, 60)]
    public void DirectionFromDegrees(
        double expectedX,
        double expectedY,
        double degrees)
    {
        // Act
        var actual = CartesianHelper.DirectionFromDegrees(degrees);

        // Assert
        Assert.Equal(expectedX, actual.X, 12);
        Assert.Equal(expectedY, actual.Y, 12);
    }

    [Fact]
    public void PointFromHeading()
    {
        // Arrange
        var start = new Point2D(10, 10);

        // Act
        var actual = CartesianHelper.PointFromHeading(start, 90, 5);

        // Assert
        Assert.Equal(10, actual.X, 12);
        Assert.Equal(15, actual.Y, 12);
    }

    [Theory]
    [InlineData(330, 30, 0)]
    [InlineData(150, 30, 90)]
    [InlineData(60, 30, 45)]
    [InlineData(180, 0, 90)]
    public void MirrorHeading(
        double expected,
        double headingDegrees,
        double axisDegrees)
    {
        // Act
        var actual = CartesianHelper.MirrorHeading(headingDegrees, axisDegrees);

        // Assert
        Assert.Equal(expected, actual, 9);
    }
}