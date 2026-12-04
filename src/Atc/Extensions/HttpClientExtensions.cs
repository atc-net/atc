// ReSharper disable once CheckNamespace
namespace System.Net.Http;

/// <summary>
/// Extensions for <see cref="HttpClient"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HttpClientExtensions
{
    /// <param name="httpClient">The client that makes the request.</param>
    extension(HttpClient httpClient)
    {
        /// <summary>
        /// Downloads a file and reports how far the download has got.
        /// </summary>
        /// <remarks>
        /// The body is written to <c>&lt;file&gt;.partial</c> first and renamed when complete, so a failed or cancelled
        /// download never leaves a half-written file under the real name. An existing file is replaced.
        /// </remarks>
        /// <param name="requestUri">The address of the file.</param>
        /// <param name="file">Where to save it; the folder is created if needed.</param>
        /// <param name="progress">Receives the percentage downloaded, from 0 to 100, when the server sends a length.</param>
        /// <param name="cancellationToken">Stops the download.</param>
        /// <returns>The number of bytes downloaded.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="httpClient"/>, <paramref name="requestUri"/> or <paramref name="file"/> is <see langword="null"/>.</exception>
        /// <exception cref="HttpRequestException">The server did not answer with a success status code.</exception>
        public async Task<long> DownloadToFileAsync(
            Uri requestUri,
            FileInfo file,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(httpClient);
            ArgumentNullException.ThrowIfNull(requestUri);
            ArgumentNullException.ThrowIfNull(file);

            using var response = await httpClient
                .GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            file.Directory?.Create();
            var partialPath = file.FullName + ".partial";
            long copied;

            try
            {
#if NET
                var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                await using (source.ConfigureAwait(false))
#else
                using (var source = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
#endif
                {
                    var destination = new FileStream(partialPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true);

#if NET
                    await using (destination.ConfigureAwait(false))
#else
                    using (destination)
#endif
                    {
                        copied = await source
                            .CopyToAsync(destination, response.Content.Headers.ContentLength, progress, cancellationToken: cancellationToken)
                            .ConfigureAwait(false);
                    }
                }

#if NET
                File.Move(partialPath, file.FullName, overwrite: true);
#else
                if (File.Exists(file.FullName))
                {
                    File.Delete(file.FullName);
                }

                File.Move(partialPath, file.FullName);
#endif
            }
            catch
            {
                if (File.Exists(partialPath))
                {
                    File.Delete(partialPath);
                }

                throw;
            }

            file.Refresh();
            return copied;
        }
    }
}