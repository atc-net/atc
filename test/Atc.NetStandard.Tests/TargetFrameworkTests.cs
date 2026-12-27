namespace Atc.NetStandard.Tests;

public class TargetFrameworkTests
{
    [Fact]
    public void Atc_IsNetStandardBuild()
    {
        // Arrange
        var assembly = typeof(DateTimeExtensions).Assembly;

        // Act
        var actual = assembly.GetCustomAttribute<TargetFrameworkAttribute>();

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(".NETStandard,Version=v2.0", actual.FrameworkName);
    }
}