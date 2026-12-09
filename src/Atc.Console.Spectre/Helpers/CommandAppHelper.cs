namespace Atc.Console.Spectre.Helpers;

/// <summary>
/// Settings for a Spectre.Console <see cref="ICommandApp"/>. <see cref="Factories.CommandAppFactory"/> applies
/// <see cref="UseSingleLineExceptionHandler(ICommandApp)"/>; nothing else here is applied unless it is called.
/// </summary>
public static class CommandAppHelper
{
    /// <summary>
    /// Makes the application report a parse error, a validation error or an unhandled exception as a single red line
    /// on the console the application is configured with, else on <see cref="AnsiConsole.Console"/>, and exit with
    /// <see cref="ConsoleExitStatusCodes.Failure"/> (1) instead of -1.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Spectre.Console.Cli exits with -1 for these errors when no handler is set. Windows reports that as -1, but
    /// Linux and macOS keep only the low 8 bits of an exit code, so a shell there reports 255, and Git Bash reports
    /// 127, its code for a command that is not found. Exit code 1 means the same on every platform.
    /// </para>
    /// <para>
    /// A canceled command, an <see cref="OperationCanceledException"/>, writes nothing and exits with
    /// <see cref="ICommandAppSettings.CancellationExitCode"/>, 130 by default, as Spectre.Console.Cli does without a
    /// handler. A <see cref="TaskCanceledException"/> that holds a <see cref="TimeoutException"/>, which is how
    /// <c>HttpClient</c> reports a timeout, is an error.
    /// </para>
    /// </remarks>
    /// <param name="app">The command application to configure.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="app"/> is null.</exception>
    /// <seealso cref="WriteException(IAnsiConsole, Exception)"/>
    public static void UseSingleLineExceptionHandler(ICommandApp app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.Configure(config => config.SetExceptionHandler((exception, _) => HandleException(config.Settings.Console ?? AnsiConsole.Console, exception, config.Settings)));
    }

    /// <summary>
    /// Makes the application report a parse error, a validation error or an unhandled exception as a single red line
    /// on the given console and exit with <see cref="ConsoleExitStatusCodes.Failure"/> (1) instead of -1.
    /// A canceled command writes nothing and exits with <see cref="ICommandAppSettings.CancellationExitCode"/>,
    /// as described for <see cref="UseSingleLineExceptionHandler(ICommandApp)"/>.
    /// </summary>
    /// <param name="app">The command application to configure.</param>
    /// <param name="console">The console the error is written to.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="app"/> or <paramref name="console"/> is null.</exception>
    /// <seealso cref="WriteException(IAnsiConsole, Exception)"/>
    public static void UseSingleLineExceptionHandler(
        ICommandApp app,
        IAnsiConsole console)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(console);

        app.Configure(config => config.SetExceptionHandler((exception, _) => HandleException(console, exception, config.Settings)));
    }

    /// <summary>
    /// Makes the application treat an argument or option that no command defines as an error,
    /// so a mistyped option fails instead of being silently ignored.
    /// </summary>
    /// <param name="app">The command application to configure.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="app"/> is null.</exception>
    public static void UseStrictParsing(ICommandApp app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.Configure(config => config.UseStrictParsing());
    }

    /// <summary>
    /// Writes an exception as a single red <c>Error:</c> line and returns <see cref="ConsoleExitStatusCodes.Failure"/> (1).
    /// A Spectre.Console.Cli parse error that carries its own rendering (<see cref="CommandAppException.Pretty"/>)
    /// is written as that rendering. The exception message is never parsed as markup, so a message that holds
    /// a <c>[</c>, such as a path, is written as it is.
    /// Use it from <c>config.SetExceptionHandler</c> when the handler is set up in your own <c>Configure</c> call.
    /// It writes a canceled command as an error too, where <see cref="UseSingleLineExceptionHandler(ICommandApp)"/>
    /// exits with the cancellation exit code.
    /// </summary>
    /// <param name="console">The console the error is written to.</param>
    /// <param name="exception">The exception to report.</param>
    /// <returns>The exit code: always <see cref="ConsoleExitStatusCodes.Failure"/> (1).</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="console"/> or <paramref name="exception"/> is null.</exception>
    public static int WriteException(
        IAnsiConsole console,
        Exception exception)
    {
        ArgumentNullException.ThrowIfNull(console);
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is CommandAppException { Pretty: { } pretty })
        {
            console.Write(pretty);
        }
        else
        {
            console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"[red]Error:[/] {exception.Message}");
        }

        return ConsoleExitStatusCodes.Failure;
    }

    /// <summary>
    /// Turns an exception that Spectre.Console.Cli caught into the exit code of the application.
    /// A canceled command writes nothing and exits with <see cref="ICommandAppSettings.CancellationExitCode"/>;
    /// any other exception is written as one error line and exits with <see cref="ConsoleExitStatusCodes.Failure"/>.
    /// </summary>
    /// <param name="console">The console the error is written to.</param>
    /// <param name="exception">The exception that Spectre.Console.Cli caught.</param>
    /// <param name="settings">The settings of the application, which hold its cancellation exit code.</param>
    /// <returns>The exit code of the application.</returns>
    private static int HandleException(
        IAnsiConsole console,
        Exception exception,
        ICommandAppSettings settings)
        => IsCancellation(exception)
            ? settings.CancellationExitCode
            : WriteException(console, exception);

    /// <summary>
    /// Tells whether an exception means that the command was canceled, rather than that it failed.
    /// </summary>
    /// <remarks>
    /// <c>HttpClient</c> reports a timeout as a <see cref="TaskCanceledException"/> that holds a
    /// <see cref="TimeoutException"/>. A timeout is an error, not a cancellation, so it is written as an error and
    /// exits with <see cref="ConsoleExitStatusCodes.Failure"/>.
    /// </remarks>
    /// <param name="exception">The exception that Spectre.Console.Cli caught.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="exception"/> is an <see cref="OperationCanceledException"/> that does
    /// not hold a <see cref="TimeoutException"/>; otherwise, <see langword="false"/>.
    /// </returns>
    private static bool IsCancellation(Exception exception)
        => exception is OperationCanceledException { InnerException: not TimeoutException };
}