namespace Atc.Logging;

/// <summary>
/// A simple logger provider that appends log entries to one text file, for small tools and services that have no
/// other log sink. Register it with <c>builder.AddFile(file)</c>.
/// </summary>
/// <remarks>
/// <para>
/// Each entry is one line, <c>2026-12-03 10:15:00.123 +01:00 [INF] Category: message</c>, followed by the exception,
/// if any, on the next lines. The file is opened for appending and can be read by other processes while it is written.
/// </para>
/// <para>
/// Writes are synchronous and flushed at once, so nothing is lost when the process stops, at the cost of throughput.
/// There is no rolling or size limit; use a full logging library for heavy logging.
/// </para>
/// </remarks>
public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly Lock sync = new();
    private readonly StreamWriter writer;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileLoggerProvider"/> class and opens the file; the folder is
    /// created if needed.
    /// </summary>
    /// <param name="file">The log file; entries are appended to it.</param>
    /// <param name="minimumLevel">The lowest level that is written.</param>
    /// <exception cref="ArgumentNullException"><paramref name="file"/> is <see langword="null"/>.</exception>
    public FileLoggerProvider(
        FileInfo file,
        LogLevel minimumLevel = LogLevel.Information)
    {
        ArgumentNullException.ThrowIfNull(file);

        file.Directory?.Create();
        File = file;
        MinimumLevel = minimumLevel;
        writer = new StreamWriter(
            new FileStream(file.FullName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete),
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
        {
            AutoFlush = true,
        };
    }

    /// <summary>
    /// Gets the log file.
    /// </summary>
    public FileInfo File { get; }

    /// <summary>
    /// Gets the lowest level that is written.
    /// </summary>
    public LogLevel MinimumLevel { get; }

    /// <inheritdoc />
    public ILogger CreateLogger(string categoryName)
        => new FileLogger(this, categoryName);

    /// <summary>
    /// Closes the file; entries logged afterwards are dropped.
    /// </summary>
    public void Dispose()
    {
        lock (sync)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            writer.Dispose();
        }
    }

    internal void Write(
        LogLevel logLevel,
        string categoryName,
        string message,
        Exception? exception)
    {
        var sb = new StringBuilder();
        sb.Append(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz", CultureInfo.InvariantCulture));
        sb.Append(" [").Append(GetLevelText(logLevel)).Append("] ");
        sb.Append(categoryName).Append(": ").Append(message);

        if (exception is not null)
        {
            sb.AppendLine();
            sb.Append(exception);
        }

        lock (sync)
        {
            if (!disposed)
            {
                writer.WriteLine(sb.ToString());
            }
        }
    }

    private static string GetLevelText(LogLevel logLevel)
        => logLevel switch
        {
            LogLevel.Trace => "TRC",
            LogLevel.Debug => "DBG",
            LogLevel.Information => "INF",
            LogLevel.Warning => "WRN",
            LogLevel.Error => "ERR",
            LogLevel.Critical => "CRT",
            _ => logLevel.ToString(),
        };

    private sealed class FileLogger(
        FileLoggerProvider provider,
        string categoryName) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
            => null;

        public bool IsEnabled(LogLevel logLevel)
            => logLevel != LogLevel.None &&
               logLevel >= provider.MinimumLevel;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            ArgumentNullException.ThrowIfNull(formatter);

            var message = formatter(state, exception);
            if (string.IsNullOrEmpty(message) && exception is null)
            {
                return;
            }

            provider.Write(logLevel, categoryName, message, exception);
        }
    }
}