namespace Atc.Serialization.JsonConverters;

/// <summary>
/// JSON converter for a <see cref="string"/> property that holds a JSON document of its own, such as a stored
/// message payload: a JSON object or array is written as JSON rather than as an escaped string, and any other text
/// is written as a normal JSON string.
/// </summary>
/// <remarks>
/// <para>
/// Reading takes a JSON string as its text, and any other JSON value (object, array, number, boolean) as its raw
/// JSON text. An object or array therefore round-trips as the same JSON.
/// </para>
/// <para>
/// Only objects and arrays are written raw. A number or boolean that was read as text (<c>5</c> becomes
/// <c>"5"</c>) is written back as a JSON string, and a JSON string whose text is a valid object or array is written
/// back as that object or array. This is what lets a payload that was stored as an escaped string be written as
/// JSON.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// public sealed class Message
/// {
///     [JsonConverter(typeof(RawJsonStringJsonConverter))]
///     public string Payload { get; set; } = "{\"id\":1}";
/// }
///
/// // Serializes to {"Payload":{"id":1}} instead of {"Payload":"{\"id\":1}"}
/// </code>
/// </example>
public sealed class RawJsonStringJsonConverter : JsonConverter<string>
{
    /// <inheritdoc />
    public override string? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return reader.GetString();
        }

        using var document = JsonDocument.ParseValue(ref reader);
        return document.RootElement.GetRawText();
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer,
        string value,
        JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (value is not null && IsJsonObjectOrArray(value))
        {
            writer.WriteRawValue(value, skipInputValidation: true);
        }
        else
        {
            writer.WriteStringValue(value);
        }
    }

    private static bool IsJsonObjectOrArray(string value)
    {
        var trimmed = value.Trim();
        if (trimmed.Length < 2 ||
            !((trimmed[0] == '{' && trimmed[trimmed.Length - 1] == '}') ||
              (trimmed[0] == '[' && trimmed[trimmed.Length - 1] == ']')))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(trimmed);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}