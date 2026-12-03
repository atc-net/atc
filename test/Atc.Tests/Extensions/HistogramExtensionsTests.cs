namespace Atc.Tests.Extensions;

public sealed class HistogramExtensionsTests : IDisposable
{
    private readonly Meter meter = new($"Atc.Tests.{Guid.NewGuid():N}");
    private readonly Histogram<double> histogram;
    private readonly MeterListener listener = new();
    private readonly List<double> values = [];

    public HistogramExtensionsTests()
    {
        histogram = meter.CreateHistogram<double>("operation.duration", unit: "s");
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (ReferenceEquals(instrument.Meter, meter))
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<double>((_, value, _, _) => values.Add(value));
        listener.Start();
    }

    public void Dispose()
    {
        listener.Dispose();
        meter.Dispose();
    }

    [Fact]
    public void MeasureDuration_WithTimeProvider_RecordsSeconds()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();

        // Act
        using (histogram.MeasureDuration(timeProvider))
        {
            timeProvider.Advance(TimeSpan.FromSeconds(2));
        }

        // Assert
        Assert.Equal([2d], values);
    }

    [Fact]
    public void MeasureDuration_WithoutTimeProvider_Records()
    {
        // Act
        histogram.MeasureDuration().Dispose();

        // Assert
        Assert.Single(values);
    }

    [Fact]
    public void MeasureDuration_InvalidArguments_Throw()
    {
        // Arrange
        Histogram<double>? none = null;
        TimeProvider? noClock = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none!.MeasureDuration(new FakeTimeProvider()));
        Assert.Throws<ArgumentNullException>(() => histogram.MeasureDuration(noClock!));
    }

    [Fact]
    public void MeasureDuration_WithTypedTags()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();
        ReadOnlySpan<KeyValuePair<string, object?>> tags = [new("operation", "import")];

        // Act
        histogram.MeasureDuration(timeProvider, tags).Dispose();
        histogram.MeasureDuration(tags).Dispose();

        // Assert
        Assert.Equal(2, values.Count);
    }
}