namespace Atc.Tests.Logging;

public sealed class FileLoggerProviderTests : IDisposable
{
    private readonly DirectoryInfo folder = new(Path.Combine(Path.GetTempPath(), $"atc-filelog-{Guid.NewGuid():N}"));

    public void Dispose()
    {
        folder.Refresh();

        if (folder.Exists)
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void CreateLogger_WritesEntriesAtOrAboveTheMinimumLevel()
    {
        // Arrange
        var file = new FileInfo(Path.Combine(folder.FullName, "logs", "app.log"));
        using (var provider = new FileLoggerProvider(file, LogLevel.Information))
        {
            var logger = provider.CreateLogger("Pumps");

            // Act
            logger.LogDebug("Hidden");
            logger.LogInformation("Started {Count} pumps", 3);
            logger.LogError(new InvalidOperationException("Boom"), "Failed");

            // Assert
            Assert.Same(file, provider.File);
            Assert.Equal(LogLevel.Information, provider.MinimumLevel);
            Assert.False(logger.IsEnabled(LogLevel.Debug));
            Assert.True(logger.IsEnabled(LogLevel.Warning));
            Assert.False(logger.IsEnabled(LogLevel.None));
            Assert.Null(logger.BeginScope("scope"));
        }

        var content = File.ReadAllText(file.FullName);
        Assert.DoesNotContain("Hidden", content, StringComparison.Ordinal);
        Assert.Contains("[INF] Pumps: Started 3 pumps", content, StringComparison.Ordinal);
        Assert.Contains("[ERR] Pumps: Failed", content, StringComparison.Ordinal);
        Assert.Contains("System.InvalidOperationException: Boom", content, StringComparison.Ordinal);
    }

    [Fact]
    public void Constructor_AppendsToAnExistingFile()
    {
        // Arrange
        folder.Create();
        var file = new FileInfo(Path.Combine(folder.FullName, "app.log"));
        File.WriteAllText(file.FullName, "first line" + Environment.NewLine);

        // Act
        using (var provider = new FileLoggerProvider(file, LogLevel.Trace))
        {
            provider.CreateLogger("C").LogTrace("second line");
        }

        // Assert
        var lines = File.ReadAllLines(file.FullName);
        Assert.Equal(2, lines.Length);
        Assert.Equal("first line", lines[0]);
        Assert.EndsWith("[TRC] C: second line", lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Dispose_DropsLaterEntries()
    {
        // Arrange
        var file = new FileInfo(Path.Combine(folder.FullName, "app.log"));
        var provider = new FileLoggerProvider(file);
        var logger = provider.CreateLogger("C");

        // Act
        provider.Dispose();
        provider.Dispose();
        logger.LogWarning("after dispose");

        // Assert
        Assert.Empty(File.ReadAllText(file.FullName));
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new FileLoggerProvider(null!));
    }
}