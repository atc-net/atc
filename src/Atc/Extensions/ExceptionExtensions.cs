// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extension methods for the <see cref="Exception"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ExceptionExtensions
{
    /// <param name="exception">The exception to extract the message from.</param>
    extension(Exception exception)
    {
        /// <summary>
        /// Gets a formatted message from the exception, optionally including inner exception messages and exception names.
        /// </summary>
        /// <param name="includeInnerMessage">If set to <see langword="true" />, recursively includes inner exception messages separated by " # ".</param>
        /// <param name="includeExceptionName">If set to <see langword="true" />, prefixes the message with the exception type name.</param>
        /// <returns>A formatted string containing the exception message(s).</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public string GetMessage(
            bool includeInnerMessage = false,
            bool includeExceptionName = false)
        {
            ArgumentNullException.ThrowIfNull(exception);

            if (includeInnerMessage && exception.InnerException is not null)
            {
                return $"{GetExceptionMessageLine(exception, includeExceptionName)} # {GetMessage(exception.InnerException, true, includeExceptionName)}";
            }

            return GetExceptionMessageLine(exception, includeExceptionName);
        }

        /// <summary>
        /// Recursively traverses the inner exception chain and returns the message from the deepest inner exception.
        /// </summary>
        /// <param name="includeExceptionName">If set to <see langword="true" />, prefixes the message with the exception type name.</param>
        /// <returns>The message from the deepest inner exception, or the current exception's message if no inner exceptions exist.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public string GetLastInnerMessage(bool includeExceptionName = false)
        {
            ArgumentNullException.ThrowIfNull(exception);

            if (exception.InnerException is not null && !string.IsNullOrEmpty(exception.InnerException.Message))
            {
                // ReSharper disable once TailRecursiveCall
                return GetLastInnerMessage(exception.InnerException, includeExceptionName);
            }

            return includeExceptionName
                ? GetExceptionShortName(exception)
                : exception.Message;
        }

        /// <summary>
        /// Flattens the specified exception and inner exception data.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="includeStackTrace">if set to <see langword="true" /> include stack trace.</param>
        /// <returns>The flatten message.</returns>
        public string Flatten(
            string message = "",
            bool includeStackTrace = false)
        {
            ArgumentNullException.ThrowIfNull(exception);

            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(message))
            {
                sb.AppendLine(message);
            }

            var currentException = exception;
            while (currentException is not null)
            {
                sb.AppendLine(currentException.Message);
                if (includeStackTrace && currentException.StackTrace is not null)
                {
                    sb.AppendLine(currentException.StackTrace);
                }

                currentException = currentException.InnerException;
            }

            return sb.ToString();
        }

        /// <summary>
        /// Converts the exception and all its inner exceptions to an XML document representation.
        /// </summary>
        /// <returns>An <see cref="XDocument"/> containing the exception's message, stack trace, data, and inner exceptions in XML format.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public XDocument ToXml()
        {
            if (exception is null)
            {
                throw new ArgumentNullException(nameof(exception));
            }

            var root = new XElement(
                exception
                    .GetType()
                    .ToString());

            if (!string.IsNullOrEmpty(exception.Message))
            {
                root.Add(new XElement("Message", exception.Message));
            }

            if (exception.StackTrace is not null)
            {
                var xElements = from frame
                        in exception.StackTrace.Split('\n')
                    let trimmedFrame = frame.Trim()
                    where trimmedFrame.Length > 0
                    let prettierFrame = trimmedFrame.StartsWith("at ", StringComparison.Ordinal)
                        ? trimmedFrame[3..].Trim()
                        : trimmedFrame
                    select new XElement("Frame", prettierFrame);
                root.Add(new XElement("StackTrace", xElements));
            }

            if (exception.Data.Count > 0)
            {
                var xElements = from entry
                        in exception.Data.Cast<DictionaryEntry>()
                    let key = entry.Key.ToString()
                    let value = entry.Value?.ToString() ?? "null"
                    select new XElement(key, value);
                root.Add(new XElement("Data", xElements));
            }

            // ReSharper disable once InvertIf
            if (exception.InnerException is not null)
            {
                var xDocument = exception.InnerException.ToXml();
                root.Add(xDocument.Root);
            }

            return new XDocument(root);
        }
    }

    private static string GetExceptionMessageLine(
        Exception exception,
        bool includeExceptionName)
    {
        var msg = exception.Message.Replace(Environment.NewLine, "; ", StringComparison.Ordinal);

        return includeExceptionName
            ? GetExceptionShortName(exception)
            : msg;
    }

    private static string GetExceptionShortName(Exception exception)
    {
        var exceptionName = exception.GetType().Name;
        return exceptionName.Equals("Exception", StringComparison.Ordinal)
            ? $"{exceptionName}: {exception.Message}"
            : $"{exceptionName.Replace("Exception", string.Empty, StringComparison.Ordinal)}: {exception.Message}";
    }
}