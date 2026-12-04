namespace Atc.Tests.Extensions;

public sealed class HttpClientExtensionsTests : IDisposable
{
    private readonly DirectoryInfo folder = new(Path.Combine(Path.GetTempPath(), $"atc-download-{Guid.NewGuid():N}"));

    public void Dispose()
    {
        folder.Refresh();

        if (folder.Exists)
        {
            folder.Delete(recursive: true);
        }
    }

    [Fact]
    public async Task DownloadToFileAsync_SavesTheBody_AndReportsProgress()
    {
        // Arrange
        var body = Enumerable.Range(0, 5000).Select(x => (byte)x).ToArray();
        using var handler = new StubHandler(HttpStatusCode.OK, body);
        using var httpClient = new HttpClient(handler);
        var file = new FileInfo(Path.Combine(folder.FullName, "sub", "data.bin"));
        var reports = new List<double>();

        // Act
        var bytes = await httpClient.DownloadToFileAsync(
            new Uri("https://example.test/data.bin"),
            file,
            new SynchronousProgress(reports.Add),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(5000, bytes);
        Assert.True(file.Exists);
        Assert.Equal(body, await File.ReadAllBytesAsync(file.FullName, TestContext.Current.CancellationToken));
        Assert.Equal(100d, reports[^1]);
        Assert.False(File.Exists(file.FullName + ".partial"));
    }

    [Fact]
    public async Task DownloadToFileAsync_ErrorStatus_ThrowsAndLeavesNoFile()
    {
        // Arrange
        using var handler = new StubHandler(HttpStatusCode.NotFound, []);
        using var httpClient = new HttpClient(handler);
        var file = new FileInfo(Path.Combine(folder.FullName, "missing.bin"));

        // Act
        await Assert.ThrowsAsync<HttpRequestException>(
            () => httpClient.DownloadToFileAsync(new Uri("https://example.test/missing.bin"), file, cancellationToken: TestContext.Current.CancellationToken));

        // Assert
        Assert.False(File.Exists(file.FullName));
        Assert.False(File.Exists(file.FullName + ".partial"));
    }

    [Fact]
    public async Task DownloadToFileAsync_InvalidArguments_Throw()
    {
        // Arrange
        using var handler = new StubHandler(HttpStatusCode.OK, []);
        using var httpClient = new HttpClient(handler);
        HttpClient? none = null;
        var uri = new Uri("https://example.test/x");
        var file = new FileInfo(Path.Combine(folder.FullName, "x.bin"));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => none!.DownloadToFileAsync(uri, file, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => httpClient.DownloadToFileAsync(null!, file, null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => httpClient.DownloadToFileAsync(uri, null!, null, CancellationToken.None));
    }

    private sealed class StubHandler(
        HttpStatusCode statusCode,
        byte[] body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(statusCode) { Content = new ByteArrayContent(body) });
    }

    private sealed class SynchronousProgress(Action<double> report) : IProgress<double>
    {
        public void Report(double value)
            => report(value);
    }

    [Fact]
    public void DownloadToFileAsync_NullUri_ReturnsAFaultedTask()
    {
        // Arrange
        var handler = new StubHandler(HttpStatusCode.OK, []);
        var httpClient = new HttpClient(handler, disposeHandler: false);
        Uri requestUri = null!;
        var file = new FileInfo(Path.Combine(folder.FullName, "x.bin"));
        IProgress<double>? progress = null;
        var cancellationToken = CancellationToken.None;

        try
        {
            // Act
            var task = httpClient.DownloadToFileAsync(requestUri, file, progress, cancellationToken);

            // Assert
            Assert.True(task.IsFaulted);
            Assert.IsType<ArgumentNullException>(task.Exception!.InnerException);
        }
        finally
        {
            httpClient.Dispose();
            handler.Dispose();
        }
    }
}