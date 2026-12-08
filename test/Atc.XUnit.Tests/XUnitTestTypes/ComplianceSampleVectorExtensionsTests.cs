namespace Atc.XUnit.Tests.XUnitTestTypes;

/// <summary>
/// Tests that call extension methods with an <c>out</c> argument after other arguments, in the shapes the
/// compliance scan must recognize.
/// </summary>
public class ComplianceSampleVectorExtensionsTests
{
    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 0)]
    public void TryScale(
        bool expected,
        double factor)
        => Assert.Equal(expected, new ComplianceSampleVector(1, 1).TryScale(factor, out _));

    [Fact]
    public void TryShift()
    {
        Assert.False(new ComplianceSampleVector(1, 1).TryShift(-2, out _));
        Assert.True(new ComplianceSampleVector(1, 1).TryShift(-2, out var clamped, clamp: true));
        Assert.Equal(new ComplianceSampleVector(0, 1), clamped);
    }
}