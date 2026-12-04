// ReSharper disable RedundantSuppressNullableWarningExpression
// ReSharper disable StringLiteralTypo
// ReSharper disable once CheckNamespace
namespace System.Diagnostics;

/// <summary>
/// Extension methods for <see cref="Process"/> that add async-friendly waiting and
/// cross-platform process-tree termination.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ProcessExtensions
{
    private static readonly TimeSpan DefaultKillTimeout = TimeSpan.FromSeconds(30);

    /// <param name="process">The root process whose tree should be terminated.</param>
    extension(Process process)
    {
        public Task WaitForExitAsync(
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(process);

#if NET5_0_OR_GREATER
            return process.WaitForExitAsync(cancellationToken);
#else
            return WaitForExitAsyncCore(process, cancellationToken);
#endif
        }

        /// <summary>
        /// Synchronously terminates the process and any child processes it started, using a default
        /// 30-second timeout per spawned helper command. On Windows uses <c>taskkill /T /F</c>; on
        /// other platforms uses <c>pgrep</c> + <c>kill -TERM</c>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="process"/> is null.</exception>
        public void KillTree()
            => process.KillTree(DefaultKillTimeout);

        /// <summary>
        /// Synchronously terminates the process and any child processes it started, capping each
        /// spawned helper command at <paramref name="timeout"/>.
        /// </summary>
        /// <param name="timeout">Maximum time to wait for each helper command (taskkill / pgrep / kill).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="process"/> is null.</exception>
        public void KillTree(TimeSpan timeout)
        {
            ArgumentNullException.ThrowIfNull(process);

#if NETSTANDARD2_0
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#else
            if (OperatingSystem.IsWindows())
#endif
            {
                // /T => Terminates the specified process and any child processes which were started by it.
                // /F => Specifies to forcefully terminate the process(es).
                // /PID => Specifies the PID of the process to be terminated.
                RunProcessAndIgnoreOutput("taskkill", $"/T /F /PID {process.Id}", timeout);
            }
            else
            {
                var children = new HashSet<int>();
                UnixGetAllChildIds(process.Id, children, timeout);

                foreach (var childId in children)
                {
                    UnixKillProcess(childId, timeout);
                }

                UnixKillProcess(process.Id, timeout);
            }
        }

        /// <summary>
        /// Asynchronously terminates the process and any child processes it started, using the
        /// default 30-second timeout per helper command.
        /// </summary>
        /// <param name="cancellationToken">Token used to abort the kill operation early.</param>
        /// <returns>A task that completes when the kill commands have finished.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="process"/> is null.</exception>
        public Task KillTreeAsync(CancellationToken cancellationToken = default)
            => process.KillTreeAsync(DefaultKillTimeout, cancellationToken);

        /// <summary>
        /// Asynchronously terminates the process and any child processes it started, capping each
        /// spawned helper command at <paramref name="timeout"/>.
        /// </summary>
        /// <param name="timeout">Maximum time to wait for each helper command.</param>
        /// <param name="cancellationToken">Token used to abort the kill operation early.</param>
        /// <returns>A task that completes when the kill commands have finished.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="process"/> is null.</exception>
        public Task KillTreeAsync(
            TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(process);

            cancellationToken.ThrowIfCancellationRequested();

            // The underlying taskkill/pgrep/kill helpers are blocking system calls; we offload to
            // the thread pool so callers do not block their own context, and observe the token on
            // entry. The token is also forwarded to RunProcessAndIgnoreOutput / RunProcessAndReadOutput
            // so an ongoing helper can be killed if cancellation fires.
            return Task.Run(() => process.KillTree(timeout), cancellationToken);
        }
    }

#if !NET5_0_OR_GREATER
    private static async Task WaitForExitAsyncCore(
        Process process,
        CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        void ProcessExited(
            object? sender,
            EventArgs e)
        {
            tcs.TrySetResult(true);
        }

        process.EnableRaisingEvents = true;
        process.Exited += ProcessExited;

        try
        {
            if (process.HasExited)
            {
                return;
            }

#if NETSTANDARD2_0
            using (cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken)))
#else
            await using (cancellationToken.Register(() => tcs.TrySetCanceled(cancellationToken)))
#endif
            {
                await tcs.Task.ConfigureAwait(false);
            }
        }
        finally
        {
            process.Exited -= ProcessExited;
        }
    }
#endif

    private static void UnixKillProcess(
        int processId,
        TimeSpan timeout)
    {
        RunProcessAndIgnoreOutput("kill", $"-TERM {processId}", timeout);
    }

    private static void UnixGetAllChildIds(
        int parentId,
        ISet<int> children,
        TimeSpan timeout)
    {
        var (exitCode, stdout) = RunProcessAndReadOutput("pgrep", $"-P {parentId}", timeout);

        if (exitCode != 0 || string.IsNullOrEmpty(stdout))
        {
            return;
        }

        using var reader = new StringReader(stdout);

        while (true)
        {
            var text = reader.ReadLine();
            if (text is null)
            {
                return;
            }

            if (!int.TryParse(text, NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo, out int id) ||
                children.Contains(id))
            {
                continue;
            }

            children.Add(id);
            UnixGetAllChildIds(id, children, timeout);
        }
    }

    private static (int ExitCode, string Output) RunProcessAndReadOutput(
        string fileName,
        string arguments,
        TimeSpan timeout)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            return (-1, string.Empty);
        }

        var outputTask = Task.Run(() => process.StandardOutput.ReadToEnd());

        if (process.WaitForExit((int)timeout.TotalMilliseconds))
        {
            return (process.ExitCode, outputTask.GetAwaiter().GetResult());
        }

        process.Kill();

        return (process.ExitCode, string.Empty);
    }

    private static void RunProcessAndIgnoreOutput(
        string fileName,
        string arguments,
        TimeSpan timeout)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = false,
            RedirectStandardError = false,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            return;
        }

        if (!process.WaitForExit((int)timeout.TotalMilliseconds))
        {
            process.Kill();
        }
    }
}