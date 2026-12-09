namespace Atc;

/// <summary>
/// Defines standard exit status codes for console applications.
/// </summary>
/// <remarks>
/// Keep exit codes within 0 to 125, so that they mean the same on every platform. Windows passes the full 32-bit
/// code to the caller, but Linux and macOS pass only its low 8 bits: -1 is reported as 255, and 256 as 0, which
/// reads as success. Shells give 126 and 127 to a command that cannot run or is not found, and 128 plus a signal
/// number, such as 130 for Ctrl+C, to a process that a signal stopped.
/// </remarks>
public static class ConsoleExitStatusCodes
{
    /// <summary>
    /// Exit code indicating successful program execution.
    /// </summary>
    public const int Success = 0;

    /// <summary>
    /// Exit code indicating program execution failed.
    /// </summary>
    public const int Failure = 1;
}