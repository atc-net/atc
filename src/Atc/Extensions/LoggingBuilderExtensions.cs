namespace Atc.Logging;

/// <summary>
/// Extensions for <see cref="ILoggingBuilder"/> that add the <see cref="FileLoggerProvider"/>.
/// </summary>
/// <remarks>
/// In the <c>Atc.Logging</c> namespace, so it does not clash with the <c>LoggingBuilderExtensions</c> class of
/// Microsoft.Extensions.Logging; add <c>using Atc.Logging;</c> to use it.
/// </remarks>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class LoggingBuilderExtensions
{
    /// <param name="builder">The logging builder.</param>
    extension(ILoggingBuilder builder)
    {
        /// <summary>
        /// Writes log entries to a text file, one line per entry. The provider is created when logging starts and
        /// closed with the service provider.
        /// </summary>
        /// <param name="file">The log file; entries are appended to it.</param>
        /// <param name="minimumLevel">The lowest level that is written.</param>
        /// <returns>The builder, so calls can be chained.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="builder"/> or <paramref name="file"/> is <see langword="null"/>.</exception>
        public ILoggingBuilder AddFile(
            FileInfo file,
            LogLevel minimumLevel = LogLevel.Information)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(file);

            builder.Services.AddSingleton<ILoggerProvider>(_ => new FileLoggerProvider(file, minimumLevel));
            return builder;
        }
    }
}