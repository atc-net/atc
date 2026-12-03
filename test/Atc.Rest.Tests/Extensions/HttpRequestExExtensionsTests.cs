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

    private static HttpRequest CreateRequest()
    {
        var context = new DefaultHttpContext();
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(Body));
        return context.Request;
    }
}