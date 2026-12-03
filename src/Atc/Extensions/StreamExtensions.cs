// ReSharper disable once CheckNamespace
namespace System.IO;

/// <summary>
/// Extensions for the <see cref="Stream"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class StreamExtensions
{
    /// <param name="stream">The source stream to copy from. The stream position will be reset to 0 before copying.</param>
    extension(Stream stream)
    {
        /// <summary>
        /// Copies the stream to another stream and reports how far it has got, for example to show a progress bar for
        /// a download or an upload.
        /// </summary>
        /// <param name="destination">The stream to copy to.</param>
        /// <param name="totalBytes">
        /// The number of bytes expected, such as an HTTP <c>Content-Length</c>; when <see langword="null"/> or not
        /// positive, the source length is used if it can seek, and otherwise no progress is reported until the end.
        /// </param>
        /// <param name="progress">Receives the percentage copied, from 0 to 100; 100 is always reported at the end.</param>
        /// <param name="bufferSize">The size of each read, in bytes.</param>
        /// <param name="cancellationToken">Stops the copy.</param>
        /// <returns>The number of bytes copied.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="stream"/> or <paramref name="destination"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="bufferSize"/> is not positive.</exception>
        public async Task<long> CopyToAsync(
            Stream destination,
            long? totalBytes,
            IProgress<double>? progress,
            int bufferSize = 81920,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);
            ArgumentNullException.ThrowIfNull(destination);
            if (bufferSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bufferSize), bufferSize, "The buffer size must be positive.");
            }

            var total = totalBytes is > 0
                ? totalBytes.Value
                : stream.CanSeek ? stream.Length - stream.Position : 0;
            var buffer = new byte[bufferSize];
            long copied = 0;
            var lastPercent = -1d;
            while (true)
            {
#if NET
                var read = await stream.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    break;
                }

                await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
#else
                var read = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken).ConfigureAwait(false);
                if (read == 0)
                {
                    break;
                }

                await destination.WriteAsync(buffer, 0, read, cancellationToken).ConfigureAwait(false);
#endif
                copied += read;
                if (progress is not null && total > 0)
                {
                    var percent = System.Math.Min(100d, System.Math.Round(copied * 100d / total, 1));
                    if (percent > lastPercent && percent < 100)
                    {
                        lastPercent = percent;
                        progress.Report(percent);
                    }
                }
            }

            progress?.Report(100);
            return copied;
        }

        /// <summary>
        /// Copies the contents of the stream to a new <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="bufferSize">The size of the buffer used for copying. Defaults to 4096 bytes.</param>
        /// <returns>A new <see cref="MemoryStream"/> containing the copied data with position set to 0.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public Stream CopyToStream(int bufferSize = 4096)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            var destination = new MemoryStream();
            stream.CopyTo(destination, bufferSize);
            destination.Position = 0;
            return destination;
        }

        /// <summary>
        /// Reads all bytes from the stream and returns them as a byte array.
        /// </summary>
        /// <returns>A byte array containing all data from the stream.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public byte[] ToBytes()
        {
            if (stream is null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// Reads all content from the stream and converts it to a string using the default encoding.
        /// </summary>
        /// <returns>A string containing all text content from the stream.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public string ToStringData()
        {
            if (stream is null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: -1, leaveOpen: true);
            return reader.ReadToEnd();
        }

        /// <summary>
        /// Asynchronously copies the contents of the stream to a new <see cref="MemoryStream"/>.
        /// </summary>
        /// <param name="bufferSize">The size of the buffer used for copying. Defaults to 4096 bytes.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation, containing a new <see cref="MemoryStream"/> with position set to 0.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public async Task<Stream> CopyToStreamAsync(
            int bufferSize = 4096,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            var destination = new MemoryStream();
            await stream.CopyToAsync(destination, bufferSize, cancellationToken).ConfigureAwait(false);
            destination.Position = 0;
            return destination;
        }

        /// <summary>
        /// Asynchronously reads all bytes from the stream and returns them as a byte array.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation, containing a byte array with all data from the stream.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public async Task<byte[]> ToBytesAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms, 81920, cancellationToken).ConfigureAwait(false);
            return ms.ToArray();
        }

        /// <summary>
        /// Asynchronously reads all content from the stream and converts it to a string using UTF-8 encoding.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>A <see cref="Task{TResult}"/> that represents the asynchronous operation, containing a string with all text content from the stream.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stream"/> is <see langword="null"/>.</exception>
        public async Task<string> ToStringDataAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: -1, leaveOpen: true);
    #if NET7_0_OR_GREATER
            return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
    #else
            cancellationToken.ThrowIfCancellationRequested();
            return await reader.ReadToEndAsync().ConfigureAwait(false);
    #endif
        }
    }
}