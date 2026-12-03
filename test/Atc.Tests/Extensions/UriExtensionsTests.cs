namespace Atc.Tests.Extensions;

public class UriExtensionsTests
{
    [Theory]
    [InlineData("https://example.com/items?page=2", "https://example.com/items")]
    [InlineData("https://example.com/items?sort=name&page=2", "https://example.com/items?sort=name")]
    [InlineData("https://example.com/items?page=2", "https://example.com/items?")]
    [InlineData("https://example.com/items?page=2#top", "https://example.com/items#top")]
    [InlineData("/items?page=2", "/items")]
    [InlineData("items?a=1&page=2", "items?a=1")]
    public void WithQueryString(
        string expected,
        string input)
    {
        // Arrange
        var uri = new Uri(input, UriKind.RelativeOrAbsolute);

        // Act
        var actual = uri.WithQueryString("page", "2");

        // Assert
        Assert.Equal(expected, actual.OriginalString);
        Assert.Equal(uri.IsAbsoluteUri, actual.IsAbsoluteUri);
    }

    [Fact]
    public void WithQueryString_EscapesAndSkipsNullValues()
    {
        // Arrange
        var uri = new Uri("https://example.com/search");

        // Act
        var actual = uri.WithQueryString(
        [
            new KeyValuePair<string, string?>("q", "a&b c"),
            new KeyValuePair<string, string?>("skipped", null),
            new KeyValuePair<string, string?>("lang", "da"),
        ]);

        // Assert
        Assert.Equal("https://example.com/search?q=a%26b%20c&lang=da", actual.OriginalString);
    }

    [Fact]
    public void WithQueryString_OnlyNullValues_ReturnsTheSameUri()
    {
        // Arrange
        var uri = new Uri("https://example.com/search");

        // Act
        var actual = uri.WithQueryString("q", null);

        // Assert
        Assert.Same(uri, actual);
    }

    [Fact]
    public void WithQueryString_EmptyName_Throws()
    {
        // Arrange
        var uri = new Uri("https://example.com/search");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => uri.WithQueryString(string.Empty, "x"));
    }
}