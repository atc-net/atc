namespace Atc.Helpers;

/// <summary>
/// Helpers for zip archives.
/// </summary>
public static class ZipHelper
{
    /// <summary>
    /// Extracts a zip archive into a folder that holds nothing else afterwards: anything already in the folder is
    /// replaced, for example an older version of an unpacked package.
    /// </summary>
    /// <remarks>
    /// The archive is extracted into a temporary folder next to the target first, and the target is replaced only
    /// when that succeeds. A corrupt archive, a full disk or a cancellation therefore leaves the previous contents in
    /// place. Entries whose path would land outside the folder are refused by the framework, which throws an
    /// <see cref="IOException"/>.
    /// </remarks>
    /// <param name="zipFile">The zip archive.</param>
    /// <param name="targetDirectory">The folder to extract into; created if missing.</param>
    /// <param name="deleteZipAfter">Whether to delete the archive once it has been extracted.</param>
    /// <param name="cancellationToken">Stops the extraction.</param>
    /// <returns>A task that completes when the archive has been extracted.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="zipFile"/> or <paramref name="targetDirectory"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException"><paramref name="zipFile"/> does not exist.</exception>
    /// <exception cref="ArgumentException"><paramref name="targetDirectory"/> is a drive root, or contains the archive.</exception>
    public static async Task ExtractToCleanDirectoryAsync(
        FileInfo zipFile,
        DirectoryInfo targetDirectory,
        bool deleteZipAfter = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(zipFile);
        ArgumentNullException.ThrowIfNull(targetDirectory);

        zipFile.Refresh();

        if (!zipFile.Exists)
        {
            throw new FileNotFoundException($"File not found: {zipFile.FullName}", zipFile.FullName);
        }

        var target = Path.GetFullPath(targetDirectory.FullName).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (target.Length == 0 || string.Equals(Path.GetPathRoot(targetDirectory.FullName)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), target, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Refusing to clean a drive root.", nameof(targetDirectory));
        }

        if (zipFile.FullName.StartsWith(target + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("The archive cannot be inside the folder that is cleaned.", nameof(targetDirectory));
        }

        cancellationToken.ThrowIfCancellationRequested();
        var suffix = Guid.NewGuid().ToString("N").Substring(0, 8);
        var staging = target + ".extracting-" + suffix;
        Directory.CreateDirectory(staging);

        try
        {
#if NET
            await ZipFile.ExtractToDirectoryAsync(zipFile.FullName, staging, overwriteFiles: false, cancellationToken).ConfigureAwait(false);
#else
            await Task.Run(() => ZipFile.ExtractToDirectory(zipFile.FullName, staging), cancellationToken).ConfigureAwait(false);
#endif
            ReplaceDirectory(staging, target, target + ".previous-" + suffix);
        }
        catch
        {
            TryDeleteDirectory(staging);
            throw;
        }

        if (deleteZipAfter)
        {
            zipFile.Delete();
        }

        targetDirectory.Refresh();
    }

    private static void ReplaceDirectory(
        string source,
        string target,
        string backup)
    {
        if (!Directory.Exists(target))
        {
            Directory.Move(source, target);
            return;
        }

        // Move the old folder aside first, so it can be put back if the new one cannot be moved in.
        Directory.Move(target, backup);

        try
        {
            Directory.Move(source, target);
        }
        catch
        {
            Directory.Move(backup, target);
            throw;
        }

        TryDeleteDirectory(backup);
    }

    private static void TryDeleteDirectory(string path)
    {
        try
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
        catch (IOException)
        {
            // Left behind; a later run uses a new name.
        }
        catch (UnauthorizedAccessException)
        {
            // Left behind; a later run uses a new name.
        }
    }
}