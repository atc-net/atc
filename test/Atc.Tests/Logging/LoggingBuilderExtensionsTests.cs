namespace Atc.Tests.Logging;

public class LoggingBuilderExtensionsTests
{
    [Fact]
    public void AddFile_RegistersAProviderFactory()
    {
        // Arrange
        var services = new ServiceCollection();
        ILoggingBuilder builder = new TestLoggingBuilder(services);
        var file = new FileInfo(Path.Combine(Path.GetTempPath(), $"atc-filelog-{Guid.NewGuid():N}", "app.log"));

        // Act
        var actual = builder.AddFile(file, LogLevel.Warning);

        // Assert
        Assert.Same(builder, actual);
        var descriptor = Assert.Single(services);
        Assert.Equal(typeof(ILoggerProvider), descriptor.ServiceType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);

        using (var provider = Assert.IsType<FileLoggerProvider>(descriptor.ImplementationFactory!(null!)))
        {
            Assert.Equal(LogLevel.Warning, provider.MinimumLevel);
        }

        file.Directory!.Delete(recursive: true);
    }

    [Fact]
    public void AddFile_InvalidArguments_Throw()
    {
        // Arrange
        ILoggingBuilder? none = null;
        ILoggingBuilder builder = new TestLoggingBuilder(new ServiceCollection());
        var file = new FileInfo("app.log");

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none!.AddFile(file));
        Assert.Throws<ArgumentNullException>(() => builder.AddFile(null!));
    }

    private sealed class TestLoggingBuilder(IServiceCollection services) : ILoggingBuilder
    {
        public IServiceCollection Services { get; } = services;
    }
}