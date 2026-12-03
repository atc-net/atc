namespace Atc.Tests.Helpers;

public sealed class X509CertificateHelperTests
{
    [Fact]
    public void CreateSelfSigned_Defaults_MakesAOneYearTlsCertificate()
    {
        // Arrange
        var now = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var options = new SelfSignedCertificateOptions("CN=my-service");
        options.DnsNames.Add("localhost");
        options.IPAddresses.Add(IPAddress.Loopback);

        // Act
        using var certificate = X509CertificateHelper.CreateSelfSigned(options, new FakeTimeProvider(now));

        // Assert
        Assert.Equal("CN=my-service", certificate.Subject);
        Assert.Equal(certificate.Subject, certificate.Issuer);
        Assert.True(certificate.HasPrivateKey);
        Assert.NotNull(certificate.GetRSAPrivateKey());
        Assert.Equal(now.AddMinutes(-5).UtcDateTime, certificate.NotBefore.ToUniversalTime());
        Assert.Equal(now.AddMinutes(-5).AddDays(365).UtcDateTime, certificate.NotAfter.ToUniversalTime());

        var basicConstraints = certificate.Extensions.OfType<X509BasicConstraintsExtension>().Single();
        Assert.False(basicConstraints.CertificateAuthority);
        var keyUsage = certificate.Extensions.OfType<X509KeyUsageExtension>().Single();
        Assert.Equal(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, keyUsage.KeyUsages);
        var enhancedKeyUsage = certificate.Extensions.OfType<X509EnhancedKeyUsageExtension>().Single();
        Assert.Equal(
            [SelfSignedCertificateOptions.ServerAuthenticationOid, SelfSignedCertificateOptions.ClientAuthenticationOid],
            enhancedKeyUsage.EnhancedKeyUsages.Cast<Oid>().Select(x => x.Value!).ToArray(),
            StringComparer.Ordinal);
        var san = certificate.Extensions.OfType<X509SubjectAlternativeNameExtension>().Single();
        Assert.Equal(["localhost"], san.EnumerateDnsNames().ToArray(), StringComparer.Ordinal);
        Assert.Equal([IPAddress.Loopback], san.EnumerateIPAddresses().ToArray());
        var subjectKeyIdentifier = certificate.Extensions.OfType<X509SubjectKeyIdentifierExtension>().Single();
        var authorityKeyIdentifier = certificate.Extensions.OfType<X509AuthorityKeyIdentifierExtension>().Single();
        Assert.Equal(subjectKeyIdentifier.SubjectKeyIdentifierBytes.ToArray(), authorityKeyIdentifier.KeyIdentifier!.Value.ToArray());
    }

    [Fact]
    public void CreateSelfSigned_EcdsaAuthority_WithoutEnhancedKeyUsage()
    {
        // Arrange
        var notBefore = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var options = new SelfSignedCertificateOptions("CN=Test CA")
        {
            KeyType = CertificateKeyType.Ecdsa,
            KeySize = 384,
            HashAlgorithm = HashAlgorithmName.SHA384,
            KeyUsages = X509KeyUsageFlags.DigitalSignature,
            NotBefore = notBefore,
            Validity = TimeSpan.FromDays(30),
            IsCertificateAuthority = true,
        };
        options.EnhancedKeyUsageOids.Clear();

        // Act
        using var certificate = X509CertificateHelper.CreateSelfSigned(options);

        // Assert
        using var key = certificate.GetECDsaPrivateKey();
        Assert.NotNull(key);
        Assert.Equal(384, key.KeySize);
        Assert.Equal(notBefore.UtcDateTime, certificate.NotBefore.ToUniversalTime());
        Assert.Equal(notBefore.AddDays(30).UtcDateTime, certificate.NotAfter.ToUniversalTime());
        Assert.True(certificate.Extensions.OfType<X509BasicConstraintsExtension>().Single().CertificateAuthority);
        Assert.Equal(
            X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign,
            certificate.Extensions.OfType<X509KeyUsageExtension>().Single().KeyUsages);
        Assert.Empty(certificate.Extensions.OfType<X509EnhancedKeyUsageExtension>());
        Assert.Empty(certificate.Extensions.OfType<X509SubjectAlternativeNameExtension>());
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Arrange
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new SelfSignedCertificateOptions(" "));
        Assert.Throws<ArgumentNullException>(() => X509CertificateHelper.CreateSelfSigned(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=x") { KeySize = 1024 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=x") { KeyType = CertificateKeyType.Ecdsa, KeySize = 2048 }));
        Assert.Throws<ArgumentOutOfRangeException>(() => X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=x") { Validity = TimeSpan.Zero }));
    }

    [Fact]
    public void CreateSelfSigned_Ecdsa_LeavesOutKeyEncipherment()
    {
        // Arrange
        var options = new SelfSignedCertificateOptions("CN=ec")
        {
            KeyType = CertificateKeyType.Ecdsa,
            KeySize = 256,
            KeyUsages = X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment | X509KeyUsageFlags.DataEncipherment,
        };

        // Act
        using var certificate = X509CertificateHelper.CreateSelfSigned(options);

        // Assert
        var keyUsage = Assert.Single(certificate.Extensions.OfType<X509KeyUsageExtension>());
        Assert.Equal(X509KeyUsageFlags.DigitalSignature, keyUsage.KeyUsages);
    }

    [Fact]
    public void CreateSelfSigned_Rsa_KeepsKeyEncipherment()
    {
        // Arrange
        var options = new SelfSignedCertificateOptions("CN=rsa");

        // Act
        using var certificate = X509CertificateHelper.CreateSelfSigned(options);

        // Assert
        var keyUsage = Assert.Single(certificate.Extensions.OfType<X509KeyUsageExtension>());
        Assert.Equal(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, keyUsage.KeyUsages);
    }
}