namespace Atc.Console.Spectre.Factories;

/// <summary>
/// Factory for creating preconfigured <see cref="CommandApp"/> instances for Spectre.Console CLI applications.
/// </summary>
/// <remarks>
/// <para>
/// An application from this factory names itself in the help after the entry assembly, with <c>.exe</c> on Windows
/// only, as a tool is started there.
/// </para>
/// <para>
/// It reports a parse error, a validation error or an unhandled exception as a single red line and exits with
/// <see cref="ConsoleExitStatusCodes.Failure"/> (1), the same code on every platform, where Spectre.Console.Cli
/// exits with -1; see <see cref="CommandAppHelper.UseSingleLineExceptionHandler(ICommandApp)"/>.
/// A handler of your own, set with <c>config.SetExceptionHandler</c>, replaces it.
/// </para>
/// </remarks>
public static class CommandAppFactory
{
    /// <summary>
    /// Creates a new <see cref="CommandApp"/> with UTF-8 encoding and English culture.
    /// </summary>
    /// <param name="serviceCollection">The service collection containing registered services and command settings.</param>
    /// <returns>A configured <see cref="CommandApp"/> instance.</returns>
    public static CommandApp Create(ServiceCollection serviceCollection)
        => Create(serviceCollection, Encoding.UTF8);

    /// <summary>
    /// Creates a new <see cref="CommandApp"/> with specified encoding and English culture.
    /// </summary>
    /// <param name="serviceCollection">The service collection containing registered services and command settings.</param>
    /// <param name="encoding">The console output encoding to use.</param>
    /// <returns>A configured <see cref="CommandApp"/> instance.</returns>
    public static CommandApp Create(
        ServiceCollection serviceCollection,
        Encoding encoding)
    {
        SetCultureAndConsoleSettings(encoding);

        var registrar = new TypeRegistrar(serviceCollection);

        var commandApp = new CommandApp(registrar);
        commandApp.Configure(config =>
        {
            config.SetApplicationName(GetApplicationName());
        });

        CommandAppHelper.UseSingleLineExceptionHandler(commandApp);

        return commandApp;
    }

    /// <summary>
    /// Creates a new <see cref="CommandApp{T}"/> with a root command, UTF-8 encoding, and English culture.
    /// </summary>
    /// <typeparam name="T">The type of the root command that implements <see cref="ICommand"/>.</typeparam>
    /// <param name="serviceCollection">The service collection containing registered services and command settings.</param>
    /// <returns>A configured <see cref="CommandApp{T}"/> instance with the specified root command.</returns>
    public static CommandApp<T> CreateWithRootCommand<T>(
        ServiceCollection serviceCollection)
        where T : class, ICommand
    {
        SetCultureAndConsoleSettings(Encoding.UTF8);

        var registrar = new TypeRegistrar(serviceCollection);

        var commandApp = new CommandApp<T>(registrar);
        commandApp.Configure(config =>
        {
            config.SetApplicationName(GetApplicationName());
        });

        CommandAppHelper.UseSingleLineExceptionHandler(commandApp);

        return commandApp;
    }

    private static void SetCultureAndConsoleSettings(Encoding encoding)
    {
        Thread.CurrentThread.SetCulture(GlobalizationConstants.EnglishCultureInfo);
        System.Console.OutputEncoding = encoding;
    }

    private static string GetApplicationName()
    {
        var appName = Assembly
            .GetEntryAssembly()!
            .GetName()
            .Name!;

        // A tool runs as name.exe on Windows only; on Linux and macOS the command has no extension
        return OperatingSystem.IsWindows()
            ? $"{appName}.exe"
            : appName;
    }
}