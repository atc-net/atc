// ReSharper disable CheckNamespace
namespace System.Threading;

/// <summary>
/// Extensions for the <see cref="Thread"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ThreadExtensions
{
    /// <param name="thread">The thread to modify.</param>
    extension(Thread thread)
    {
        /// <summary>
        /// Sets both the current culture and current UI culture for the thread.
        /// </summary>
        /// <param name="cultureInfo">The culture information to set.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="thread"/> or <paramref name="cultureInfo"/> is null.</exception>
        public void SetCulture(CultureInfo cultureInfo)
        {
            ArgumentNullException.ThrowIfNull(thread);

            if (cultureInfo is null)
            {
                throw new ArgumentNullException(nameof(cultureInfo));
            }

            thread.CurrentCulture = cultureInfo;
            thread.CurrentUICulture = cultureInfo;
        }
    }
}