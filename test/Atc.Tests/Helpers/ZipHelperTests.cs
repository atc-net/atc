namespace Atc.Tests.Helpers;

public sealed class ZipHelperTests : IDisposable
{
    private readonly DirectoryInfo root = new(Path.Combine(Path.GetTempPath(), $"atc-zip-{Guid.NewGuid():N}"));

    public ZipHelperTests()
        => root.Create();

    public void Dispose()
    {
        root.Refresh();

        if (root.Exists)
        {
            root.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task ExtractToCleanDirectoryAsync_RemovesOldContent_AndExtracts()
    {
        // Arrange
        var zip = CreateZip("package.zip", ("a.txt", "A"), ("sub/b.txt", "B"));
        var target = new DirectoryInfo(Path.Combine(root.FullName, "target"));
        target.Create();
        await File.WriteAllTextAsync(Path.Combine(target.FullName, "old.txt"), "old", TestContext.Current.CancellationToken);

        // Act
        await ZipHelper.ExtractToCleanDirectoryAsync(zip, target, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.False(File.Exists(Path.Combine(target.FullName, "old.txt")));
        Assert.Equal("A", await File.ReadAllTextAsync(Path.Combine(target.FullName, "a.txt"), TestContext.Current.CancellationToken));
        Assert.Equal("B", await File.ReadAllTextAsync(Path.Combine(target.FullName, "sub", "b.txt"), TestContext.Current.CancellationToken));
        Assert.True(File.Exists(zip.FullName));
    }

    [Fact]
    public async Task ExtractToCleanDirectoryAsync_DeleteZipAfter_DeletesTheArchive()
    {
        // Arrange
        var zip = CreateZip("package.zip", ("a.txt", "A"));
        var target = new DirectoryInfo(Path.Combine(root.FullName, "new-target"));

        // Act
        await ZipHelper.ExtractToCleanDirectoryAsync(zip, target, deleteZipAfter: true, TestContext.Current.CancellationToken);

        // Assert
        Assert.True(File.Exists(Path.Combine(target.FullName, "a.txt")));
        Assert.False(File.Exists(zip.FullName));
    }

    [Fact]
    public async Task ExtractToCleanDirectoryAsync_InvalidArguments_Throw()
    {
        // Arrange
        var zip = CreateZip("inside.zip", ("a.txt", "A"));
        var missing = new FileInfo(Path.Combine(root.FullName, "missing.zip"));
        var driveRoot = new DirectoryInfo(Path.GetPathRoot(root.FullName)!);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => ZipHelper.ExtractToCleanDirectoryAsync(null!, root, false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ZipHelper.ExtractToCleanDirectoryAsync(zip, null!, false, CancellationToken.None));
        await Assert.ThrowsAsync<FileNotFoundException>(() => ZipHelper.ExtractToCleanDirectoryAsync(missing, root, false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => ZipHelper.ExtractToCleanDirectoryAsync(zip, driveRoot, false, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => ZipHelper.ExtractToCleanDirectoryAsync(zip, root, false, CancellationToken.None));
        Assert.True(File.Exists(zip.FullName));
    }

    [Fact]
    public async Task ExtractToCleanDirectoryAsync_CorruptArchive_KeepsTheOldContent()
    {
        // Arrange
        var zip = new FileInfo(Path.Combine(root.FullName, "broken.zip"));
        await File.WriteAllTextAsync(zip.FullName, "not a zip archive", TestContext.Current.CancellationToken);
        var target = new DirectoryInfo(Path.Combine(root.FullName, "target"));
        target.Create();
        await File.WriteAllTextAsync(Path.Combine(target.FullName, "old.txt"), "old", TestContext.Current.CancellationToken);

        // Act
        await Assert.ThrowsAnyAsync<InvalidDataException>(
            () => ZipHelper.ExtractToCleanDirectoryAsync(zip, target, cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.Equal("old", await File.ReadAllTextAsync(Path.Combine(target.FullName, "old.txt"), TestContext.Current.CancellationToken));
        Assert.Equal("target", Assert.Single(root.GetDirectories()).Name);
    }

    [Fact]
    public async Task ExtractToCleanDirectoryAsync_LeavesNoTemporaryFolders()
    {
        // Arrange
        var zip = CreateZip("package.zip", ("a.txt", "A"));
        var target = new DirectoryInfo(Path.Combine(root.FullName, "target"));
        target.Create();
        await File.WriteAllTextAsync(Path.Combine(target.FullName, "old.txt"), "old", TestContext.Current.CancellationToken);

        // Act
        await ZipHelper.ExtractToCleanDirectoryAsync(zip, target, cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("target", Assert.Single(root.GetDirectories()).Name);
        Assert.Equal("a.txt", Assert.Single(target.GetFiles()).Name);
    }

    private FileInfo CreateZip(
        string name,
        params (string Path, string Content)[] entries)
    {
        var file = new FileInfo(Path.Combine(root.FullName, name));
        using (var archive = ZipFile.Open(file.FullName, ZipArchiveMode.Create))
        {
            foreach (var (path, content) in entries)
            {
                var entry = archive.CreateEntry(path);
                using var writer = new StreamWriter(entry.Open());
                writer.Write(content);
            }
        }

        file.Refresh();
        return file;
    }

    [Fact]
    public void ExtractToCleanDirectoryAsync_NullZipFile_ReturnsAFaultedTask()
    {
        // Arrange
        FileInfo zipFile = null!;
        var targetDirectory = new DirectoryInfo(Path.Combine(root.FullName, "target"));
        var deleteZipAfter = false;
        var cancellationToken = CancellationToken.None;

        // Act
        var task = ZipHelper.ExtractToCleanDirectoryAsync(zipFile, targetDirectory, deleteZipAfter, cancellationToken);

        // Assert
        Assert.True(task.IsFaulted);
        Assert.IsType<ArgumentNullException>(task.Exception!.InnerException);
    }
}