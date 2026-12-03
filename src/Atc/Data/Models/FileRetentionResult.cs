namespace Atc.Data.Models;

/// <summary>
/// The outcome of <c>DirectoryInfo.ApplyRetention</c>.
/// </summary>
/// <param name="Deleted">The files deleted, newest first per group; in a dry run, the files that would be deleted.</param>
/// <param name="Kept">The files the policy keeps, newest first per group.</param>
/// <param name="Failed">The files that should have been deleted but could not be; empty in a dry run.</param>
/// <param name="IsDryRun">Whether this was a dry run, so nothing was deleted.</param>
public sealed record FileRetentionResult(
    IReadOnlyList<FileInfo> Deleted,
    IReadOnlyList<FileInfo> Kept,
    IReadOnlyList<FileRetentionFailure> Failed,
    bool IsDryRun);