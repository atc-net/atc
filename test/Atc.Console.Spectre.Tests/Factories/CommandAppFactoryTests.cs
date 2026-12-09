namespace Atc.Console.Spectre.Tests.Factories;

public sealed class CommandAppFactoryTests : IDisposable
{
    // The factory sets the culture of the current thread; give it back to the next test
    private readonly CultureInfo culture = CultureInfo.CurrentCulture;
    private readonly CultureInfo uiCulture = CultureInfo.CurrentUICulture;

    public void Dispose()
    {
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = uiCulture;
    }

    [Fact]
    public void Create_UnknownCommand_WritesTheParseErrorAndReturnsFailure()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection());
        Configure(app, testConsole.Console);

        // Act
        var exitCode = app.Run(["nope"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(1);
        testConsole.Output.Should().Contain("nope");
    }

    [Fact]
    public void Create_CommandThrows_WritesOneErrorLineAndReturnsFailure()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection());
        Configure(app, testConsole.Console);

        // Act
        var exitCode = app.Run(["fail"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(1);
        testConsole.Output.TrimEnd().Should().Be("Error: Something [went] wrong");
    }

    [Fact]
    public void Create_CommandIsCanceled_WritesNothingAndReturns130()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection());
        Configure(app, testConsole.Console);

        // Act
        var exitCode = app.Run(["cancel"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(130);
        testConsole.Output.Should().BeEmpty();
    }

    [Fact]
    public void Create_CommandTimesOut_WritesTheErrorAndReturnsFailure()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection());
        Configure(app, testConsole.Console);

        // Act
        var exitCode = app.Run(["timeout"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(1);
        testConsole.Output.TrimEnd().Should().Be("Error: The request timed out");
    }

    [Fact]
    public void Create_OwnExceptionHandler_IsUsed()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection());
        Configure(app, testConsole.Console);
        app.Configure(config => config.SetExceptionHandler((_, _) => 42));

        // Act
        var exitCode = app.Run(["fail"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(42);
    }

    [Fact]
    public void Create_WithEncoding_UnknownCommand_ReturnsFailure()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.Create(new ServiceCollection(), Encoding.UTF8);
        Configure(app, testConsole.Console);

        // Act
        var exitCode = app.Run(["nope"], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(1);
    }

    [Fact]
    public void CreateWithRootCommand_ValidationFails_WritesTheErrorAndReturnsFailure()
    {
        // Arrange
        using var testConsole = new TestConsole();
        var app = CommandAppFactory.CreateWithRootCommand<TenantCommand>(new ServiceCollection());
        app.Configure(config => config.ConfigureConsole(testConsole.Console));

        // Act
        var exitCode = app.Run([], TestContext.Current.CancellationToken);

        // Assert
        exitCode.Should().Be(1);
        testConsole.Output.TrimEnd().Should().Be("Error: --tenant-id is not set.");
    }

    [Fact]
    public void Create_OnWindows_NamesTheApplicationAfterTheExe()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows runs a tool as an .exe.");

        // Arrange
        var app = CommandAppFactory.Create(new ServiceCollection());

        // Act
        var applicationName = GetApplicationName(app);

        // Assert
        applicationName.Should().Be(Assembly.GetEntryAssembly()!.GetName().Name + ".exe");
    }

    [Fact]
    public void Create_OnLinuxOrMacOS_NamesTheApplicationWithoutExe()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Only Windows runs a tool as an .exe.");

        // Arrange
        var app = CommandAppFactory.Create(new ServiceCollection());

        // Act
        var applicationName = GetApplicationName(app);

        // Assert
        applicationName.Should().Be(Assembly.GetEntryAssembly()!.GetName().Name);
    }

    private static void Configure(
        CommandApp app,
        IAnsiConsole console)
        => app.Configure(config =>
        {
            config.ConfigureConsole(console);
            config.AddCommand<FailCommand>("fail");
            config.AddCommand<CancelCommand>("cancel");
            config.AddCommand<TimeoutCommand>("timeout");
        });

    private static string? GetApplicationName(CommandApp app)
    {
        string? applicationName = null;
        app.Configure(config => applicationName = config.Settings.ApplicationName);
        return applicationName;
    }

    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by Spectre.Console.Cli.")]
    private sealed class FailCommand : Command
    {
        public override int Execute(
            CommandContext context,
            CancellationToken cancellationToken)
            => throw new InvalidOperationException("Something [went] wrong");
    }

    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by Spectre.Console.Cli.")]
    private sealed class CancelCommand : Command
    {
        public override int Execute(
            CommandContext context,
            CancellationToken cancellationToken)
            => throw new OperationCanceledException();
    }

    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by Spectre.Console.Cli.")]
    private sealed class TimeoutCommand : Command
    {
        // HttpClient reports a timeout this way: a TaskCanceledException that holds a TimeoutException
        public override int Execute(
            CommandContext context,
            CancellationToken cancellationToken)
            => throw new TaskCanceledException("The request timed out", new TimeoutException());
    }

    [SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by Spectre.Console.Cli.")]
    private sealed class TenantCommand : Command<TenantCommand.Settings>
    {
        public override ValidationResult Validate(
            CommandContext context,
            Settings settings)
            => settings.TenantId is null
                ? ValidationResult.Error("--tenant-id is not set.")
                : ValidationResult.Success();

        public override int Execute(
            CommandContext context,
            Settings settings,
            CancellationToken cancellationToken)
            => 0;

        public sealed class Settings : BaseCommandSettings
        {
            [CommandOption("--tenant-id")]
            public string? TenantId { get; init; }
        }
    }
}