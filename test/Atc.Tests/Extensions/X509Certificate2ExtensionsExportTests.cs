namespace Atc.Tests.Extensions;

public sealed class X509Certificate2ExtensionsExportTests : IDisposable
{
    private readonly DirectoryInfo folder = new(Path.Combine(Path.GetTempPath(), $"atc-cert-{Guid.NewGuid():N}"));

    public void Dispose()
    {
        folder.Refresh();

        if (folder.Exists)
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public void ExportPrivateKeyPem_RoundTripsWithTheCertificatePem()
    {
        // Arrange
        using var certificate = X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=pem"));

        // Act
        var keyPem = certificate.ExportPrivateKeyPem();
        using var loaded = X509Certificate2.CreateFromPem(certificate.ExportCertificatePem(), keyPem);

        // Assert
        Assert.StartsWith("-----BEGIN PRIVATE KEY-----", keyPem, StringComparison.Ordinal);
        Assert.True(loaded.HasPrivateKey);
        Assert.Equal(certificate.Thumbprint, loaded.Thumbprint);
    }

    [Fact]
    public void ExportPrivateKeyPem_WithoutPrivateKey_Throws()
    {
        // Arrange
        using var certificate = X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=public"));
        using var publicOnly = X509CertificateLoader.LoadCertificate(certificate.Export(X509ContentType.Cert));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => publicOnly.ExportPrivateKeyPem());
    }

    [Fact]
    public async Task ExportToFilesAsync_WritesTheRequestedFiles()
    {
        // Arrange
        using var certificate = X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=files"));

        // Act
        var files = await certificate.ExportToFilesAsync(
            folder,
            "my-service",
            CertificateExportFormats.Der | CertificateExportFormats.Pem | CertificateExportFormats.PrivateKeyPem | CertificateExportFormats.Pfx,
            "secret",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(["my-service.cer", "my-service.pem", "my-service.key", "my-service.pfx"], files.Select(x => x.Name).ToArray(), StringComparer.Ordinal);
        Assert.All(files, x => Assert.True(x.Exists));
        using var fromDer = X509CertificateLoader.LoadCertificateFromFile(files[0].FullName);
        using var fromPfx = X509CertificateLoader.LoadPkcs12FromFile(files[3].FullName, "secret");
        Assert.Equal(certificate.Thumbprint, fromDer.Thumbprint);
        Assert.True(fromPfx.HasPrivateKey);
    }

    [Fact]
    public async Task ExportToFilesAsync_InvalidArguments_Throw()
    {
        // Arrange
        using var certificate = X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=x"));
        using var publicOnly = X509CertificateLoader.LoadCertificate(certificate.Export(X509ContentType.Cert));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => certificate.ExportToFilesAsync(folder, "a\0b", CertificateExportFormats.Pem, cancellationToken: CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => publicOnly.ExportToFilesAsync(folder, "a", CertificateExportFormats.Pfx, cancellationToken: CancellationToken.None));
    }

    [Fact]
    public void ExportToFilesAsync_NullDirectory_ReturnsAFaultedTask()
    {
        // Arrange
        var certificate = X509CertificateHelper.CreateSelfSigned(new SelfSignedCertificateOptions("CN=x"));
        DirectoryInfo directory = null!;
        var fileName = "a";
        var formats = CertificateExportFormats.Pem;
        string? pfxPassword = null;
        var cancellationToken = CancellationToken.None;

        try
        {
            // Act
            var task = certificate.ExportToFilesAsync(directory, fileName, formats, pfxPassword, cancellationToken);

            // Assert
            Assert.True(task.IsFaulted);
            Assert.IsType<ArgumentNullException>(task.Exception!.InnerException);
        }
        finally
        {
            certificate.Dispose();
        }
    }
}