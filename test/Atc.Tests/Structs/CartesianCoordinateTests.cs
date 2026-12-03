namespace Atc.Tests.Structs;

public class CartesianCoordinateTests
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
        var input = new CartesianCoordinate(x, y);

        // Act
        var actual = input.IsDefault;

        // Assert
        Assert.Equal(expected, actual);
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
        var input = new CartesianCoordinate(x, y);

        // Act
        var actual = input.ToStringShort();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, 55.676098, 12.568337, 55.676099, 12.568338, 0.00001)]
    [InlineData(false, 55.676098, 12.568337, 55.676199, 12.568337, 0.00001)]
    [InlineData(false, 55.676098, 12.568337, 55.676098, 12.568437, 0.00001)]
    public void Equals_WithTolerance(
        bool expected,
        double latitude1,
        double longitude1,
        double latitude2,
        double longitude2,
        double tolerance)
    {
        // Arrange
        var coordinate1 = new CartesianCoordinate(latitude1, longitude1);
        var coordinate2 = new CartesianCoordinate(latitude2, longitude2);

        // Act
        var actual = coordinate1.Equals(coordinate2, tolerance);

        // Assert
        Assert.Equal(expected, actual);
    }
}