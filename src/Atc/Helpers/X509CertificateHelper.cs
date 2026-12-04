#if NET
namespace Atc.Helpers;

/// <summary>
/// Creates X.509 certificates, such as a self-signed certificate for local TLS or for client authentication between
/// services in a test environment.
/// </summary>
public static class X509CertificateHelper
{
    /// <summary>
    /// Creates a self-signed certificate with a new key pair.
    /// </summary>
    /// <remarks>
    /// The certificate carries basic constraints, key usage, extended key usage (unless the list is empty), subject
    /// alternative names (when any are given), and subject and authority key identifiers. Export it with
    /// <c>ExportCertificatePem()</c>, <c>ExportPrivateKeyPem()</c> or <c>ExportToFilesAsync(...)</c>.
    /// </remarks>
    /// <param name="options">What to put in the certificate.</param>
    /// <param name="timeProvider">The clock for the default start of validity; <see cref="TimeProvider.System"/> when <see langword="null"/>.</param>
    /// <returns>The certificate, with its private key.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The key size does not suit the key type, or the validity is not positive.</exception>
    public static X509Certificate2 CreateSelfSigned(
        SelfSignedCertificateOptions options,
        TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.Validity <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.Validity, "The validity must be positive.");
        }

        var notBefore = options.NotBefore ?? (timeProvider ?? TimeProvider.System).GetUtcNow().AddMinutes(-5);
        var subject = new X500DistinguishedName(options.SubjectName);

        return options.KeyType switch
        {
            CertificateKeyType.Rsa => CreateWithRsa(options, subject, notBefore),
            CertificateKeyType.Ecdsa => CreateWithEcdsa(options, subject, notBefore),
            _ => throw new ArgumentOutOfRangeException(nameof(options), options.KeyType, "Unknown key type."),
        };
    }

    private static X509Certificate2 CreateWithRsa(
        SelfSignedCertificateOptions options,
        X500DistinguishedName subject,
        DateTimeOffset notBefore)
    {
        if (options.KeySize < 2048)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.KeySize, "RSA keys must be 2048 bits or more.");
        }

        using var key = RSA.Create(options.KeySize);
        var request = new CertificateRequest(subject, key, options.HashAlgorithm, RSASignaturePadding.Pkcs1);
        AddExtensions(request, options);
        return request.CreateSelfSigned(notBefore, notBefore + options.Validity);
    }

    private static X509Certificate2 CreateWithEcdsa(
        SelfSignedCertificateOptions options,
        X500DistinguishedName subject,
        DateTimeOffset notBefore)
    {
        var curve = options.KeySize switch
        {
            256 => ECCurve.NamedCurves.nistP256,
            384 => ECCurve.NamedCurves.nistP384,
            521 => ECCurve.NamedCurves.nistP521,
            _ => throw new ArgumentOutOfRangeException(nameof(options), options.KeySize, "ECDSA keys must be 256, 384 or 521 bits."),
        };

        using var key = ECDsa.Create(curve);
        var request = new CertificateRequest(subject, key, options.HashAlgorithm);
        AddExtensions(request, options);
        return request.CreateSelfSigned(notBefore, notBefore + options.Validity);
    }

    private static void AddExtensions(
        CertificateRequest request,
        SelfSignedCertificateOptions options)
    {
        request.CertificateExtensions.Add(
            new X509BasicConstraintsExtension(
                options.IsCertificateAuthority,
                hasPathLengthConstraint: false,
                pathLengthConstraint: 0,
                critical: true));

        var keyUsages = options.IsCertificateAuthority
            ? options.KeyUsages | X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign
            : options.KeyUsages;

        if (options.KeyType == CertificateKeyType.Ecdsa)
        {
            // An EC key cannot encrypt, so RFC 5480 does not allow these usages; strict validators reject them.
            keyUsages &= ~(X509KeyUsageFlags.KeyEncipherment | X509KeyUsageFlags.DataEncipherment);
        }

        request.CertificateExtensions.Add(new X509KeyUsageExtension(keyUsages, critical: true));

        if (options.EnhancedKeyUsageOids.Count > 0)
        {
            var oids = new OidCollection();

            foreach (var oid in options.EnhancedKeyUsageOids)
            {
                oids.Add(new Oid(oid));
            }

            request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(oids, critical: false));
        }

        if (options.DnsNames.Count > 0 || options.IPAddresses.Count > 0)
        {
            var san = new SubjectAlternativeNameBuilder();

            foreach (var dnsName in options.DnsNames)
            {
                san.AddDnsName(dnsName);
            }

            foreach (var address in options.IPAddresses)
            {
                san.AddIpAddress(address);
            }

            request.CertificateExtensions.Add(san.Build());
        }

        var subjectKeyIdentifier = new X509SubjectKeyIdentifierExtension(request.PublicKey, critical: false);
        request.CertificateExtensions.Add(subjectKeyIdentifier);
        request.CertificateExtensions.Add(X509AuthorityKeyIdentifierExtension.CreateFromSubjectKeyIdentifier(subjectKeyIdentifier));
    }
}
#endif