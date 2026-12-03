namespace Atc.Tests.Extensions;

public class ActivityExtensionsTests
{
    [Fact]
    public void SetError_WithException_SetsTheStatusAndAddsAnExceptionEvent()
    {
        // Arrange
        using var activity = new Activity("test");
        activity.Start();
        var exception = new InvalidOperationException("Boom");

        // Act
        var actual = activity.SetError(exception);

        // Assert
        Assert.Same(activity, actual);
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("Boom", activity.StatusDescription);
        var exceptionEvent = Assert.Single(activity.Events);
        Assert.Equal("exception", exceptionEvent.Name);
        Assert.Contains(exceptionEvent.Tags, x => x.Key == "exception.type" && Equals(x.Value, typeof(InvalidOperationException).FullName));
    }

    [Fact]
    public void SetError_WithException_AndDescription_UsesTheDescription()
    {
        // Arrange
        using var activity = new Activity("test");
        activity.Start();

        // Act
        activity.SetError(new InvalidOperationException("Boom"), "Import failed");

        // Assert
        Assert.Equal("Import failed", activity.StatusDescription);
    }

    [Fact]
    public void SetError_WithDescription_SetsTheStatusOnly()
    {
        // Arrange
        using var activity = new Activity("test");
        activity.Start();

        // Act
        var actual = activity.SetError("Upstream returned 503");

        // Assert
        Assert.Same(activity, actual);
        Assert.Equal(ActivityStatusCode.Error, activity.Status);
        Assert.Equal("Upstream returned 503", activity.StatusDescription);
        Assert.Empty(activity.Events);
    }

    [Fact]
    public void AddLinkIfNotNull_AddsALinkOnlyForARealContext()
    {
        // Arrange
        using var activity = new Activity("test");
        activity.Start();
        var context = new ActivityContext(ActivityTraceId.CreateRandom(), ActivitySpanId.CreateRandom(), ActivityTraceFlags.Recorded);

        // Act
        activity.AddLinkIfNotNull(null);
        activity.AddLinkIfNotNull(default(ActivityContext));
        var actual = activity.AddLinkIfNotNull(context);

        // Assert
        Assert.Same(activity, actual);
        var link = Assert.Single(activity.Links);
        Assert.Equal(context, link.Context);
    }

    [Fact]
    public void NullArguments_Throw()
    {
        // Arrange
        Activity? none = null;
        using var activity = new Activity("test");
        activity.Start();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none!.SetError(new InvalidOperationException()));
        Assert.Throws<ArgumentNullException>(() => none!.SetError("x"));
        Assert.Throws<ArgumentNullException>(() => none!.AddLinkIfNotNull(null));
        Assert.Throws<ArgumentNullException>(() => activity.SetError((Exception)null!));
    }
}