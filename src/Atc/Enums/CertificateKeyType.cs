#if NET
// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// The kind of key pair for a certificate made by <see cref="Atc.Helpers.X509CertificateHelper"/>.
/// </summary>
public enum CertificateKeyType
{
    /// <summary>
    /// An RSA key; the key size is in bits, 2048 or more.
    /// </summary>
    Rsa,

    /// <summary>
    /// An elliptic-curve (ECDSA) key; the key size picks the NIST curve: 256, 384 or 521.
    /// </summary>
    Ecdsa,
}
#endif