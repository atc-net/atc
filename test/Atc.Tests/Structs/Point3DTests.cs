namespace Atc.Tests.Structs;

public class Point3DTests
{
    [Theory]
    [InlineData(true, 0, 0, 0)]
    [InlineData(false, 1, 0, 0)]
    [InlineData(false, 0, 1, 0)]
    [InlineData(false, 1, 1, 0)]
    public void IsDefault(
        bool expected,
        int x,
        int y,
        int z)
    {
        // Arrange
        var input = new Point3D(x, y, z);

        // Act
        var actual = input.IsDefault;

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void IsDefault_WithTinyNonZeroZ_ReturnsFalse()
    {
        var input = new Point3D(0, 0, double.Epsilon);
        Assert.False(input.IsDefault);
    }

    [Theory]
    [InlineData("0, 0, 0", 0, 0, 0)]
    [InlineData("1, 0, 0", 1, 0, 0)]
    [InlineData("0, 1, 0", 0, 1, 0)]
    [InlineData("1, 1, 0", 1, 1, 0)]
    public void ToStringShort(
        string expected,
        int x,
        int y,
        int z)
    {
        // Arrange
        var input = new Point3D(x, y, z);

        // Act
        var actual = input.ToStringShort();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Operators_AddSubtractNegate()
    {
        // Arrange
        var a = new Point3D(1, 2, 3);
        var b = new Point3D(4, 6, 8);

        // Act & Assert
        Assert.Equal(new Point3D(5, 8, 11), a + b);
        Assert.Equal(new Point3D(-3, -4, -5), a - b);
        Assert.Equal(new Point3D(-1, -2, -3), -a);
        Assert.Equal(new Point3D(5, 8, 11), Point3D.Add(a, b));
        Assert.Equal(new Point3D(-3, -4, -5), Point3D.Subtract(a, b));
        Assert.Equal(new Point3D(-1, -2, -3), Point3D.Negate(a));
    }

    [Fact]
    public void Operators_MultiplyDivide()
    {
        // Arrange
        var a = new Point3D(1, -2, 4);

        // Act & Assert
        Assert.Equal(new Point3D(2, -4, 8), a * 2);
        Assert.Equal(new Point3D(2, -4, 8), 2 * a);
        Assert.Equal(new Point3D(0.5, -1, 2), a / 2);
        Assert.Equal(new Point3D(2, -4, 8), Point3D.Multiply(a, 2));
        Assert.Equal(new Point3D(0.5, -1, 2), Point3D.Divide(a, 2));
    }

    [Fact]
    public void Length_And_LengthSquared()
    {
        // Arrange
        var a = new Point3D(2, 3, 6);

        // Act & Assert
        Assert.Equal(7, a.Length);
        Assert.Equal(49, a.LengthSquared);
    }

    [Fact]
    public void Normalize_ReturnsUnitVector()
    {
        // Act
        var actual = new Point3D(2, 3, 6).Normalize();

        // Assert
        Assert.Equal(2.0 / 7, actual.X, 12);
        Assert.Equal(3.0 / 7, actual.Y, 12);
        Assert.Equal(6.0 / 7, actual.Z, 12);
    }

    [Fact]
    public void Normalize_ZeroVector_ReturnsZero()
        => Assert.Equal(default, new Point3D(0, 0, 0).Normalize());

    [Fact]
    public void Dot_And_Cross()
    {
        // Arrange
        var x = new Point3D(1, 0, 0);
        var y = new Point3D(0, 1, 0);
        var a = new Point3D(1, 2, 3);
        var b = new Point3D(4, 5, 6);

        // Act & Assert
        Assert.Equal(32, a.Dot(b));
        Assert.Equal(new Point3D(0, 0, 1), x.Cross(y));
        Assert.Equal(new Point3D(0, 0, -1), y.Cross(x));
    }

    [Fact]
    public void DistanceTo()
    {
        // Arrange
        var a = new Point3D(1, 1, 1);
        var b = new Point3D(3, 4, 7);

        // Act & Assert
        Assert.Equal(7, a.DistanceTo(b));
    }

    [Fact]
    public void IsNear()
    {
        // Arrange
        var a = new Point3D(1, 1, 1);
        var near = new Point3D(1, 1, 1.0004);
        var far = new Point3D(1, 1, 1.0006);

        // Act & Assert
        Assert.True(a.IsNear(near, 0.0005));
        Assert.False(a.IsNear(far, 0.0005));
    }

    [Fact]
    public void IsNear_NegativeTolerance_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new Point3D(1, 1, 1).IsNear(new Point3D(1, 1, 1), -1));

    [Fact]
    public void SnapToGrid()
    {
        // Arrange
        var point = new Point3D(11.2, -7.4, 2.4);

        // Act & Assert
        Assert.Equal(new Point3D(10, -5, 0), point.SnapToGrid(5));
    }

    [Fact]
    public void RotateAboutZ()
    {
        // Arrange
        var point = new Point3D(1, 0, 5);

        // Act
        var actual = point.RotateAboutZ(90);

        // Assert
        Assert.Equal(point.Length, actual.Length, 12);

        // Assert
        Assert.Equal(0, actual.X, 12);
        Assert.Equal(1, actual.Y, 12);
        Assert.Equal(5, actual.Z, 12);
    }

    [Fact]
    public void RotateAboutAxis()
    {
        // Arrange: a quarter turn about +x takes +y to +z
        var point = new Point3D(0, 1, 0);
        var axis = new Point3D(2, 0, 0);

        // Act
        var actual = point.RotateAboutAxis(axis, 90);

        // Assert
        Assert.Equal(0, actual.X, 12);
        Assert.Equal(0, actual.Y, 12);
        Assert.Equal(1, actual.Z, 12);
    }

    [Fact]
    public void RotateAboutAxis_ZeroAxis_Throws()
        => Assert.Throws<ArgumentException>(() => new Point3D(0, 1, 0).RotateAboutAxis(default, 90));

    [Fact]
    public void Lerp()
    {
        // Arrange
        var a = new Point3D(0, 0, 0);
        var b = new Point3D(2, 4, 6);

        // Act
        var actual = a.Lerp(b, 0.5);

        // Assert
        Assert.Equal(new Point3D(1, 2, 3), actual);
        Assert.Equal(a.DistanceTo(actual), b.DistanceTo(actual), 12);
    }

    [Fact]
    public void ToPoint2D()
        => Assert.Equal(new Point2D(1, 2), new Point3D(1, 2, 3).ToPoint2D());

    [Fact]
    public void Serialize_KeepsTheExistingJsonShape()
    {
        // Arrange
        var point = new Point3D(2, 3, 6);

        // Act
        var json = JsonSerializer.Serialize(point);

        // Assert
        Assert.Equal("{\"X\":2,\"Y\":3,\"Z\":6,\"IsDefault\":false}", json);
    }
}