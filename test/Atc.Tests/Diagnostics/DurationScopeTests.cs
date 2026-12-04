namespace Atc.Tests.Diagnostics;

public sealed class DurationScopeTests : IDisposable
{
    private readonly Meter meter = new($"Atc.Tests.{Guid.NewGuid():N}");
    private readonly Histogram<double> histogram;
    private readonly MeterListener listener = new();
    private readonly List<(double Value, Dictionary<string, object?> Tags)> measurements = [];

    public DurationScopeTests()
    {
        histogram = meter.CreateHistogram<double>("operation.duration", unit: "s");
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (ReferenceEquals(instrument.Meter, meter))
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<double>(
            (_, value, tags, _) =>
            {
                var dictionary = new Dictionary<string, object?>(StringComparer.Ordinal);

                foreach (var tag in tags)
                {
                    dictionary[tag.Key] = tag.Value;
                }

                measurements.Add((value, dictionary));
            });
        listener.Start();
    }

    public void Dispose()
    {
        listener.Dispose();
        meter.Dispose();
    }

    [Fact]
    public void MeasureDuration_RecordsTheElapsedSecondsWithTheTags()
    {
        // Arrange
        var timeProvider = new FakeTimeProvider();

        // Act
        using (var scope = histogram.MeasureDuration(timeProvider, new KeyValuePair<string, object?>("operation", "import")))
        {
            timeProvider.Advance(TimeSpan.FromMilliseconds(1500));
            scope.SetTag("outcome", "ok");
            Assert.Equal(TimeSpan.FromMilliseconds(1500), scope.Elapsed);
            Assert.False(scope.IsRecorded);
        }

        // Assert
        var measurement = Assert.Single(measurements);
        Assert.Equal(1.5, measurement.Value);
        Assert.Equal("import", measurement.Tags["operation"]);
        Assert.Equal("ok", measurement.Tags["outcome"]);
    }

    [Fact]
    public void MeasureDuration_WithoutTimeProvider_UsesTheSystemClock()
    {
        // Act
        histogram.MeasureDuration().Dispose();

        // Assert
        var measurement = Assert.Single(measurements);
        Assert.True(measurement.Value >= 0);
        Assert.Empty(measurement.Tags);
    }

    [Fact]
    public void SetTag_SameName_ReplacesTheValue()
    {
        // Act
        using (var scope = histogram.MeasureDuration(new FakeTimeProvider(), new KeyValuePair<string, object?>("outcome", "pending")))
        {
            scope.SetTag("outcome", "ok").SetTag("outcome", "cancelled");
        }

        // Assert
        var measurement = Assert.Single(measurements);
        Assert.Single(measurement.Tags);
        Assert.Equal("cancelled", measurement.Tags["outcome"]);
    }

    [Fact]
    public void SetError_SetsTheErrorTypeTag()
    {
        // Act
        using (var scope = histogram.MeasureDuration(new FakeTimeProvider()))
        {
            scope.SetError(new TimeoutException());
        }

        using (var scope = histogram.MeasureDuration(new FakeTimeProvider()))
        {
            scope.SetError("rate_limited");
        }

        // Assert
        Assert.Equal("System.TimeoutException", measurements[0].Tags[DurationScope.ErrorTypeTagName]);
        Assert.Equal("rate_limited", measurements[1].Tags[DurationScope.ErrorTypeTagName]);
    }

    [Fact]
    public void Dispose_Twice_RecordsOnce()
    {
        // Arrange
        var scope = histogram.MeasureDuration(new FakeTimeProvider());

        // Act
        scope.Dispose();
        scope.Dispose();

        // Assert
        Assert.True(scope.IsRecorded);
        Assert.Single(measurements);
    }

    [Fact]
    public void InvalidArguments_Throw()
    {
        // Arrange
        using var scope = histogram.MeasureDuration(new FakeTimeProvider());

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => histogram.MeasureDuration((TimeProvider)null!));
        Assert.Throws<ArgumentNullException>(() => ((Histogram<double>)null!).MeasureDuration(new FakeTimeProvider()));
        Assert.Throws<ArgumentException>(() => scope.SetTag(string.Empty, 1));
        Assert.Throws<ArgumentNullException>(() => scope.SetError((Exception)null!));
        Assert.Throws<ArgumentException>(() => scope.SetError(string.Empty));
    }

    [Fact]
    public void SetTag_WithTypedArguments()
    {
        // Arrange
        var name = "attempt";
        object? value = 3;

        // Act
        using (var scope = histogram.MeasureDuration(new FakeTimeProvider()))
        {
            scope.SetTag(name, value);
        }

        // Assert
        Assert.Equal(3, Assert.Single(measurements).Tags["attempt"]);
    }
}