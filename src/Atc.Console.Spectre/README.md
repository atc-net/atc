# Atc.Console.Spectre

**Target Framework:** `net10.0`

Extensions and utilities for building beautiful command-line applications using Spectre.Console. Provides factories and helpers that simplify creating CLI apps with logging, dependency injection, and rich terminal output.

## Why Use This Library?

Building professional CLI applications with Spectre.Console requires setting up command apps, dependency injection, and logging. Atc.Console.Spectre streamlines this by providing:

- **CommandAppFactory**: Quick setup for Spectre.Console command applications
- **ServiceCollectionFactory**: Preconfigured dependency injection for CLI apps
- **Logger Integration**: Built-in console logger with Microsoft.Extensions.Logging
- **Configuration Helpers**: Easy setup for console logger configuration
- **Reduced Boilerplate**: Start building commands faster with less setup code

Perfect for:
- Building developer tools and CLI utilities
- Creating interactive console applications
- Command-line interfaces for automation scripts
- Tools requiring rich terminal output
- CLI apps with dependency injection

## Installation

```bash
dotnet add package Atc.Console.Spectre
```

## Target Framework

- .NET 10.0

## Key Features

- `CommandAppFactory` for creating Spectre.Console command applications
- `ServiceCollectionFactory` for dependency injection setup
- Console logger configuration and integration
- Support for Spectre.Console.Cli command pattern
- Built-in logging to console with structured output
- Configuration binding for console logger settings
- Exit codes that mean the same on Windows, Linux and macOS: 1 for an error, 130 for a canceled command
- Opt-in Program.cs helpers: help when no arguments are given, redirected output width, single-line errors for an app you create yourself, strict parsing and a .NET tool update check

## Requirements

- [.NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

## Key Dependencies

- Spectre.Console
- Spectre.Console.Cli
- Microsoft.Extensions.Logging
- Atc (foundation library)

## Main Components

### CommandAppFactory

Creates configured Spectre.Console command applications with dependency injection:
- `Create(IServiceCollection)`: Creates a command app with DI support
- Errors exit with the same code on Windows, Linux and macOS: see [Exit codes](#exit-codes)

### ServiceCollectionFactory

Creates service collections with preconfigured logging:
- `Create(ConsoleLoggerConfiguration)`: Sets up services with console logging

## Code documentation

[References](https://github.com/atc-net/atc/blob/main/docs/CodeDoc/Atc.Console.Spectre/Index.md)

[References extended](https://github.com/atc-net/atc/blob/main/docs/CodeDoc/Atc.Console.Spectre/IndexExtended.md)

## `CommandAppFactory` examples

### Using `Create(..)`

Example with a minimal setup in the `Program.cs` with use `CommandAppFactory.Create`

```csharp
public static class Program
{
    public static Task<int> Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        var consoleLoggerConfiguration = new ConsoleLoggerConfiguration();
        configuration.GetSection("ConsoleLogger").Bind(consoleLoggerConfiguration);

        var serviceCollection = ServiceCollectionFactory.Create(consoleLoggerConfiguration);
        var app = CommandAppFactory.Create(serviceCollection);
        app.Configure(config =>
        {
            config.AddCommand<HelloCommand>("hello")
                .WithDescription("Say hello")
                .WithExample(new[] { "hello Phil" });

            config.AddCommand<LogCommand>("log")
                .WithDescription("Write a log message")
                .WithExample(new[] { "log Hello world" });
        });

        return app.RunAsync(args);
    }
}
```

## Exit codes

An application created by `CommandAppFactory` exits with the same code on Windows, Linux and macOS:

| Exit code                            | When                                                                      |
|--------------------------------------|---------------------------------------------------------------------------|
| 0 (`ConsoleExitStatusCodes.Success`) | The command succeeded, or the help was asked for                          |
| 1 (`ConsoleExitStatusCodes.Failure`) | The command failed, the arguments are invalid, or an exception was thrown |
| 130                                  | The command was canceled through its `CancellationToken`                  |

Invalid arguments are an unknown command or option, a missing or invalid value, or a failed validation.
They and exceptions are printed as one red `Error:` line; a canceled command prints nothing.
An `HttpClient` timeout is an error, not a cancellation.
Spectre.Console.Cli also exits with 1 when it shows the help because a subcommand or a required argument is missing.

On its own, Spectre.Console.Cli exits with -1 for invalid arguments and exceptions.
The factory sets an exception handler that returns 1 instead (`CommandAppHelper.UseSingleLineExceptionHandler`).
A handler of your own, set with `config.SetExceptionHandler`, replaces it.

### What a caller sees on each platform

Windows passes the full 32-bit exit code to the caller, but Linux and macOS pass only its low 8 bits,
and Git Bash on Windows translates some codes. A code outside 0 to 255 changes on the way:

| What happened                         | Windows (cmd, PowerShell) | Git Bash | Linux and macOS |
|---------------------------------------|---------------------------|----------|-----------------|
| The tool returns 1                    | 1                         | 1        | 1               |
| The tool returns -1                   | -1                        | 127      | 255             |
| The tool returns 256                  | 256                       | 0        | 0               |
| Ctrl+C, when no token is passed       | -1073741510               | 130      | 130             |
| A .NET exception that nothing catches | -532462766                | 127      | 134             |

Note the 256 row: it reads as success on Linux and macOS.
Shells give 126 and 127 to a command that cannot run or is not found, and 128 plus a signal number to a process that a
signal stopped: 130 for Ctrl+C, 134 for a crash, 137 for a kill (such as Docker running out of memory) and 143 for
`docker stop`.

### Exit codes for your own commands

- Return `ConsoleExitStatusCodes.Success` or `ConsoleExitStatusCodes.Failure`.
- Use another code only when a caller needs to tell two outcomes apart, and keep it from 2 to 125.
- List the codes in your tool's README, so scripts, CI and coding agents can rely on them:

```markdown
| Exit code | Meaning                                          |
|-----------|--------------------------------------------------|
| 0         | Success                                          |
| 1         | The command failed, or the arguments are invalid |
| 130       | Canceled                                         |
```

### When 1 already means something else

A `check` command that exits with 1 when it finds changes needs another code for errors, so that a CI script can tell
"found changes" from "failed". Set an exception handler of your own; it replaces the one from the factory:

```csharp
const int errorExitCode = 2;

app.Configure(config => config.SetExceptionHandler((exception, _) =>
{
    CommandAppHelper.WriteException(AnsiConsole.Console, exception);
    return errorExitCode;
}));
```

Spectre.Console.Cli passes a canceled command to this handler too: check for an `OperationCanceledException` first
and return `config.Settings.CancellationExitCode` if your tool should exit with 130 there.

### Exit with 130 on Ctrl+C on every platform

Without a token, Ctrl+C ends the process at once, and Windows reports -1073741510.
To exit with 130 everywhere, pass a token to `RunAsync` and cancel it on the first Ctrl+C.
The command must pass the token on, so that its work throws an `OperationCanceledException` when it is canceled:

```csharp
using var cancellation = new CancellationTokenSource();
System.Console.CancelKeyPress += (_, e) =>
{
    // The first Ctrl+C asks the command to stop; a second one ends the process
    e.Cancel = !cancellation.IsCancellationRequested;
    cancellation.Cancel();
};

return await app.RunAsync(args, cancellation.Token);
```

### Errors before `RunAsync`

The exception handler only sees errors inside `RunAsync`. An exception in `Main` before it, such as a missing
configuration section, crashes the process with a code that differs per platform (see the table above).
To exit with 1 there too, catch it:

```csharp
public static async Task<int> Main(string[] args)
{
    try
    {
        var serviceCollection = ServiceCollectionFactory.Create(LoadConsoleLoggerConfiguration());
        var app = CommandAppFactory.Create(serviceCollection);
        app.Configure(config => config.AddCommand<HelloCommand>("hello"));

        return await app.RunAsync(args);
    }
    catch (Exception ex)
    {
        CommandAppHelper.WriteException(AnsiConsole.Console, ex);
        return ConsoleExitStatusCodes.Failure;
    }
}
```

## Program.cs helpers

All of these are opt-in: nothing changes until you call them.

### Show the help when no arguments are given

```csharp
args = ProgramCsHelper.SetHelpArgumentIfNeeded(args);
```

### Do not wrap redirected output at 80 columns

When the output is redirected (a pipe, a CI log), the console reports 80 columns and long lines are broken.
`ApplyRedirectedOutputWidth()` sets the width to the `COLUMNS` environment variable, or 240 when it is not set.

```csharp
ConsoleOutputWidthHelper.ApplyRedirectedOutputWidth();
```

### Reject unknown options

```csharp
var app = CommandAppFactory.Create(serviceCollection);

// An option that no command defines is an error instead of being ignored.
CommandAppHelper.UseStrictParsing(app);
```

### Report errors as one red line in a `CommandApp` you create yourself

`CommandAppFactory` already does this: see [Exit codes](#exit-codes).

```csharp
var app = new CommandApp();

// A parse error or an unhandled exception is printed as "Error: <message>" and exits with 1.
// The message is never parsed as markup, so a path with '[' in it is printed as it is.
CommandAppHelper.UseSingleLineExceptionHandler(app);
```

Inside your own `Configure` call, use `config.SetExceptionHandler((ex, _) => CommandAppHelper.WriteException(AnsiConsole.Console, ex))`.
It writes a canceled command as an error too, and exits with 1.

### Tell the user about a newer version of a .NET tool

The check looks up the latest stable version of the tool package on nuget.org and, when it is newer than the running
version, writes an "Update available" panel with the `dotnet tool update -g <package>` command.
It is skipped for `-h`, `--help`, `-v`, `--version` and no arguments, when `CI` or the opt-out variable is `1`/`true`,
for a development build (1.0.0.0), and gives up after a time budget (2 seconds by default). It never throws.

```csharp
await CliUpdateCheckHelper.CheckForUpdatesAsync(
    args,
    new CliUpdateCheckOptions("my-tool")
    {
        OptOutEnvironmentVariable = "MY_TOOL_NO_UPDATE_CHECK",
    });
```

`CliUpdateCheckOptions` also takes the `INugetFeedClient`, the `IAnsiConsole`, the current version, the budget and the
environment reader, so the check can be tested without the network.

## Contributing

Contributions are welcome! Please see the main [repository README](../../README.md) for contribution guidelines.
