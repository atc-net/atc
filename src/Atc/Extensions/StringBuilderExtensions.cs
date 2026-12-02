// ReSharper disable once CheckNamespace
namespace System.Text;

/// <summary>
/// Extensions for the <see cref="StringBuilder"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class StringBuilderExtensions
{
    /// <param name="sb">The <see cref="StringBuilder"/>.</param>
    extension(StringBuilder sb)
    {
        /// <summary>
        /// Appends a formatting options to the string builder.
        /// </summary>
        /// <param name="format">A composite format string.</param>
        /// <param name="args">An object array that contains zero or more objects to format.</param>
        public void Append(
            string format,
            params object[] args)
        {
            ArgumentNullException.ThrowIfNull(sb);

            if (format is null)
            {
                throw new ArgumentNullException(nameof(format));
            }

            if (args is null)
            {
                throw new ArgumentNullException(nameof(args));
            }

            sb.Append(string.Format(GlobalizationConstants.EnglishCultureInfo, format, args));
        }

        /// <summary>
        /// Appends a formatting options to the string builder.
        /// </summary>
        /// <param name="indentSpaces">The indent spaces.</param>
        /// <param name="value">The value.</param>
        public void Append(
            int indentSpaces,
            string value)
        {
            ArgumentNullException.ThrowIfNull(sb);

            if (indentSpaces < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(indentSpaces));
            }

            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            sb.Append(' ', indentSpaces);
            sb.Append(value);
        }

        /// <summary>
        /// Appends a new line with formatting options to the string builder.
        /// </summary>
        /// <param name="format">A composite format string.</param>
        /// <param name="args">An object array that contains zero or more objects to format.</param>
        public void AppendLine(
            string format,
            params object[] args)
        {
            ArgumentNullException.ThrowIfNull(sb);

            if (format is null)
            {
                throw new ArgumentNullException(nameof(format));
            }

            if (args is null)
            {
                throw new ArgumentNullException(nameof(args));
            }

            sb.AppendLine(string.Format(GlobalizationConstants.EnglishCultureInfo, format, args));
        }

        /// <summary>
        /// Appends a new line with indented spaces to the string builder.
        /// </summary>
        /// <param name="indentSpaces">The indent spaces.</param>
        /// <param name="value">The value.</param>
        public void AppendLine(
            int indentSpaces,
            string value)
        {
            ArgumentNullException.ThrowIfNull(sb);

            if (indentSpaces < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(indentSpaces));
            }

            if (value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            sb.Append(' ', indentSpaces);
            sb.AppendLine(value);
        }

        /// <summary>
        /// Appends a new line with indented spaces to the string builder.
        /// </summary>
        /// <param name="value">The value.</param>
        public void AppendLine(char value)
        {
            ArgumentNullException.ThrowIfNull(sb);

            sb.AppendLine(value.ToString());
        }

        /// <summary>
        /// Appends a new line with indented spaces to the string builder.
        /// </summary>
        /// <param name="indentSpaces">The indent spaces.</param>
        /// <param name="value">The value.</param>
        public void AppendLine(
            int indentSpaces,
            char value)
            => AppendLine(sb, indentSpaces, value.ToString());
    }
}