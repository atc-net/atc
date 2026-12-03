#if NET
// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// The files to write when exporting a certificate; combine values to write several.
/// </summary>
[Flags]
public enum CertificateExportFormats
{
    /// <summary>
    /// No files.
    /// </summary>
    None = 0,

    /// <summary>
    /// The certificate in binary DER form, as <c>&lt;name&gt;.cer</c>.
    /// </summary>
    Der = 1,

    /// <summary>
    /// The certificate as PEM text, as <c>&lt;name&gt;.pem</c>.
    /// </summary>
    Pem = 2,

    /// <summary>
    /// The private key as unencrypted PKCS#8 PEM text, as <c>&lt;name&gt;.key</c>; keep this file secret.
    /// </summary>
    PrivateKeyPem = 4,

    /// <summary>
    /// The certificate with its private key as a PKCS#12 file, as <c>&lt;name&gt;.pfx</c>, protected by the password given.
    /// </summary>
    Pfx = 8,
}
#endif