// ReSharper disable CheckNamespace
namespace System.Security.Cryptography.X509Certificates;

/// <summary>
/// Provides extension methods for the X509Certificate2 class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class X509Certificate2Extensions
{
    /// <param name="certificate">The X509Certificate2 object.</param>
    extension(X509Certificate2 certificate)
    {
#if NET
        /// <summary>
        /// Exports the private key of the certificate as unencrypted PKCS#8 PEM text
        /// (<c>-----BEGIN PRIVATE KEY-----</c>), to go with <c>ExportCertificatePem()</c>.
        /// </summary>
        /// <returns>The private key as PEM text.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="certificate"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException">The certificate has no RSA or ECDSA private key.</exception>
        /// <exception cref="CryptographicException">The key cannot be exported.</exception>
        public string ExportPrivateKeyPem()
        {
            ArgumentNullException.ThrowIfNull(certificate);

            using AsymmetricAlgorithm key = (AsymmetricAlgorithm?)certificate.GetRSAPrivateKey()
                ?? certificate.GetECDsaPrivateKey()
                ?? throw new InvalidOperationException("The certificate has no RSA or ECDSA private key.");
            return key.ExportPkcs8PrivateKeyPem();
        }

        /// <summary>
        /// Writes the certificate, and optionally its private key, to files in a folder, named
        /// <paramref name="fileName"/> plus the extension of each format (<c>.cer</c>, <c>.pem</c>, <c>.key</c>,
        /// <c>.pfx</c>). Existing files are replaced.
        /// </summary>
        /// <param name="directory">The folder to write to; created if needed.</param>
        /// <param name="fileName">The file name without extension, such as <c>my-service</c>.</param>
        /// <param name="formats">Which files to write.</param>
        /// <param name="pfxPassword">The password of the <c>.pfx</c> file; none when <see langword="null"/>.</param>
        /// <param name="cancellationToken">Stops the writing.</param>
        /// <returns>The files written, in the order of <see cref="CertificateExportFormats"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="certificate"/> or <paramref name="directory"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="fileName"/> is empty or holds characters a file name cannot have.</exception>
        /// <exception cref="InvalidOperationException">A private-key format is asked for and the certificate has no private key.</exception>
        public async Task<IReadOnlyList<FileInfo>> ExportToFilesAsync(
            DirectoryInfo directory,
            string fileName,
            CertificateExportFormats formats,
            string? pfxPassword = null,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(certificate);
            ArgumentNullException.ThrowIfNull(directory);
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                throw new ArgumentException("The file name holds characters a file name cannot have.", nameof(fileName));
            }

            if ((formats & (CertificateExportFormats.PrivateKeyPem | CertificateExportFormats.Pfx)) != CertificateExportFormats.None &&
                !certificate.HasPrivateKey)
            {
                throw new InvalidOperationException("The certificate has no private key to export.");
            }

            directory.Create();
            var files = new List<FileInfo>();
            if (formats.HasFlag(CertificateExportFormats.Der))
            {
                files.Add(await WriteAsync(directory, fileName + ".cer", certificate.Export(X509ContentType.Cert), cancellationToken).ConfigureAwait(false));
            }

            if (formats.HasFlag(CertificateExportFormats.Pem))
            {
                files.Add(await WriteAsync(directory, fileName + ".pem", Encoding.ASCII.GetBytes(certificate.ExportCertificatePem()), cancellationToken).ConfigureAwait(false));
            }

            if (formats.HasFlag(CertificateExportFormats.PrivateKeyPem))
            {
                files.Add(await WriteAsync(directory, fileName + ".key", Encoding.ASCII.GetBytes(certificate.ExportPrivateKeyPem()), cancellationToken).ConfigureAwait(false));
            }

            if (formats.HasFlag(CertificateExportFormats.Pfx))
            {
                files.Add(await WriteAsync(directory, fileName + ".pfx", certificate.Export(X509ContentType.Pfx, pfxPassword), cancellationToken).ConfigureAwait(false));
            }

            return files;
        }
#endif

        /// <summary>
        /// Gets the name identifier of the certificate. This can be the FriendlyName, or a substring of the SubjectName.
        /// </summary>
        /// <returns>
        /// The FriendlyName of the certificate if not null or empty; otherwise, a substring of the SubjectName starting
        /// from "CN=" if it exists, or the full SubjectName if "CN=" is not found.
        /// </returns>
        public string GetNameIdentifier()
        {
            if (certificate is null)
            {
                throw new ArgumentNullException(nameof(certificate));
            }

            if (!string.IsNullOrEmpty(certificate.FriendlyName))
            {
                return certificate.FriendlyName;
            }

            if (certificate.SubjectName is null ||
                string.IsNullOrEmpty(certificate.SubjectName.Name))
            {
                return string.Empty;
            }

            const string searchText = "CN=";
            var index = certificate.SubjectName.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase);
            return index == -1
                ? certificate.SubjectName.Name
                : certificate.SubjectName.Name[(index + searchText.Length)..];
        }

        /// <summary>
        /// Checks if the certificate is valid. A certificate is considered valid if it is not archived,
        /// the current date is within the certificate's validity period, and it has a non-empty name identifier.
        /// </summary>
        /// <returns>
        /// True if the certificate is valid; otherwise, false.
        /// </returns>
        public bool IsValid()
        {
            if (certificate is null)
            {
                throw new ArgumentNullException(nameof(certificate));
            }

            return !certificate.Archived &&
                   DateTime.Now < certificate.NotAfter &&
                   DateTime.Now > certificate.NotBefore &&
                   !string.IsNullOrEmpty(certificate.GetNameIdentifier());
        }
    }
#if NET

    private static async Task<FileInfo> WriteAsync(
        DirectoryInfo directory,
        string name,
        byte[] bytes,
        CancellationToken cancellationToken)
    {
        var file = new FileInfo(Path.Combine(directory.FullName, name));
        await File.WriteAllBytesAsync(file.FullName, bytes, cancellationToken).ConfigureAwait(false);
        file.Refresh();
        return file;
    }
#endif
}