// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="long"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class LongExtensions
{
    /// <param name="valueInSeconds">A long containing the value (in seconds) to convert.</param>
    extension(long valueInSeconds)
    {
        /// <summary>Converts a unix time to a DateTimeOffset.</summary>
        /// <returns>The DateTimeOffset value from a long in seconds.</returns>
        /// <code><![CDATA[DateTimeOffset dateTimeOffset = value.FromUnixTime(value);]]></code>
        /// <example><![CDATA[
        /// long unixTime = 0; // Equivalent to 1-1-1970
        /// DateTimeOffset dateTimeOffset = unixTime.FromUnixTime();
        /// ]]></example>
        public DateTimeOffset FromUnixTime()
            => DateTimeOffset.FromUnixTimeSeconds(valueInSeconds);
    }

    /// <param name="valueInMs">A long containing the value (in ms) to convert.</param>
    extension(long valueInMs)
    {
        /// <summary>Converts a unix time to a DateTimeOffset.</summary>
        /// <returns>The DateTimeOffset value from a long in ms.</returns>
        /// <code><![CDATA[DateTimeOffset dateTimeOffset = value.FromUnixTimeMs(value);]]></code>
        /// <example><![CDATA[
        /// long unixTime = 0; // Equivalent to 1-1-1970
        /// DateTimeOffset dateTimeOffset = unixTime.FromUnixTimeMs();
        /// ]]></example>
        public DateTimeOffset FromUnixTimeMs()
            => DateTimeOffset.FromUnixTimeMilliseconds(valueInMs);
    }

    /// <param name="number">The number to evaluate.</param>
    extension(long number)
    {
        /// <summary>
        /// Determines whether the value is a binary sequence (a power of two), meaning exactly one bit is set.
        /// </summary>
        /// <returns><see langword="true" /> if <paramref name="number"/> is a positive power of two; otherwise, <see langword="false" />.</returns>
        public bool IsBinarySequence()
            => number > 0 && (number & (number - 1)) == 0;
    }
}