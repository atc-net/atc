#if NET
namespace Atc.Helpers;

/// <summary>
/// What to put in a self-signed certificate made by <see cref="X509CertificateHelper.CreateSelfSigned"/>.
/// </summary>
/// <remarks>
/// The defaults make a one-year TLS certificate with a 2048-bit RSA key, usable for both server and client
/// authentication.
/// </remarks>
public sealed class SelfSignedCertificateOptions
{
    /// <summary>
    /// The object identifier of the server authentication extended key usage (TLS server).
    /// </summary>
    public const string ServerAuthenticationOid = "1.3.6.1.5.5.7.3.1";

    /// <summary>
    /// The object identifier of the client authentication extended key usage (TLS client).
    /// </summary>
    public const string ClientAuthenticationOid = "1.3.6.1.5.5.7.3.2";

    /// <summary>
    /// Initializes a new instance of the <see cref="SelfSignedCertificateOptions"/> class.
    /// </summary>
    /// <param name="subjectName">The distinguished name of the subject, such as <c>CN=my-service</c>.</param>
    /// <exception cref="ArgumentException"><paramref name="subjectName"/> is <see langword="null"/>, empty or white space.</exception>
    public SelfSignedCertificateOptions(string subjectName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(subjectName);

        SubjectName = subjectName;
    }

    /// <summary>
    /// Gets the distinguished name of the subject, such as <c>CN=my-service</c>.
    /// </summary>
    public string SubjectName { get; }

    /// <summary>
    /// Gets the DNS names to put in the subject alternative name extension, such as <c>localhost</c>.
    /// </summary>
    public IList<string> DnsNames { get; } = [];

    /// <summary>
    /// Gets the IP addresses to put in the subject alternative name extension.
    /// </summary>
    public IList<IPAddress> IPAddresses { get; } = [];

    /// <summary>
    /// Gets or sets the kind of key pair; <see cref="CertificateKeyType.Rsa"/> by default.
    /// </summary>
    public CertificateKeyType KeyType { get; set; } = CertificateKeyType.Rsa;

    /// <summary>
    /// Gets or sets the key size in bits: 2048 or more for RSA (2048 by default); 256, 384 or 521 for ECDSA.
    /// </summary>
    public int KeySize { get; set; } = 2048;

    /// <summary>
    /// Gets or sets the hash algorithm of the signature; SHA-256 by default.
    /// </summary>
    public HashAlgorithmName HashAlgorithm { get; set; } = HashAlgorithmName.SHA256;

    /// <summary>
    /// Gets or sets what the key may be used for; digital signatures and key encipherment by default.
    /// </summary>
    /// <remarks>
    /// For an ECDSA key, key encipherment and data encipherment are left out of the certificate, because an EC key
    /// cannot encrypt and RFC 5480 does not allow them.
    /// </remarks>
    public X509KeyUsageFlags KeyUsages { get; set; } = X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment;

    /// <summary>
    /// Gets the object identifiers of the extended key usages; server and client authentication by default.
    /// Clear the list to leave the extension out.
    /// </summary>
    public IList<string> EnhancedKeyUsageOids { get; } = [ServerAuthenticationOid, ClientAuthenticationOid];

    /// <summary>
    /// Gets or sets when the certificate becomes valid; five minutes before it is made when <see langword="null"/>,
    /// to allow for clock differences.
    /// </summary>
    public DateTimeOffset? NotBefore { get; set; }

    /// <summary>
    /// Gets or sets how long the certificate is valid, counted from <see cref="NotBefore"/>; one year by default.
    /// </summary>
    public TimeSpan Validity { get; set; } = TimeSpan.FromDays(365);

    /// <summary>
    /// Gets or sets a value indicating whether the certificate is a certificate authority that may sign others.
    /// </summary>
    public bool IsCertificateAuthority { get; set; }
}
#endif