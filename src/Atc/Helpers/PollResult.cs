namespace Atc.Helpers;

/// <summary>
/// The outcome of <see cref="PollingHelper.PollUntilAsync{T}(Func{CancellationToken, Task{T}}, Func{T, bool}, TimeSpan, TimeSpan, IProgress{T}?, CancellationToken)"/>.
/// </summary>
/// <typeparam name="T">The type of the polled value.</typeparam>
/// <param name="IsCompleted">
/// <see langword="true"/> if the last value was final; <see langword="false"/> if the timeout passed first.
/// </param>
/// <param name="Value">The last value fetched: the final value, or the latest one seen before the timeout.</param>
/// <param name="Attempts">How many times the value was fetched.</param>
/// <param name="Elapsed">How long the polling took.</param>
public sealed record PollResult<T>(
    bool IsCompleted,
    T Value,
    int Attempts,
    TimeSpan Elapsed)
{
    /// <summary>
    /// Gets a value indicating whether the timeout passed before the value became final.
    /// </summary>
    public bool IsTimedOut
        => !IsCompleted;
}