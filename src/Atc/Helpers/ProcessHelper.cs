// ReSharper disable RedundantExplicitTupleComponentName
// ReSharper disable LocalizableElement
// ReSharper disable StringLiteralTypo
namespace Atc.Helpers;

/// <summary>
/// Provides utility methods for executing external processes, managing process lifecycles, and handling process termination.
/// </summary>
/// <remarks>
/// Supports executing processes with timeouts, capturing output, running as administrator, and killing processes by ID or name.
/// </remarks>
[ExcludeFromCodeCoverage]
[SuppressMessage("Major Bug", "S2583:Conditionally executed code should be reachable", Justification = "OK - False/Positive")]
public static class ProcessHelper
{
    private const ushort DefaultTimeoutInSec = 30;
    private const ushort DefaultKillTimeoutInSec = 30;

    /// <summary>
    /// Executes a process with the specified file and arguments, with an optional timeout.
    /// </summary>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns a tuple containing success status and output/error messages.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="fileInfo"/> or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<(
        bool IsSuccessful,
        string Output)> Execute(
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteWithTimeout(
            workingDirectory: null,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with the specified working directory, file, and arguments, with an optional timeout.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns a tuple containing success status and output/error messages.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="workingDirectory"/>, <paramref name="fileInfo"/>, or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<(
        bool IsSuccessful,
        string Output)> Execute(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (workingDirectory is null)
        {
            throw new ArgumentNullException(nameof(workingDirectory));
        }

        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteWithTimeout(
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with the specified file and arguments, returning standard output and standard error separately.
    /// </summary>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns a tuple containing success status, standard output, and standard error streams separately.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="fileInfo"/> or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<(
        bool IsSuccessful,
        string StdOut,
        string StdErr)> ExecuteWithSeparateOutput(
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteWithTimeoutSeparate(
            workingDirectory: null,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with the specified working directory, file, and arguments, returning standard output and standard error separately.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns a tuple containing success status, standard output, and standard error streams separately.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="workingDirectory"/>, <paramref name="fileInfo"/>, or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<(
        bool IsSuccessful,
        string StdOut,
        string StdErr)> ExecuteWithSeparateOutput(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (workingDirectory is null)
        {
            throw new ArgumentNullException(nameof(workingDirectory));
        }

        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteWithTimeoutSeparate(
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process without capturing its output, returning only success status.
    /// </summary>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns <see langword="true"/> if the process executed successfully; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="fileInfo"/> or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="timeoutInSec"/> is less than 1.</exception>
    public static Task<bool> ExecuteAndIgnoreOutput(
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        if (timeoutInSec < 1)
        {
            throw new ArgumentException("Timeout should be greater then 1 seconds", nameof(timeoutInSec));
        }

        return InvokeExecuteWithTimeoutAndIgnoreOutput(
            workingDirectory: null,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with a working directory without capturing its output, returning only success status.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns <see langword="true"/> if the process executed successfully; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if any required parameter is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="timeoutInSec"/> is less than 1.</exception>
    public static Task<bool> ExecuteAndIgnoreOutput(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (workingDirectory is null)
        {
            throw new ArgumentNullException(nameof(workingDirectory));
        }

        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        if (timeoutInSec < 1)
        {
            throw new ArgumentException("Timeout should be greater then 1 seconds", nameof(timeoutInSec));
        }

        return InvokeExecuteWithTimeoutAndIgnoreOutput(
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process that requires interactive input, sending the specified input lines to standard input.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="inputLines">The lines of input to send to the process's standard input stream.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that returns a tuple containing success status and output/error messages.</returns>
    /// <exception cref="ArgumentNullException">Thrown if any required parameter is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="timeoutInSec"/> is less than 1.</exception>
    public static Task<(
        bool IsSuccessful,
        string Output)> ExecutePrompt(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments,
        string[] inputLines,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        if (workingDirectory is null)
        {
            throw new ArgumentNullException(nameof(workingDirectory));
        }

        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (inputLines is null)
        {
            throw new ArgumentNullException(nameof(inputLines));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        if (timeoutInSec < 1)
        {
            throw new ArgumentException("Timeout should be greater then 1 seconds", nameof(timeoutInSec));
        }

        return InvokeExecutePromptWithTimeout(
            workingDirectory,
            fileInfo,
            arguments,
            inputLines,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with cooperative cancellation and returns a detailed result.
    /// </summary>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation cooperatively.</param>
    /// <returns>A <see cref="ProcessExecutionResult"/> with detailed execution information.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="fileInfo"/> or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<ProcessExecutionResult> ExecuteAsync(
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fileInfo);
        ArgumentNullException.ThrowIfNull(arguments);

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteAsync(
            workingDirectory: null,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process with a working directory, cooperative cancellation, and a detailed result.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, attempts to run the process with elevated privileges.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation cooperatively.</param>
    /// <returns>A <see cref="ProcessExecutionResult"/> with detailed execution information.</returns>
    /// <exception cref="ArgumentNullException">Thrown if any required parameter is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    public static Task<ProcessExecutionResult> ExecuteAsync(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator = false,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(workingDirectory);
        ArgumentNullException.ThrowIfNull(fileInfo);
        ArgumentNullException.ThrowIfNull(arguments);

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException(nameof(fileInfo));
        }

        return InvokeExecuteAsync(
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator,
            timeoutInSec,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process described by a caller-supplied <see cref="ProcessStartInfo"/> with
    /// cooperative cancellation and a detailed result. Use this overload when you need full
    /// control over the start configuration (for example custom environment variables, encoding,
    /// or stdin/stdout/stderr redirection beyond the defaults of the other overloads).
    /// </summary>
    /// <param name="startInfo">
    /// The fully configured start information. Must have <see cref="ProcessStartInfo.FileName"/>
    /// set. The method will force <see cref="ProcessStartInfo.UseShellExecute"/> to
    /// <see langword="false"/>, <see cref="ProcessStartInfo.RedirectStandardOutput"/> and
    /// <see cref="ProcessStartInfo.RedirectStandardError"/> to <see langword="true"/>, because
    /// it captures output into the returned <see cref="ProcessExecutionResult"/>.
    /// </param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to complete. Default is 30 seconds.</param>
    /// <param name="cancellationToken">A token to cancel the operation cooperatively.</param>
    /// <returns>A <see cref="ProcessExecutionResult"/> with detailed execution information.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="startInfo"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <see cref="ProcessStartInfo.FileName"/> is empty.</exception>
    public static Task<ProcessExecutionResult> ExecuteAsync(
        ProcessStartInfo startInfo,
        ushort timeoutInSec = DefaultTimeoutInSec,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(startInfo);

        if (string.IsNullOrEmpty(startInfo.FileName))
        {
            throw new ArgumentException(
                $"{nameof(startInfo)}.{nameof(startInfo.FileName)} must be set.",
                nameof(startInfo));
        }

        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;

        return InvokeExecuteAsyncFromStartInfo(
            startInfo,
            TimeSpan.FromSeconds(timeoutInSec),
            closeStandardInput: false,
            cancellationToken);
    }

    /// <summary>
    /// Executes a process described by a caller-supplied <see cref="ProcessStartInfo"/> so that it cannot hold the
    /// caller up: standard input is closed right after the start (a tool that asks a question reads end-of-input
    /// instead of waiting for an answer), both output streams are read while it runs, and after
    /// <paramref name="timeout"/> the process and the processes it started are stopped.
    /// </summary>
    /// <remarks>
    /// The method forces <see cref="ProcessStartInfo.UseShellExecute"/> to <see langword="false"/> and
    /// <see cref="ProcessStartInfo.RedirectStandardInput"/>, <see cref="ProcessStartInfo.RedirectStandardOutput"/> and
    /// <see cref="ProcessStartInfo.RedirectStandardError"/> to <see langword="true"/>. Standard output and standard error
    /// are also returned apart in <see cref="ProcessExecutionResult.StandardOutput"/> and
    /// <see cref="ProcessExecutionResult.StandardError"/>. Use <see cref="FindExecutableInPath"/> to turn a bare tool
    /// name such as <c>git</c> into a full path first.
    /// </remarks>
    /// <param name="startInfo">The start information. Must have <see cref="ProcessStartInfo.FileName"/> set.</param>
    /// <param name="timeout">The maximum time to wait for the process to complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation cooperatively.</param>
    /// <returns>A <see cref="ProcessExecutionResult"/> with detailed execution information.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="startInfo"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <see cref="ProcessStartInfo.FileName"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="timeout"/> is not positive.</exception>
    public static Task<ProcessExecutionResult> ExecuteAsync(
        ProcessStartInfo startInfo,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(startInfo);

        if (string.IsNullOrEmpty(startInfo.FileName))
        {
            throw new ArgumentException(
                $"{nameof(startInfo)}.{nameof(startInfo.FileName)} must be set.",
                nameof(startInfo));
        }

        if (timeout <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), timeout, "The timeout must be positive.");
        }

        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardInput = true;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;

        return InvokeExecuteAsyncFromStartInfo(
            startInfo,
            timeout,
            closeStandardInput: true,
            cancellationToken);
    }

    /// <summary>
    /// Finds an executable by name in the directories of the <c>PATH</c> environment variable, as a shell would
    /// (on Windows also trying the extensions in <c>PATHEXT</c>, e.g. <c>git</c> finds <c>git.exe</c>).
    /// </summary>
    /// <param name="executableName">The executable's name (e.g. <c>git</c>), or a rooted path.</param>
    /// <returns>
    /// The executable file; for a rooted path the file itself when it exists. <see langword="null"/> when it is not
    /// found.
    /// </returns>
    /// <exception cref="ArgumentException">Thrown if <paramref name="executableName"/> is <see langword="null"/> or empty.</exception>
    public static FileInfo? FindExecutableInPath(string executableName)
    {
        if (string.IsNullOrEmpty(executableName))
        {
            throw new ArgumentException("The executable name must be set.", nameof(executableName));
        }

        if (Path.IsPathRooted(executableName))
        {
            return File.Exists(executableName)
                ? new FileInfo(executableName)
                : null;
        }

        var pathVariable = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrEmpty(pathVariable))
        {
            return null;
        }

        var extensions = new List<string> { string.Empty };

#if NET5_0_OR_GREATER
        if (OperatingSystem.IsWindows())
#else
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
        {
            extensions.AddRange(
                (Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD")
                .Split([';'], StringSplitOptions.RemoveEmptyEntries));
        }

        foreach (var directory in pathVariable.Split([Path.PathSeparator], StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                string candidate;

                try
                {
                    candidate = Path.Combine(directory.Trim('"'), executableName + extension);
                }
                catch (ArgumentException)
                {
                    // A PATH entry with characters that are invalid in a path is skipped
                    continue;
                }

                if (File.Exists(candidate))
                {
                    return new FileInfo(candidate);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Starts a process without waiting for it to complete.
    /// Supports UAC elevation via the "runas" verb when <paramref name="runAsAdministrator"/> is <see langword="true"/>.
    /// </summary>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, launches the process with elevated privileges (triggers a UAC prompt on Windows).</param>
    /// <returns>The started <see cref="Process"/>, or <see langword="null"/> if the process could not be started.</returns>
    /// <remarks>
    /// Unlike <see cref="Execute(FileInfo, string, bool, ushort, CancellationToken)"/> and <see cref="ExecuteAsync(FileInfo, string, bool, ushort, CancellationToken)"/>,
    /// this method uses <c>UseShellExecute = true</c> and does not capture standard output or error.
    /// This is suitable for launching GUI applications or detached processes.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="fileInfo"/> or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    [SupportedOSPlatform("windows")]
    public static Process? StartProcess(
        FileInfo fileInfo,
        string arguments = "",
        bool runAsAdministrator = false)
    {
        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException($"File not found: {fileInfo.FullName}", fileInfo.FullName);
        }

        return InvokeStartProcess(
            workingDirectory: null,
            fileInfo,
            arguments,
            runAsAdministrator);
    }

    /// <summary>
    /// Starts a process with the specified working directory without waiting for it to complete.
    /// Supports UAC elevation via the "runas" verb when <paramref name="runAsAdministrator"/> is <see langword="true"/>.
    /// </summary>
    /// <param name="workingDirectory">The working directory for the process.</param>
    /// <param name="fileInfo">The executable file to run.</param>
    /// <param name="arguments">The command-line arguments to pass to the executable.</param>
    /// <param name="runAsAdministrator">If <see langword="true"/>, launches the process with elevated privileges (triggers a UAC prompt on Windows).</param>
    /// <returns>The started <see cref="Process"/>, or <see langword="null"/> if the process could not be started.</returns>
    /// <remarks>
    /// Unlike <see cref="Execute(DirectoryInfo, FileInfo, string, bool, ushort, CancellationToken)"/> and <see cref="ExecuteAsync(DirectoryInfo, FileInfo, string, bool, ushort, CancellationToken)"/>,
    /// this method uses <c>UseShellExecute = true</c> and does not capture standard output or error.
    /// This is suitable for launching GUI applications or detached processes.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="workingDirectory"/>, <paramref name="fileInfo"/>, or <paramref name="arguments"/> is <see langword="null"/>.</exception>
    /// <exception cref="DirectoryNotFoundException">Thrown if the specified working directory does not exist.</exception>
    /// <exception cref="FileNotFoundException">Thrown if the specified file does not exist.</exception>
    [SupportedOSPlatform("windows")]
    public static Process? StartProcess(
        DirectoryInfo workingDirectory,
        FileInfo fileInfo,
        string arguments = "",
        bool runAsAdministrator = false)
    {
        if (workingDirectory is null)
        {
            throw new ArgumentNullException(nameof(workingDirectory));
        }

        if (!workingDirectory.Exists)
        {
            throw new DirectoryNotFoundException($"Directory not found: {workingDirectory.FullName}");
        }

        if (fileInfo is null)
        {
            throw new ArgumentNullException(nameof(fileInfo));
        }

        if (arguments is null)
        {
            throw new ArgumentNullException(nameof(arguments));
        }

        if (!File.Exists(fileInfo.FullName))
        {
            throw new FileNotFoundException($"File not found: {fileInfo.FullName}", fileInfo.FullName);
        }

        return InvokeStartProcess(
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator);
    }

    /// <summary>
    /// Determines whether a process started from the given executable file is running.
    /// </summary>
    /// <param name="fileInfo">The executable file.</param>
    /// <returns><see langword="true"/> if at least one such process is running; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsRunning(FileInfo fileInfo)
    {
        var processes = GetRunningProcesses(fileInfo);
        foreach (var process in processes)
        {
            process.Dispose();
        }

        return processes.Count > 0;
    }

    /// <summary>
    /// Gets the running processes that were started from the given executable file.
    /// </summary>
    /// <remarks>
    /// Processes are matched by name first, then by the full path of their main module. Processes whose path cannot be
    /// read, for example ones owned by another user, are left out. The caller owns the returned processes and should
    /// dispose them.
    /// </remarks>
    /// <param name="fileInfo">The executable file.</param>
    /// <returns>The matching processes; empty when none is running.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "A process may exit or deny access while it is inspected.")]
    public static IReadOnlyList<Process> GetRunningProcesses(FileInfo fileInfo)
    {
        ArgumentNullException.ThrowIfNull(fileInfo);

        var comparison = Path.DirectorySeparatorChar == '\\'
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;
        var result = new List<Process>();

        foreach (var process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(fileInfo.Name)))
        {
            var isMatch = false;

            try
            {
                isMatch = string.Equals(process.MainModule?.FileName, fileInfo.FullName, comparison);
            }
            catch (Exception)
            {
                // The process has exited, or its modules cannot be read.
            }

            if (isMatch)
            {
                result.Add(process);
            }
            else
            {
                process.Dispose();
            }
        }

        return result;
    }

    /// <summary>
    /// Terminates the entry assembly's process (the current application).
    /// </summary>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to terminate. Default is 30 seconds.</param>
    /// <returns>A tuple containing success status and a descriptive message.</returns>
    public static (bool IsSuccessful, string Output) KillEntryCaller(
        int timeoutInSec = DefaultKillTimeoutInSec)
    {
        var processName = Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly()!.Location);
        return KillByName(processName, allowMultiKill: true, timeoutInSec);
    }

    /// <summary>
    /// Terminates a process by its process ID.
    /// </summary>
    /// <param name="processId">The process ID of the process to terminate.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for the process to terminate. Default is 30 seconds.</param>
    /// <returns>A tuple containing success status and a descriptive message.</returns>
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    public static (bool IsSuccessful, string Output) KillById(
        int processId,
        int timeoutInSec = DefaultKillTimeoutInSec)
    {
        try
        {
            var process = Process.GetProcessById(processId);

            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (process is null)
            {
                return (
                    IsSuccessful: false,
                    Output: $"No process found by pid '{processId}'");
            }

            process.KillTree();
            process.WaitForExit(timeoutInSec * 1000);

            return (
                IsSuccessful: true,
                Output: $"Process found by pid '{processId}' is now terminated");
        }
        catch (Exception ex)
        {
            return (
                IsSuccessful: false,
                Output: ex.GetMessage(
                    includeInnerMessage: true,
                    includeExceptionName: false));
        }
    }

    /// <summary>
    /// Terminates processes by their process name.
    /// </summary>
    /// <param name="processName">The name of the process(es) to terminate (without .exe extension).</param>
    /// <param name="allowMultiKill">If <see langword="true"/>, allows terminating multiple processes with the same name; otherwise, fails if more than one match is found.</param>
    /// <param name="timeoutInSec">The maximum time in seconds to wait for each process to terminate. Default is 30 seconds.</param>
    /// <returns>A tuple containing success status and a descriptive message.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="processName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="timeoutInSec"/> is less than 1.</exception>
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    public static (bool IsSuccessful, string Output) KillByName(
        string processName,
        bool allowMultiKill = true,
        int timeoutInSec = DefaultKillTimeoutInSec)
    {
        if (processName is null)
        {
            throw new ArgumentNullException(nameof(processName));
        }

        if (timeoutInSec < 1)
        {
            throw new ArgumentException("Timeout should be greater then 1 seconds", nameof(timeoutInSec));
        }

        var processes = Process.GetProcessesByName(processName);

        if (allowMultiKill)
        {
            if (processes.Length == 0)
            {
                return (
                    IsSuccessful: false,
                    Output: $"No process found by name '{processName}'");
            }

            try
            {
                foreach (var process in processes)
                {
                    process.KillTree();
                    process.WaitForExit(timeoutInSec * 1000);
                }

                return (
                    IsSuccessful: true,
                    Output: $"{processes.Length} processes found by name '{processName}' is now terminated");
            }
            catch (Exception ex)
            {
                return (
                    IsSuccessful: false,
                    Output: ex.GetMessage(
                        includeInnerMessage: true,
                        includeExceptionName: false));
            }
        }

        switch (processes.Length)
        {
            case 0:
                return (
                    IsSuccessful: false,
                    Output: $"No process found by name '{processName}'");
            case > 1:
                return (
                    IsSuccessful: false,
                    Output: $"Too many processes found by name '{processName}'");
            default:
            {
                var process = processes[0];

                try
                {
                    process.KillTree();
                    process.WaitForExit(timeoutInSec * 1000);

                    return (
                        IsSuccessful: true,
                        Output: $"Process found by name '{processName}' is now terminated");
                }
                catch (Exception ex)
                {
                    return (
                        IsSuccessful: false,
                        Output: ex.GetMessage(
                            includeInnerMessage: true,
                            includeExceptionName: false));
                }
            }
        }
    }

    private static async Task<(
        bool IsSuccessful,
        string Output)> InvokeExecuteWithTimeout(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator,
        ushort timeoutInSec,
        CancellationToken cancellationToken)
    {
        var processIdHolder = new[] { -1 };
        var resultOutput = string.Empty;

        try
        {
            var (isSuccessful, stdOut, stdErr, _) = await TaskHelper
                .Execute(
                    _ => InvokeExecuteWithProcessId(workingDirectory, fileInfo, arguments, runAsAdministrator, id => Volatile.Write(ref processIdHolder[0], id)),
                    TimeSpan.FromSeconds(timeoutInSec),
                    cancellationToken)
                .ConfigureAwait(false);

            string output;

            if (string.IsNullOrEmpty(stdErr))
            {
                output = stdOut;
            }
            else if (string.IsNullOrEmpty(stdOut))
            {
                output = stdErr;
            }
            else
            {
                output = $"{stdOut}{Environment.NewLine}{stdErr}";
            }

            resultOutput = output;

            return (IsSuccessful: isSuccessful, Output: output);
        }
        catch (TimeoutException)
        {
            var processId = Volatile.Read(ref processIdHolder[0]);
            if (processId > 0)
            {
                var (killIsSuccessful, _) = KillById(processId);

                if (string.IsNullOrEmpty(resultOutput))
                {
                    resultOutput = killIsSuccessful
                        ? $"Process has been running for {timeoutInSec} seconds. before terminated."
                        : $"Process has been running for {timeoutInSec} seconds.";
                }
            }
            else
            {
                if (string.IsNullOrEmpty(resultOutput))
                {
                    resultOutput = $"Process has been running for {timeoutInSec} seconds.";
                }
            }

            return await Task
                .FromResult((
                    IsSuccessful: false,
                    Output: resultOutput))
                .ConfigureAwait(false);
        }
    }

    private static async Task<(
        bool IsSuccessful,
        string StdOut,
        string StdErr)> InvokeExecuteWithTimeoutSeparate(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator,
        ushort timeoutInSec,
        CancellationToken cancellationToken)
    {
        var processIdHolder = new[] { -1 };

        try
        {
            var (isSuccessful, stdOut, stdErr, _) = await TaskHelper
                .Execute(
                    _ => InvokeExecuteWithProcessId(workingDirectory, fileInfo, arguments, runAsAdministrator, id => Volatile.Write(ref processIdHolder[0], id)),
                    TimeSpan.FromSeconds(timeoutInSec),
                    cancellationToken)
                .ConfigureAwait(false);

            return (IsSuccessful: isSuccessful, StdOut: stdOut, StdErr: stdErr);
        }
        catch (TimeoutException)
        {
            var processId = Volatile.Read(ref processIdHolder[0]);
            string stdErr;

            if (processId > 0)
            {
                var (killIsSuccessful, _) = KillById(processId);
                stdErr = killIsSuccessful
                    ? $"Process has been running for {timeoutInSec} seconds. before terminated."
                    : $"Process has been running for {timeoutInSec} seconds.";
            }
            else
            {
                stdErr = $"Process has been running for {timeoutInSec} seconds.";
            }

            return (
                IsSuccessful: false,
                StdOut: string.Empty,
                StdErr: stdErr);
        }
    }

    private static async Task<bool> InvokeExecuteWithTimeoutAndIgnoreOutput(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator,
        ushort timeoutInSec,
        CancellationToken cancellationToken)
    {
        var processName = Path.GetFileNameWithoutExtension(fileInfo.FullName);

        try
        {
            var result = await TaskHelper
                .Execute(
                    _ => InvokeExecuteAndIgnoreOutput(workingDirectory, fileInfo, arguments, runAsAdministrator),
                    TimeSpan.FromSeconds(timeoutInSec),
                    cancellationToken)
                .ConfigureAwait(false);

            return result;
        }
        catch (TimeoutException)
        {
            KillByName(processName);

            return await Task
                .FromResult(false)
                .ConfigureAwait(false);
        }
    }

    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task<bool> InvokeExecuteAndIgnoreOutput(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator)
    {
        using var process = CreateProcess(
            redirectStandard: false,
            useRedirectStandardInput: false,
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator);

        try
        {
            process.Start();
            await process
                .WaitForExitAsync()
                .ConfigureAwait(false);

            return process.ExitCode == ConsoleExitStatusCodes.Success;
        }
        catch
        {
            return false;
        }
    }

    private static async Task<(
        bool IsSuccessful,
        string Output)> InvokeExecutePromptWithTimeout(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        string[] inputLines,
        bool runAsAdministrator,
        int timeoutInSec,
        CancellationToken cancellationToken)
    {
        var processIdHolder = new[] { -1 };
        var resultOutput = string.Empty;

        try
        {
            var (isSuccessful, output, _) = await TaskHelper
                .Execute(
                    _ => InvokeExecutePromptWithProcessId(workingDirectory, fileInfo, arguments, inputLines, runAsAdministrator, id => Volatile.Write(ref processIdHolder[0], id)),
                    TimeSpan.FromSeconds(timeoutInSec),
                    cancellationToken)
                .ConfigureAwait(false);

            resultOutput = output;

            return (IsSuccessful: isSuccessful, Output: output);
        }
        catch (TimeoutException)
        {
            var processId = Volatile.Read(ref processIdHolder[0]);
            if (processId > 0)
            {
                var (killIsSuccessful, _) = KillById(processId);

                if (string.IsNullOrEmpty(resultOutput))
                {
                    resultOutput = killIsSuccessful
                        ? $"Process has been running for {timeoutInSec} seconds. before terminated."
                        : $"Process has been running for {timeoutInSec} seconds.";
                }
            }
            else
            {
                if (string.IsNullOrEmpty(resultOutput))
                {
                    resultOutput = $"Process has been running for {timeoutInSec} seconds.";
                }
            }

            return await Task
                .FromResult((
                    IsSuccessful: false,
                    Output: resultOutput))
                .ConfigureAwait(false);
        }
    }

    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task<(
        bool IsSuccessful,
        string StdOut,
        string StdErr,
        int ProcessId)> InvokeExecuteWithProcessId(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator,
        Action<int>? onProcessStarted = null)
    {
        using var process = CreateProcess(
            redirectStandard: true,
            useRedirectStandardInput: false,
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator);
        var processId = -1;

        try
        {
            process.Start();
            processId = process.Id;
            onProcessStarted?.Invoke(processId);

            // Drain stdout and stderr concurrently to avoid a pipe-buffer deadlock
            // when the child process fills one buffer while we wait on the other.
            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();

            await process
                .WaitForExitAsync()
                .ConfigureAwait(false);

            var standardOutput = await standardOutputTask.ConfigureAwait(false);
            var standardError = await standardErrorTask.ConfigureAwait(false);

            return (
                IsSuccessful: process.ExitCode == ConsoleExitStatusCodes.Success,
                StdOut: standardOutput,
                StdErr: standardError,
                ProcessId: processId);
        }
        catch (Exception ex)
        {
            return (
                IsSuccessful: false,
                StdOut: ex.GetMessage(
                    includeInnerMessage: true,
                    includeExceptionName: true),
                StdErr: string.Empty,
                ProcessId: processId);
        }
    }

    [SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task<(
        bool IsSuccessful,
        string Output,
        int ProcessId)> InvokeExecutePromptWithProcessId(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        IEnumerable<string> inputLines,
        bool runAsAdministrator,
        Action<int>? onProcessStarted = null)
    {
        using var process = CreateProcess(
            redirectStandard: true,
            useRedirectStandardInput: true,
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator);
        var processId = -1;

        try
        {
            process.Start();
            processId = process.Id;
            onProcessStarted?.Invoke(processId);

            // Start draining stdout and stderr concurrently before blocking on input/exit
            // to avoid a pipe-buffer deadlock when the child writes a lot to either stream.
            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();

            foreach (var line in inputLines)
            {
                await process
                    .StandardInput
                    .WriteLineAsync(line)
                    .ConfigureAwait(false);
            }

            await process
                .WaitForExitAsync()
                .ConfigureAwait(false);

            var standardOutput = await standardOutputTask.ConfigureAwait(false);
            var standardError = await standardErrorTask.ConfigureAwait(false);

            var message = string.IsNullOrEmpty(standardError)
                ? standardOutput
                : string.IsNullOrEmpty(standardOutput)
                    ? standardError
                    : $"{standardOutput}{Environment.NewLine}{standardError}";

            return (
                IsSuccessful: process.ExitCode == ConsoleExitStatusCodes.Success,
                Output: message,
                ProcessId: processId);
        }
        catch (Exception ex)
        {
            return (
                IsSuccessful: false,
                Output: ex.GetMessage(
                    includeInnerMessage: true,
                    includeExceptionName: true),
                ProcessId: processId);
        }
    }

    private static Process? InvokeStartProcess(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileInfo.FullName,
            Arguments = arguments,
            UseShellExecute = true,
        };

        if (runAsAdministrator)
        {
            startInfo.Verb = "runas";
        }

        if (workingDirectory is not null)
        {
            startInfo.WorkingDirectory = workingDirectory.FullName;
        }

        return Process.Start(startInfo);
    }

    private static Process CreateProcess(
        bool redirectStandard,
        bool useRedirectStandardInput,
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator)
    {
        var processStartInfo = new ProcessStartInfo
        {
            FileName = fileInfo.FullName,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardError = redirectStandard,
            RedirectStandardOutput = redirectStandard,
            CreateNoWindow = true,
        };

        if (redirectStandard && useRedirectStandardInput)
        {
            processStartInfo.RedirectStandardInput = true;
        }

        if (runAsAdministrator &&
            processStartInfo.Verbs.Contains("runas", StringComparer.OrdinalIgnoreCase))
        {
            processStartInfo.Verb = "runas";
        }

        var process = new Process
        {
            StartInfo = processStartInfo,
        };

        process.StartInfo.WorkingDirectory = workingDirectory is not null && workingDirectory.Exists
            ? workingDirectory.FullName
            : fileInfo.Directory!.FullName;

        return process;
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task<ProcessExecutionResult> InvokeExecuteAsync(
        DirectoryInfo? workingDirectory,
        FileInfo fileInfo,
        string arguments,
        bool runAsAdministrator,
        ushort timeoutInSec,
        CancellationToken cancellationToken)
    {
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutInSec));
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, timeoutCts.Token);

        using var process = CreateProcess(
            redirectStandard: true,
            useRedirectStandardInput: false,
            workingDirectory,
            fileInfo,
            arguments,
            runAsAdministrator);

        try
        {
            process.Start();

            // Drain stdout and stderr concurrently to avoid a pipe-buffer deadlock
            // when the child process fills one buffer while we wait on the other.
#if NET9_0_OR_GREATER
            var standardOutputTask = process.StandardOutput.ReadToEndAsync(linkedCts.Token);
            var standardErrorTask = process.StandardError.ReadToEndAsync(linkedCts.Token);
#else
            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();
#endif

            await process
                .WaitForExitAsync(linkedCts.Token)
                .ConfigureAwait(false);

            var standardOutput = await standardOutputTask.ConfigureAwait(false);
            var standardError = await standardErrorTask.ConfigureAwait(false);

            var message = string.IsNullOrEmpty(standardError)
                ? standardOutput
                : string.IsNullOrEmpty(standardOutput)
                    ? standardError
                    : $"{standardOutput}{Environment.NewLine}{standardError}";

            return new ProcessExecutionResult(
                IsSuccessful: process.ExitCode == ConsoleExitStatusCodes.Success,
                Output: message,
                ExitCode: process.ExitCode);
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
        {
            TryKillProcess(process);
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: $"Process timed out after {timeoutInSec} seconds and was terminated.",
                IsTimedOut: true);
        }
        catch (OperationCanceledException)
        {
            TryKillProcess(process);
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: "Process was cancelled.",
                IsCancelled: true);
        }
        catch (Exception ex)
        {
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: ex.GetMessage(
                    includeInnerMessage: true,
                    includeExceptionName: true));
        }
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static async Task<ProcessExecutionResult> InvokeExecuteAsyncFromStartInfo(
        ProcessStartInfo startInfo,
        TimeSpan timeout,
        bool closeStandardInput,
        CancellationToken cancellationToken)
    {
        using var timeoutCts = new CancellationTokenSource(timeout);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, timeoutCts.Token);

        using var process = new Process { StartInfo = startInfo };

        try
        {
            process.Start();

            if (closeStandardInput)
            {
                process.StandardInput.Close();
            }

            // Drain stdout and stderr concurrently to avoid a pipe-buffer deadlock
            // when the child process fills one buffer while we wait on the other.
#if NET9_0_OR_GREATER
            var standardOutputTask = process.StandardOutput.ReadToEndAsync(linkedCts.Token);
            var standardErrorTask = process.StandardError.ReadToEndAsync(linkedCts.Token);
#else
            var standardOutputTask = process.StandardOutput.ReadToEndAsync();
            var standardErrorTask = process.StandardError.ReadToEndAsync();
#endif

            await process
                .WaitForExitAsync(linkedCts.Token)
                .ConfigureAwait(false);

            var standardOutput = await standardOutputTask.ConfigureAwait(false);
            var standardError = await standardErrorTask.ConfigureAwait(false);

            var message = string.IsNullOrEmpty(standardError)
                ? standardOutput
                : string.IsNullOrEmpty(standardOutput)
                    ? standardError
                    : $"{standardOutput}{Environment.NewLine}{standardError}";

            return new ProcessExecutionResult(
                IsSuccessful: process.ExitCode == ConsoleExitStatusCodes.Success,
                Output: message,
                ExitCode: process.ExitCode)
            {
                StandardOutput = standardOutput,
                StandardError = standardError,
            };
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
        {
            TryKillProcess(process);
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: $"Process timed out after {timeout.TotalSeconds.ToString(CultureInfo.InvariantCulture)} seconds and was terminated.",
                IsTimedOut: true);
        }
        catch (OperationCanceledException)
        {
            TryKillProcess(process);
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: "Process was cancelled.",
                IsCancelled: true);
        }
        catch (Exception ex)
        {
            return new ProcessExecutionResult(
                IsSuccessful: false,
                Output: ex.GetMessage(
                    includeInnerMessage: true,
                    includeExceptionName: true));
        }
    }

    [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
    private static void TryKillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.KillTree();
            }
        }
        catch
        {
            // Process may have already exited between the check and the kill
        }
    }
}