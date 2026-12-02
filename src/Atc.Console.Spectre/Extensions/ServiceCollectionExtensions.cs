namespace Atc.Console.Spectre.Extensions;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/> to configure console logging and command settings.
/// </summary>
[SuppressMessage("Log Injection", "S4792:Configuring loggers is security-sensitive", Justification = "OK.")]
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ServiceCollectionExtensions
{
    /// <param name="serviceCollection">The service collection to configure.</param>
    extension(IServiceCollection serviceCollection)
    {
        /// <summary>
        /// Adds console logging to the service collection using default configuration.
        /// </summary>
        public void AddConsoleLogging()
        {
            serviceCollection.AddLogging(logger =>
            {
                var consoleLoggerConfiguration = new ConsoleLoggerConfiguration();
                var consoleLoggerProvider = new ConsoleLoggerProvider(consoleLoggerConfiguration);
                logger.SetMinimumLevel(consoleLoggerConfiguration.MinimumLogLevel);
                logger.AddProvider(consoleLoggerProvider);
            });
        }

        /// <summary>
        /// Adds console logging to the service collection using custom configuration.
        /// </summary>
        /// <param name="consoleLoggerConfiguration">The custom console logger configuration.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="consoleLoggerConfiguration"/> is null.</exception>
        public void AddConsoleLogging(
            ConsoleLoggerConfiguration consoleLoggerConfiguration)
        {
            if (consoleLoggerConfiguration is null)
            {
                throw new ArgumentNullException(nameof(consoleLoggerConfiguration));
            }

            serviceCollection.AddLogging(logger =>
            {
                var consoleLoggerProvider = new ConsoleLoggerProvider(consoleLoggerConfiguration);
                logger.SetMinimumLevel(consoleLoggerConfiguration.MinimumLogLevel);
                logger.AddProvider(consoleLoggerProvider);
            });
        }

        /// <summary>
        /// Automatically registers all <see cref="global::Spectre.Console.Cli.CommandSettings"/> types from loaded assemblies as singletons.
        /// </summary>
        public void AutoRegisterCliCommandSettings()
        {
            var assemblies = AppDomain.CurrentDomain.GetCustomAssemblies();
            foreach (var assembly in assemblies)
            {
                var commandSettingTypes = assembly.GetTypesInheritingFromType(typeof(global::Spectre.Console.Cli.CommandSettings));
                foreach (var commandSettingType in commandSettingTypes)
                {
                    serviceCollection.AddSingleton(commandSettingType);
                }
            }
        }
    }
}