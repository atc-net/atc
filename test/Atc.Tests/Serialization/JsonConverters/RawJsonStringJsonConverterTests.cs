namespace Atc.Tests.Serialization.JsonConverters;

public sealed class RawJsonStringJsonConverterTests
{
    [Theory]
    [InlineData("{\"Payload\":{\"id\":1}}", "{\"id\":1}")]
    [InlineData("{\"Payload\":[1,2]}", "[1,2]")]
    [InlineData("{\"Payload\":\"hello\"}", "hello")]
    [InlineData("{\"Payload\":\"123\"}", "123")]
    [InlineData("{\"Payload\":\"{not json}\"}", "{not json}")]
    [InlineData("{\"Payload\":null}", null)]
    public void Write(
        string expected,
        string? payload)
    {
        // Act
        var actual = JsonSerializer.Serialize(new Message { Payload = payload });

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("{\"Payload\":{\"id\":1}}", "{\"id\":1}")]
    [InlineData("{\"Payload\":[1, 2]}", "[1, 2]")]
    [InlineData("{\"Payload\":\"hello\"}", "hello")]
    [InlineData("{\"Payload\":42}", "42")]
    [InlineData("{\"Payload\":true}", "true")]
    [InlineData("{\"Payload\":null}", null)]
    public void Read(
        string json,
        string? expected)
    {
        // Act
        var actual = JsonSerializer.Deserialize<Message>(json)!;

        // Assert
        Assert.Equal(expected, actual.Payload);
    }

    [Fact]
    public void RoundTrip_KeepsTheEmbeddedJson()
    {
        // Arrange
        var message = new Message { Payload = "{\"a\":[1,{\"b\":null}]}" };

        // Act
        var actual = JsonSerializer.Deserialize<Message>(JsonSerializer.Serialize(message))!;

        // Assert
        Assert.Equal(message.Payload, actual.Payload);
    }

    private sealed class Message
    {
        [JsonConverter(typeof(RawJsonStringJsonConverter))]
        public string? Payload { get; set; }
    }
}