namespace Atc.Tests.Extensions;

/// <summary>
/// Unit tests for <see cref="DirectoryInfoExtensions"/> ApplyRetention. Each test works in its own temporary directory.
/// </summary>
public sealed class DirectoryInfoRetentionExtensionsTests : IDisposable
{
    private readonly DirectoryInfo directory;

    public DirectoryInfoRetentionExtensionsTests()
    {
        directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "atc-retention-" + Guid.NewGuid().ToString("N")));
    }

    public void Dispose()
        => directory.Delete(recursive: true);

    [Fact]
    public void ApplyRetention_KeepNewest_DeletesTheOldest()
    {
        // Arrange
        CreateFile("a.log", daysOld: 1);
        CreateFile("b.log", daysOld: 2);
        CreateFile("c.log", daysOld: 3);
        CreateFile("d.log", daysOld: 4);

        // Act
        var result = directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 2 });

        // Assert
        Assert.Equal(["c.log", "d.log"], result.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        Assert.Equal(["a.log", "b.log"], result.Kept.Select(x => x.Name), StringComparer.Ordinal);
        Assert.Empty(result.Failed);
        Assert.False(result.IsDryRun);
        Assert.Equal(["a.log", "b.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_MaxAge_DeletesOlderFiles()
    {
        // Arrange
        CreateFile("new.log", daysOld: 1);
        CreateFile("old.log", daysOld: 10);

        // Act
        var result = directory.ApplyRetention(new FileRetentionPolicy { MaxAge = TimeSpan.FromDays(5) });

        // Assert
        Assert.Equal(["old.log"], result.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        Assert.Equal(["new.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_KeepAtLeast_KeepsTheNewestEvenWhenTooOld()
    {
        // Arrange
        CreateFile("a.log", daysOld: 10);
        CreateFile("b.log", daysOld: 20);

        // Act
        var result = directory.ApplyRetention(new FileRetentionPolicy { MaxAge = TimeSpan.FromDays(5), KeepAtLeast = 1 });

        // Assert
        Assert.Equal(["b.log"], result.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        Assert.Equal(["a.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_SearchPattern_OnlyTouchesMatchingFiles()
    {
        // Arrange
        CreateFile("a.log", daysOld: 1);
        CreateFile("b.log", daysOld: 2);
        CreateFile("keep.txt", daysOld: 30);

        // Act
        directory.ApplyRetention(new FileRetentionPolicy { SearchPattern = "*.log", KeepNewest = 1 });

        // Assert
        Assert.Equal(["a.log", "keep.txt"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_GroupBy_RanksEachGroupOnItsOwn()
    {
        // Arrange
        CreateFile("api_1.log", daysOld: 1);
        CreateFile("api_2.log", daysOld: 2);
        CreateFile("worker_1.log", daysOld: 5);
        CreateFile("worker_2.log", daysOld: 6);

        // Act
        directory.ApplyRetention(new FileRetentionPolicy
        {
            KeepNewest = 1,
            GroupBy = x => x.Name.Split('_')[0],
        });

        // Assert
        Assert.Equal(["api_1.log", "worker_1.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_Recursive_IncludesSubdirectories()
    {
        // Arrange
        CreateFile("top.log", daysOld: 1);
        CreateFile(Path.Combine("sub", "nested.log"), daysOld: 10);

        // Act
        var notRecursive = directory.ApplyRetention(new FileRetentionPolicy { MaxAge = TimeSpan.FromDays(5) });
        var recursive = directory.ApplyRetention(new FileRetentionPolicy { MaxAge = TimeSpan.FromDays(5), Recursive = true });

        // Assert
        Assert.Empty(notRecursive.Deleted);
        Assert.Equal(["nested.log"], recursive.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        Assert.True(Directory.Exists(Path.Combine(directory.FullName, "sub")));
    }

    [Fact]
    public void ApplyRetention_DryRun_DeletesNothing()
    {
        // Arrange
        CreateFile("a.log", daysOld: 1);
        CreateFile("b.log", daysOld: 2);

        // Act
        var result = directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1, DryRun = true });

        // Assert
        Assert.True(result.IsDryRun);
        Assert.Equal(["b.log"], result.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        Assert.Equal(["a.log", "b.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_FileInUse_IsReportedAndTheSweepGoesOn()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows refuses to delete an open file.");

        // Arrange
        CreateFile("a.log", daysOld: 1);
        CreateFile("b.log", daysOld: 2);
        CreateFile("c.log", daysOld: 3);
        using var open = File.Open(Path.Combine(directory.FullName, "b.log"), FileMode.Open, FileAccess.Read, FileShare.None);

        // Act
        var result = directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1 });

        // Assert
        Assert.Equal(["c.log"], result.Deleted.Select(x => x.Name), StringComparer.Ordinal);
        var failure = Assert.Single(result.Failed);
        Assert.Equal("b.log", failure.File.Name);
        Assert.IsType<IOException>(failure.Exception, exactMatch: false);
    }

    [Fact]
    public void ApplyRetention_Cancelled_Throws()
    {
        // Arrange
        CreateFile("a.log", daysOld: 1);
        CreateFile("b.log", daysOld: 2);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        Assert.Throws<OperationCanceledException>(
            () => directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1 }, cancellationTokenSource.Token));
        Assert.Equal(["a.log", "b.log"], RemainingFiles(), StringComparer.Ordinal);
    }

    [Fact]
    public void ApplyRetention_InvalidPolicy_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => directory.ApplyRetention(null!));
        Assert.Throws<ArgumentException>(() => directory.ApplyRetention(new FileRetentionPolicy()));
        Assert.Throws<ArgumentException>(() => directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = -1 }));
        Assert.Throws<ArgumentException>(() => directory.ApplyRetention(new FileRetentionPolicy { MaxAge = TimeSpan.FromDays(-1) }));
        Assert.Throws<ArgumentException>(() => directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1, KeepAtLeast = -1 }));
        Assert.Throws<ArgumentException>(() => directory.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1, SearchPattern = string.Empty }));
    }

    [Fact]
    public void ApplyRetention_MissingDirectory_Throws()
    {
        // Arrange
        var missing = new DirectoryInfo(Path.Combine(directory.FullName, "missing"));

        // Act & Assert
        Assert.Throws<DirectoryNotFoundException>(() => missing.ApplyRetention(new FileRetentionPolicy { KeepNewest = 1 }));
    }

    private void CreateFile(
        string relativePath,
        int daysOld)
    {
        var path = Path.Combine(directory.FullName, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, relativePath);
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddDays(-daysOld));
    }

    private string[] RemainingFiles()
        => directory
            .GetFiles()
            .Select(x => x.Name)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
}