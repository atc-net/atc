// ReSharper disable once CheckNamespace
namespace System.Net.Http;

/// <summary>
/// Extension methods for <see cref="HttpResponseMessage"/> to simplify JSON deserialization.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class HttpResponseMessageExtensions
{
    /// <param name="httpResponseMessage">The HTTP response message.</param>
    extension(HttpResponseMessage httpResponseMessage)
    {
        /// <summary>
        /// Deserializes the HTTP response content to the specified type using JSON.
        /// </summary>
        /// <typeparam name="T">The type to deserialize the response content to.</typeparam>
        /// <param name="jsonSerializerOptions">Optional JSON serializer options. Uses default options if not specified.</param>
        /// <returns>A task representing the asynchronous operation, containing the deserialized object.</returns>
        /// <exception cref="SerializationException">Thrown when deserialization fails.</exception>
        public Task<T> DeserializeAsync<T>(
            JsonSerializerOptions? jsonSerializerOptions = null)
        {
            ArgumentNullException.ThrowIfNull(httpResponseMessage);

            return InvokeDeserializeAsync<T>(httpResponseMessage, jsonSerializerOptions);
        }
    }

    private static async Task<T> InvokeDeserializeAsync<T>(
        HttpResponseMessage httpResponseMessage,
        JsonSerializerOptions? jsonSerializerOptions = null)
    {
        jsonSerializerOptions ??= JsonSerializerOptionsFactory.Create();

        var content = await httpResponseMessage.Content
            .ReadAsStringAsync()
            .ConfigureAwait(false);

        try
        {
            return JsonSerializer.Deserialize<T>(content, jsonSerializerOptions)!;
        }
        catch (Exception ex)
        {
            throw new SerializationException(content, ex);
        }
    }
}