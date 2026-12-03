namespace Atc.Data.Models;

/// <summary>
/// A file that <c>DirectoryInfo.ApplyRetention</c> could not delete, for example because it was in use.
/// </summary>
/// <param name="File">The file.</param>
/// <param name="Exception">The <see cref="IOException"/> or <see cref="UnauthorizedAccessException"/> that the deletion threw.</param>
public sealed record FileRetentionFailure(
    FileInfo File,
    Exception Exception);