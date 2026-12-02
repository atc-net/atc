// ReSharper disable CheckNamespace
namespace System.IO;

/// <summary>
/// Extension methods for the <see cref="FileInfo"/> class.
/// </summary>
[SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be wrapped", Justification = "OK.")]
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class FileInfoExtensions
{
    /// <param name="fileInfo">The file information representing the file to read.</param>
    extension(FileInfo fileInfo)
    {
        /// <summary>
        /// Reads all bytes from the file into a byte array.
        /// </summary>
        /// <returns>A byte array containing all data from the file.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileInfo"/> is <see langword="null"/>.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        public byte[] ReadToByteArray()
        {
            if (fileInfo is null)
            {
                throw new ArgumentNullException(nameof(fileInfo));
            }

            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException();
            }

            return File.ReadAllBytes(fileInfo.FullName);
        }

        /// <summary>
        /// Asynchronously reads all bytes from the file into a byte array.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the asynchronous operation to complete.</param>
        /// <returns>A task that represents the asynchronous read operation. The task result contains a byte array with all data from the file.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileInfo"/> is <see langword="null"/>.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        public Task<byte[]> ReadToByteArrayAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(fileInfo);

            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException();
            }

    #if NETSTANDARD2_0
            cancellationToken.ThrowIfCancellationRequested();
    #pragma warning disable CA1849 // ReadAllBytesAsync not available in netstandard2.0
            return Task.FromResult(File.ReadAllBytes(fileInfo.FullName));
    #pragma warning restore CA1849
    #else
            return File.ReadAllBytesAsync(fileInfo.FullName, cancellationToken);
    #endif
        }

        /// <summary>
        /// Reads the file content into a <see cref="MemoryStream"/>.
        /// </summary>
        /// <returns>A <see cref="MemoryStream"/> containing the file content with position set to 0.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileInfo"/> is <see langword="null"/>.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        public MemoryStream ReadToMemoryStream()
        {
            if (fileInfo is null)
            {
                throw new ArgumentNullException(nameof(fileInfo));
            }

            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException();
            }

            var bytes = ReadToByteArray(fileInfo);
            var memoryStream = new MemoryStream(bytes);
            memoryStream.Position = 0;
            return memoryStream;
        }

        /// <summary>
        /// Asynchronously reads the file content into a <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the asynchronous operation to complete.</param>
        /// <returns>A task that represents the asynchronous read operation. The task result contains a <see cref="MemoryStream"/> with the file content and position set to 0.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="fileInfo"/> is <see langword="null"/>.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        [SuppressMessage("Style", "IDE0017:Simplify object initialization", Justification = "OK.")]
        public async Task<MemoryStream> ReadToMemoryStreamAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(fileInfo);

            if (!fileInfo.Exists)
            {
                throw new FileNotFoundException();
            }

            var bytes = await ReadToByteArrayAsync(fileInfo, cancellationToken).ConfigureAwait(false);
            var memoryStream = new MemoryStream(bytes);
            memoryStream.Position = 0;
            return memoryStream;
        }
    }
}