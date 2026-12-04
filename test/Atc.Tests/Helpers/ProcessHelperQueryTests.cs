namespace Atc.Tests.Helpers;

// Matches on the executable path; on Linux and macOS the host path can be a symlink, so this runs as an integration test like ProcessHelperTests.
[Trait(Traits.Category, Traits.Categories.Integration)]
public class ProcessHelperQueryTests
{
    [Fact]
    public void IsRunning_TheTestHostExecutable_IsTrue()
    {
        // Arrange
        var file = new FileInfo(Environment.ProcessPath!);

        // Act
        var isRunning = ProcessHelper.IsRunning(file);
        var processes = ProcessHelper.GetRunningProcesses(file);

        // Assert
        Assert.True(isRunning);
        Assert.Contains(processes, x => x.Id == Environment.ProcessId);

        foreach (var process in processes)
        {
            process.Dispose();
        }
    }

    [Fact]
    public void IsRunning_AFileThatIsNotRunning_IsFalse()
    {
        // Arrange
        var file = new FileInfo(Path.Combine(Path.GetTempPath(), $"not-running-{Guid.NewGuid():N}.exe"));

        // Act & Assert
        Assert.False(ProcessHelper.IsRunning(file));
        Assert.Empty(ProcessHelper.GetRunningProcesses(file));
    }

    [Fact]
    public void NullFile_Throws()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => ProcessHelper.IsRunning(null!));
        Assert.Throws<ArgumentNullException>(() => ProcessHelper.GetRunningProcesses(null!));
    }
}