namespace Atc.XUnit.Tests.XUnitTestTypes;

/// <summary>
/// Tests written in the shapes the compliance scan must recognize: calls on an inline <c>new</c> value,
/// value-type arguments created inline, and two overloads called in the same test.
/// </summary>
public class ComplianceSampleVectorTests
{
    [Fact]
    public void Rotate()
    {
        // Arrange (a single-use local: the decompiler turns it back into an inline 'new' receiver)
        var vector = new ComplianceSampleVector(1, 0);

        // Act
        var actual = vector.Rotate(90);

        // Assert
        Assert.Equal(new ComplianceSampleVector(0, 1), actual);
    }

    [Fact]
    public void Translate()
    {
        // Arrange
        var offset = new ComplianceSampleVector(1, 2);

        // Act
        var byValues = ComplianceSampleVector.Translate(1, 2);
        var byVector = ComplianceSampleVector.Translate(offset);

        // Assert
        Assert.Equal(byValues, byVector);
    }

    [Fact]
    public void DistanceTo()
        => Assert.Equal(5, new ComplianceSampleVector(0, 0).DistanceTo(new ComplianceSampleVector(3, 4)));
}