namespace Atc.Rest.Tests.Extensions;

public class HttpRequestExExtensionsTests
{
    private const string Body = "{\"name\":\"Hello\"}";

    [Fact]
    public async Task GetRawBodyStringAsync_ReadsTheBodyAndRewinds()
    {
        // Arrange
        var request = CreateRequest();

        // Act
        var actual = await request.GetRawBodyStringAsync();

        // Assert
        Assert.Equal(Body, actual);
        Assert.Equal(0, request.Body.Position);
    }

    [Fact]
    public async Task GetRawBodyStringAsync_BodyAlreadyRead_ReadsTheWholeBody()
    {
        // Arrange: model binding has buffered the body and read it to the end
        var request = CreateRequest();
        request.EnableBuffering();

        using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
        {
            await reader.ReadToEndAsync();
        }

        // Act
        var actual = await request.GetRawBodyStringAsync();

        // Assert
        Assert.Equal(Body, actual);
    }

    [Fact]
    public async Task GetRawBodyBytesAsync_BodyAlreadyRead_ReadsTheWholeBodyAndRewinds()
    {
        // Arrange
        var request = CreateRequest();
        request.EnableBuffering();
        request.Body.Seek(0, SeekOrigin.End);

        // Act
        var actual = await request.GetRawBodyBytesAsync();

        // Assert
        Assert.Equal(Encoding.UTF8.GetBytes(Body), actual);
        Assert.Equal(0, request.Body.Position);
    }

    [Fact]
    public async Task GetRawBodyStringAsync_UnbufferedBodyNotYetRead_ReadsItAndRewinds()
    {
        // Arrange: a server body that can only be read once
        var context = new DefaultHttpContext();
        var bytes = Encoding.UTF8.GetBytes(Body);
        context.Request.Body = new ReadOnceStream(bytes);
        context.Request.ContentLength = bytes.Length;

        // Act
        var actual = await context.Request.GetRawBodyStringAsync();

        // Assert
        Assert.Equal(Body, actual);
        Assert.True(context.Request.Body.CanSeek);
        Assert.Equal(0, context.Request.Body.Position);
    }

    [Fact]
    public async Task GetRawBodyBytesAsync_UnbufferedBodyAlreadyRead_Throws()
    {
        // Arrange: model binding read the body before buffering was turned on
        var context = new DefaultHttpContext();
        var bytes = Encoding.UTF8.GetBytes(Body);
        context.Request.Body = new ReadOnceStream(bytes);
        context.Request.ContentLength = bytes.Length;
        await context.Request.Body.CopyToAsync(Stream.Null, TestContext.Current.CancellationToken);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => context.Request.GetRawBodyBytesAsync());
    }

    private static HttpRequest CreateRequest()
    {
        var context = new DefaultHttpContext();
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(Body));
        return context.Request;
    }

    private sealed class ReadOnceStream(byte[] bytes) : Stream
    {
        private readonly MemoryStream inner = new(bytes, writable: false);

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
            // Nothing to flush.
        }

        public override int Read(
            byte[] buffer,
            int offset,
            int count)
            => inner.Read(buffer, offset, count);

        public override long Seek(
            long offset,
            SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}