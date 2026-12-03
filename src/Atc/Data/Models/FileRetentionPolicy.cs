namespace Atc.Data.Models;

/// <summary>
/// Which files <c>DirectoryInfo.ApplyRetention</c> deletes, for example old log files or exports.
/// </summary>
/// <remarks>
/// Files are ranked per group from newest to oldest by <see cref="FileSystemInfo.LastWriteTimeUtc"/>. A file is
/// deleted when it is beyond the <see cref="KeepNewest"/> newest of its group, or older than <see cref="MaxAge"/>,
/// unless it is one of the <see cref="KeepAtLeast"/> newest of its group. At least one of <see cref="KeepNewest"/>
/// and <see cref="MaxAge"/> must be set.
/// </remarks>
public sealed class FileRetentionPolicy
{
    /// <summary>
    /// Gets the pattern of the files the policy applies to, such as <c>*.log</c>; <c>*</c> by default.
    /// </summary>
    public string SearchPattern { get; init; } = "*";

    /// <summary>
    /// Gets a value indicating whether files in subdirectories are included. Empty directories are not removed.
    /// </summary>
    public bool Recursive { get; init; }

    /// <summary>
    /// Gets the number of newest files to keep in each group; older files are deleted. <see langword="null"/> keeps any number.
    /// </summary>
    public int? KeepNewest { get; init; }

    /// <summary>
    /// Gets the age after which a file is deleted, measured from its last write. <see langword="null"/> keeps files of any age.
    /// </summary>
    public TimeSpan? MaxAge { get; init; }

    /// <summary>
    /// Gets the number of newest files in each group that are never deleted, even when they are older than
    /// <see cref="MaxAge"/>; for example 1 to always keep the latest log. 0 by default.
    /// </summary>
    public int KeepAtLeast { get; init; }

    /// <summary>
    /// Gets a function that puts files in groups that are ranked separately, such as one group per log name
    /// (<c>f =&gt; f.Name.Split('_')[0]</c>) or per directory (<c>f =&gt; f.DirectoryName</c>).
    /// <see langword="null"/> ranks all matching files together.
    /// </summary>
    public Func<FileInfo, string?>? GroupBy { get; init; }

    /// <summary>
    /// Gets a value indicating whether to only report which files would be deleted, without deleting them.
    /// </summary>
    public bool DryRun { get; init; }
}