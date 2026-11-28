namespace Atc.Tests.Structs;

public class Point2DTests
{
    [Theory]
    [InlineData(true, 0, 0)]
    [InlineData(false, 1, 0)]
    [InlineData(false, 0, 1)]
    [InlineData(false, 1, 1)]
    public void IsDefault(
        bool expected,
        int x,
        int y)
    {
        // Arrange
        var input = new Point2D(x, y);

        // Act
        var actual = input.IsDefault;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsDefault_WithTinyNonZeroX_ReturnsFalse()
    {
        // Arrange — value must exceed DoubleEpsilon (1e-9) to be considered non-default
        var input = new Point2D(DoubleExtensions.DoubleEpsilon * 10, 0);

        // Act / Assert
        Assert.False(input.IsDefault);
    }

    [Fact]
    public void IsDefault_WithTinyNonZeroY_ReturnsFalse()
    {
        var input = new Point2D(0, DoubleExtensions.DoubleEpsilon * 10);
        Assert.False(input.IsDefault);
    }

    [Theory]
    [InlineData("0, 0", 0, 0)]
    [InlineData("1, 0", 1, 0)]
    [InlineData("0, 1", 0, 1)]
    [InlineData("1, 1", 1, 1)]
    public void ToStringShort(
        string expected,
        int x,
        int y)
    {
        // Arrange
        var input = new Point2D(x, y);

        // Act
        var actual = input.ToStringShort();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Operators_AddSubtractNegate()
    {
        // Arrange
        var a = new Point2D(1, 2);
        var b = new Point2D(3, 5);

        // Act & Assert
        Assert.Equal(new Point2D(4, 7), a + b);
        Assert.Equal(new Point2D(-2, -3), a - b);
        Assert.Equal(new Point2D(-1, -2), -a);
        Assert.Equal(new Point2D(4, 7), Point2D.Add(a, b));
        Assert.Equal(new Point2D(-2, -3), Point2D.Subtract(a, b));
        Assert.Equal(new Point2D(-1, -2), Point2D.Negate(a));
    }

    [Fact]
    public void Operators_MultiplyDivide()
    {
        // Arrange
        var a = new Point2D(1, -2);

        // Act & Assert
        Assert.Equal(new Point2D(3, -6), a * 3);
        Assert.Equal(new Point2D(3, -6), 3 * a);
        Assert.Equal(new Point2D(0.5, -1), a / 2);
        Assert.Equal(new Point2D(3, -6), Point2D.Multiply(a, 3));
        Assert.Equal(new Point2D(0.5, -1), Point2D.Divide(a, 2));
    }

    [Fact]
    public void Length_And_LengthSquared()
    {
        // Arrange
        var a = new Point2D(3, 4);

        // Act & Assert
        Assert.Equal(5, a.Length);
        Assert.Equal(25, a.LengthSquared);
    }

    [Fact]
    public void Normalize_ReturnsUnitVector()
    {
        // Act
        var actual = new Point2D(3, 4).Normalize();

        // Assert
        Assert.Equal(0.6, actual.X, 12);
        Assert.Equal(0.8, actual.Y, 12);
    }

    [Fact]
    public void Normalize_ZeroVector_ReturnsZero()
        => Assert.Equal(default, new Point2D(0, 0).Normalize());

    [Fact]
    public void Dot_And_Cross()
    {
        // Arrange
        var a = new Point2D(1, 2);
        var b = new Point2D(3, 4);

        // Act & Assert
        Assert.Equal(11, a.Dot(b));
        Assert.Equal(-2, a.Cross(b));
        Assert.Equal(2, b.Cross(a));
    }

    [Fact]
    public void DistanceTo()
    {
        // Arrange
        var a = new Point2D(1, 1);
        var b = new Point2D(4, 5);

        // Act & Assert
        Assert.Equal(5, a.DistanceTo(b));
    }

    [Theory]
    [InlineData(0, 1, 1, 0, 90)]
    [InlineData(-1, 0, 1, 0, 180)]
    [InlineData(0, -1, 1, 0, -90)]
    [InlineData(0.7071067811865476, 0.7071067811865476, 1, 0, 45)]
    public void Rotate(
        double expectedX,
        double expectedY,
        double x,
        double y,
        double degrees)
    {
        // Arrange
        var point = new Point2D(x, y);

        // Act
        var actual = point.Rotate(degrees);

        // Assert
        Assert.Equal(expectedX, actual.X, 12);
        Assert.Equal(expectedY, actual.Y, 12);
        Assert.Equal(point.Length, actual.Length, 12);
    }

    [Fact]
    public void RotateAround()
    {
        // Arrange
        var point = new Point2D(2, 1);
        var pivot = new Point2D(1, 1);

        // Act
        var actual = point.RotateAround(pivot, 90);

        // Assert
        Assert.Equal(1, actual.X, 12);
        Assert.Equal(2, actual.Y, 12);
    }

    [Theory]
    [InlineData(true, 0.0004)]
    [InlineData(true, 0.0005)]
    [InlineData(false, 0.0006)]
    public void IsNear(
        bool expected,
        double offset)
    {
        // Arrange
        var a = new Point2D(0, 0);
        var b = new Point2D(offset, 0);

        // Act
        var actual = a.IsNear(b, 0.0005);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsNear_NegativeTolerance_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Point2D(1, 1).IsNear(new Point2D(1, 1), -1));

    [Fact]
    public void SnapToGrid()
    {
        // Arrange
        var point = new Point2D(11.2, -7.4);

        // Act & Assert
        Assert.Equal(new Point2D(10, -5), point.SnapToGrid(5));
    }

    [Theory]
    [InlineData(1, -2, 1, 2, 0, 0, 0)]
    [InlineData(-1, 2, 1, 2, 0, 0, 90)]
    [InlineData(2, 1, 1, 2, 0, 0, 45)]
    [InlineData(1, 0, 1, 2, 0, 1, 0)]
    public void MirrorAcross(
        double expectedX,
        double expectedY,
        double x,
        double y,
        double lineX,
        double lineY,
        double lineDegrees)
    {
        // Arrange
        var point = new Point2D(x, y);
        var linePoint = new Point2D(lineX, lineY);

        // Act
        var actual = point.MirrorAcross(linePoint, lineDegrees);

        // Assert
        Assert.Equal(expectedX, actual.X, 12);
        Assert.Equal(expectedY, actual.Y, 12);
    }

    [Fact]
    public void Lerp()
    {
        // Arrange
        var a = new Point2D(0, 10);
        var b = new Point2D(10, 20);

        // Act & Assert
        Assert.Equal(new Point2D(2.5, 12.5), a.Lerp(b, 0.25));
        Assert.Equal(a, a.Lerp(b, 0));
        Assert.Equal(b, a.Lerp(b, 1));
    }

    [Fact]
    public void Serialize_KeepsTheExistingJsonShape()
    {
        // Arrange
        var point = new Point2D(3, 4);

        // Act
        var json = JsonSerializer.Serialize(point);

        // Assert
        Assert.Equal("{\"X\":3,\"Y\":4,\"IsDefault\":false}", json);
    }
}