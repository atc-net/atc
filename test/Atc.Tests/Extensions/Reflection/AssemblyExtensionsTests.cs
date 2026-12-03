namespace Atc.Tests.Extensions.Reflection;

public class AssemblyExtensionsTests
{
    [Fact]
    public void GetFileVersion()
    {
        // Act
        var actual = Assembly.GetExecutingAssembly().GetFileVersion();

        // Assert
        Assert.NotNull(actual);
    }

    [Fact]
    public void IsDebugBuild()
    {
        // Act
        var actual = Assembly.GetExecutingAssembly().IsDebugBuild();

        // Assert
#if DEBUG
        Assert.True(actual);
#else
        Assert.False(actual);
#endif
    }

    [Theory]
    [InlineData(null, nameof(UnexpectedTypeException))]
    [InlineData(typeof(AssemblyExtensionsTests), nameof(AssemblyExtensionsTests))]
    public void GetExportedTypeByName(
        Type? expected,
        string typeName)
    {
        // Arrange
        var assembly = Assembly.GetExecutingAssembly();

        // Act
        var actual = assembly.GetExportedTypeByName(typeName);

        // Assert
        if (expected is null)
        {
            Assert.Null(actual);
        }
        else
        {
            Assert.NotNull(actual);
            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public void GetBeautifiedName()
    {
        // Act
        var actual = Assembly.GetExecutingAssembly().GetBeautifiedName();

        // Assert
        Assert.NotNull(actual);
        Assert.Equal("Atc Tests", actual);
    }

    [Fact]
    public void GetTypesInheritingFromType()
    {
        // Arrange
        var assembly = typeof(KeyValueItem).Assembly;
        var type = typeof(KeyValueItem);

        // Act
        var types = assembly.GetTypesInheritingFromType(type);

        // Assert
        types
            .Should().NotBeNull()
            .And.HaveCountGreaterThanOrEqualTo(1);
    }

    [Fact]
    public void GetResourceManagers()
    {
        // Arrange
        var assembly = typeof(KeyValueItem).Assembly;

        // Act
        var actual = assembly.GetResourceManagers();

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(4);
    }

    [Theory]
    [InlineData("Atc.Tests.XUnitTestData.EmbeddedText.txt")]
    [InlineData("XUnitTestData.EmbeddedText.txt")]
    public void GetRequiredManifestResourceStream(string resourceName)
    {
        // Act
        using var stream = typeof(AssemblyExtensionsTests).Assembly.GetRequiredManifestResourceStream(resourceName);

        // Assert
        Assert.True(stream.Length > 0);
    }

    [Fact]
    public void GetRequiredManifestResourceStream_Missing_ListsTheAvailableResources()
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => typeof(AssemblyExtensionsTests).Assembly.GetRequiredManifestResourceStream("Missing.txt"));

        // Assert
        Assert.Contains("Atc.Tests.XUnitTestData.EmbeddedText.txt", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void GetRequiredManifestResourceStream_AmbiguousName_Throws()
    {
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => typeof(AssemblyExtensionsTests).Assembly.GetRequiredManifestResourceStream("EmbeddedText.txt"));

        // Assert
        Assert.Contains("More than one", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ReadManifestResourceAsString()
    {
        // Act
        var actual = typeof(AssemblyExtensionsTests).Assembly.ReadManifestResourceAsString("XUnitTestData.EmbeddedText.txt");

        // Assert
        Assert.Equal("Hello from an embedded resource.", actual);
    }

    [Fact]
    public Task ReadManifestResourceAsStringAsync()
    {
        // Act: called outside an async method, where the code-compliance check can see the call
        var task = typeof(AssemblyExtensionsTests).Assembly.ReadManifestResourceAsStringAsync("XUnitTestData.Other.EmbeddedText.txt");

        // Assert
        return AssertTextAsync("Another resource with the same file name.", task);
    }

    private static async Task AssertTextAsync(
        string expected,
        Task<string> task)
    {
        var actual = await task;
        Assert.Equal(expected, actual);
    }
}