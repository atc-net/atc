#if NET
namespace Atc.Diagnostics;

/// <summary>
/// Measures how long an operation takes and records it in a <see cref="Histogram{T}"/>, in seconds, when disposed.
/// Create one with <c>histogram.MeasureDuration()</c> in a <see langword="using"/> statement.
/// </summary>
/// <remarks>
/// Tags can be added while the operation runs, for example the outcome once it is known. The duration is recorded
/// once, however often the scope is disposed. Durations are recorded in seconds, as OpenTelemetry recommends; create
/// the histogram with the unit <c>"s"</c>.
/// </remarks>
public sealed class DurationScope : IDisposable
{
    /// <summary>
    /// The tag name that <see cref="SetError(Exception)"/> sets, from the OpenTelemetry semantic conventions.
    /// </summary>
    public const string ErrorTypeTagName = "error.type";

    private readonly Histogram<double> histogram;
    private readonly TimeProvider timeProvider;
    private readonly long startTimestamp;
    private readonly List<KeyValuePair<string, object?>> tags;
    private int disposed;

    internal DurationScope(
        Histogram<double> histogram,
        TimeProvider timeProvider,
        ReadOnlySpan<KeyValuePair<string, object?>> tags)
    {
        this.histogram = histogram;
        this.timeProvider = timeProvider;
        this.tags = new List<KeyValuePair<string, object?>>(tags.Length + 2);
        foreach (var tag in tags)
        {
            SetTag(tag.Key, tag.Value);
        }

        startTimestamp = timeProvider.GetTimestamp();
    }

    /// <summary>
    /// Gets the time since the scope was created.
    /// </summary>
    public TimeSpan Elapsed
        => timeProvider.GetElapsedTime(startTimestamp);

    /// <summary>
    /// Gets a value indicating whether the duration has been recorded.
    /// </summary>
    public bool IsRecorded
        => Volatile.Read(ref disposed) != 0;

    /// <summary>
    /// Adds a tag to the measurement, or replaces the value of a tag with the same name.
    /// </summary>
    /// <param name="name">The tag name, such as <c>"outcome"</c>.</param>
    /// <param name="value">The tag value.</param>
    /// <returns>This scope, so calls can be chained.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/> or empty.</exception>
    public DurationScope SetTag(
        string name,
        object? value)
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        var index = tags.FindIndex(x => string.Equals(x.Key, name, StringComparison.Ordinal));
        var tag = new KeyValuePair<string, object?>(name, value);

        if (index >= 0)
        {
            tags[index] = tag;
        }
        else
        {
            tags.Add(tag);
        }

        return this;
    }

    /// <summary>
    /// Marks the measurement as failed by setting the <c>error.type</c> tag to the exception's full type name.
    /// </summary>
    /// <param name="exception">The exception that ended the operation.</param>
    /// <returns>This scope, so calls can be chained.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="exception"/> is <see langword="null"/>.</exception>
    public DurationScope SetError(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return SetError(exception.GetType().FullName ?? exception.GetType().Name);
    }

    /// <summary>
    /// Marks the measurement as failed by setting the <c>error.type</c> tag, for example to an error code or
    /// <c>"timeout"</c> when the failure is not an exception.
    /// </summary>
    /// <param name="errorType">A short, low-cardinality description of the error.</param>
    /// <returns>This scope, so calls can be chained.</returns>
    /// <exception cref="ArgumentException"><paramref name="errorType"/> is <see langword="null"/> or empty.</exception>
    public DurationScope SetError(string errorType)
    {
        ArgumentException.ThrowIfNullOrEmpty(errorType);

        return SetTag(ErrorTypeTagName, errorType);
    }

    /// <summary>
    /// Records the elapsed time in seconds with the tags, the first time it is called.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0)
        {
            return;
        }

        var tagList = default(TagList);

        foreach (var tag in tags)
        {
            tagList.Add(tag);
        }

        histogram.Record(Elapsed.TotalSeconds, tagList);
    }
}
#endif