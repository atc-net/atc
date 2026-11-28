namespace Atc.Tests.Math.Geometry;

public class Transform2DTests
{
    private static void AssertPoint(
        double expectedX,
        double expectedY,
        Point2D actual)
    {
        Assert.Equal(expectedX, actual.X, 9);
        Assert.Equal(expectedY, actual.Y, 9);
    }

    [Fact]
    public void Apply_Identity()
    {
        // Arrange
        var transform = Transform2D.Identity;
        var point = new Point2D(3, 4);

        // Act
        var actual = transform.Apply(point);

        // Assert
        AssertPoint(3, 4, actual);
    }

    [Fact]
    public void Translation_Values()
    {
        // Arrange
        var point = new Point2D(3, 4);

        // Act
        var transform = Transform2D.Translation(1, 2);

        // Assert
        AssertPoint(4, 6, transform.Apply(point));
    }

    [Fact]
    public void Translation_Point()
    {
        // Arrange
        var offset = new Point2D(1, 2);
        var point = new Point2D(3, 4);

        // Act
        var transform = Transform2D.Translation(offset);

        // Assert
        AssertPoint(4, 6, transform.Apply(point));
        AssertPoint(offset.X, offset.Y, transform.Apply(default));
    }

    [Fact]
    public void Rotation()
    {
        // Arrange
        var pivot = new Point2D(1, 1);
        var point = new Point2D(2, 1);
        var unitX = new Point2D(1, 0);
        var aboutOrigin = Transform2D.Rotation(90);

        // Act
        var aboutPivot = Transform2D.Rotation(90, pivot);

        // Assert
        AssertPoint(0, 1, aboutOrigin.Apply(unitX));
        AssertPoint(1, 2, aboutPivot.Apply(point));
    }

    [Fact]
    public void Scale()
    {
        // Arrange
        var transform = Transform2D.Scale(2, -1);
        var point = new Point2D(3, 4);

        // Act & Assert
        AssertPoint(6, -4, transform.Apply(point));
    }

    [Fact]
    public void Mirror_ThroughOrigin()
    {
        // Arrange
        var point = new Point2D(1, 2);

        // Act
        var transform = Transform2D.Mirror(0);

        // Assert
        AssertPoint(1, -2, transform.Apply(point));
        Assert.True(Transform2D.Mirror(30).IsMirrored);
        Assert.False(Transform2D.Rotation(30).IsMirrored);
    }

    [Fact]
    public void Mirror_ThroughLinePoint()
    {
        // Arrange
        var linePoint = new Point2D(0, 1);
        var point = new Point2D(1, 2);

        // Act
        var transform = Transform2D.Mirror(linePoint, 0);

        // Assert
        AssertPoint(1, 0, transform.Apply(point));
        AssertPoint(linePoint.X, linePoint.Y, transform.Apply(linePoint));
    }

    [Fact]
    public void Determinant()
    {
        Assert.Equal(1, Transform2D.Rotation(37).Determinant, 12);
        Assert.Equal(-2, Transform2D.Scale(2, -1).Determinant, 12);
    }

    [Fact]
    public void Then_AppliesThisFirst()
    {
        // Arrange: rotate a quarter turn, then move 10 along x
        var rotation = Transform2D.Rotation(90);
        var translation = Transform2D.Translation(10, 0);
        var point = new Point2D(1, 0);

        // Act
        var transform = rotation.Then(translation);

        // Assert
        AssertPoint(10, 1, transform.Apply(point));
    }

    [Fact]
    public void FromRotationAndTranslation()
    {
        // Arrange
        var translation = new Point2D(10, 0);
        var point = new Point2D(1, 0);

        // Act
        var transform = Transform2D.FromRotationAndTranslation(90, translation);

        // Assert
        AssertPoint(10, 1, transform.Apply(point));
        Assert.Equal(90, transform.ApplyToHeading(0), 9);
    }

    [Fact]
    public void ApplyToVector_IgnoresTranslation()
    {
        // Arrange
        var translation = new Point2D(10, 5);
        var vector = new Point2D(1, 0);
        var transform = Transform2D.FromRotationAndTranslation(90, translation);

        // Act
        var actual = transform.ApplyToVector(vector);

        // Assert
        AssertPoint(0, 1, actual);
        Assert.Equal(vector.Length, actual.Length, 12);
        AssertPoint(10, 6, transform.Apply(vector));
    }

    [Theory]
    [InlineData(120, 30, 90)]
    [InlineData(0, 270, 90)]
    public void ApplyToHeading_Rotation(
        double expected,
        double heading,
        double rotation)
        => Assert.Equal(expected, Transform2D.Rotation(rotation).ApplyToHeading(heading), 9);

    [Fact]
    public void ApplyToHeading_Mirror()
        => Assert.Equal(330, Transform2D.Mirror(0).ApplyToHeading(30), 9);

    [Fact]
    public void TryInvert()
    {
        // Arrange
        var pivot = new Point2D(4, -2);
        var scale = Transform2D.Scale(2, 3);
        var transform = Transform2D.Rotation(33, pivot).Then(scale);
        var point = new Point2D(7, 11);

        // Act
        var ok = transform.TryInvert(out var inverse);

        // Assert
        Assert.True(ok);
        AssertPoint(7, 11, inverse.Apply(transform.Apply(point)));
    }

    [Fact]
    public void TryInvert_Singular_ReturnsFalse()
    {
        Assert.False(Transform2D.Scale(0, 1).TryInvert(out var inverse));
        Assert.Equal(Transform2D.Identity, inverse);
    }

    [Fact]
    public void Invert()
    {
        // Arrange
        var origin = new Point2D(0, 0);

        // Act
        var inverse = Transform2D.Translation(1, 2).Invert();

        // Assert
        AssertPoint(-1, -2, inverse.Apply(origin));
    }

    [Fact]
    public void Invert_Singular_Throws()
        => Assert.Throws<InvalidOperationException>(() => Transform2D.Scale(0, 0).Invert());
}