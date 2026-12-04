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
#if !NET
    // HttpRequestException.StatusCode exists from .NET 5; read it when this build runs there.
    private static readonly PropertyInfo? HttpRequestExceptionStatusCode =
        typeof(HttpRequestException).GetProperty("StatusCode", BindingFlags.Public | BindingFlags.Instance);

#endif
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
            ArgumentNullException.ThrowIfNull(exception);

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

        /// <summary>
        /// Finds the first exception of type <typeparamref name="TException"/> in the exception's chain:
        /// the exception itself, its <see cref="Exception.InnerException"/>, that exception's inner exception,
        /// and so on, including every inner exception of an <see cref="AggregateException"/>.
        /// </summary>
        /// <typeparam name="TException">The exception type to look for; derived types match too.</typeparam>
        /// <returns>The first matching exception, searching depth first; or <see langword="null"/> if there is none.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public TException? FindInnerException<TException>()
            where TException : Exception
        {
            ArgumentNullException.ThrowIfNull(exception);

            return (TException?)FindInChain(exception, x => x is TException);
        }

        /// <summary>
        /// Determines whether the exception's chain contains an exception of type <typeparamref name="TException"/>,
        /// searched as <see cref="FindInnerException{TException}(Exception)"/> does.
        /// </summary>
        /// <typeparam name="TException">The exception type to look for; derived types match too.</typeparam>
        /// <returns><see langword="true"/> if the exception or one of its inner exceptions is a <typeparamref name="TException"/>; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public bool HasInnerException<TException>()
            where TException : Exception
            => exception.FindInnerException<TException>() is not null;

        /// <summary>
        /// Determines whether the exception reports a temporary network failure, so the same operation may succeed
        /// if it is tried again: a <see cref="System.Net.Sockets.SocketException"/> or a <see cref="TimeoutException"/>
        /// anywhere in the exception's chain, a response that ended early, or an <see cref="HttpRequestException"/>
        /// for a failed connection or a transient status code (see
        /// <see cref="HttpStatusCodeExtensions.IsTransient(HttpStatusCode)"/>).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not transient: a non-transient status code such as 404 or 401, a TLS or certificate failure (an
        /// <see cref="System.Security.Authentication.AuthenticationException"/> in the chain), an invalid response,
        /// and other I/O errors such as a full disk or <see cref="FileNotFoundException"/>. A
        /// <see cref="TaskCanceledException"/> is not either, because it usually means the caller cancelled; an
        /// <see cref="HttpClient"/> timeout carries a <see cref="TimeoutException"/> as its inner exception.
        /// </para>
        /// <para>
        /// The status code of an <see cref="HttpRequestException"/> is read on every runtime that has it, including
        /// when this library's .NET Standard build runs on .NET 8 or 9. On .NET Framework, where it does not exist,
        /// an <see cref="HttpRequestException"/> counts as transient only when it wraps another exception, as a
        /// failed connection does and a failed status check does not.
        /// </para>
        /// </remarks>
        /// <returns><see langword="true"/> if retrying may succeed; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is <see langword="null"/>.</exception>
        public bool IsTransientNetworkError()
        {
            ArgumentNullException.ThrowIfNull(exception);

            return FindInChain(exception, IsTransientNetworkException) is not null;
        }
    }

    private static Exception? FindInChain(
        Exception exception,
        Func<Exception, bool> predicate)
    {
        var pending = new Stack<Exception>();
        pending.Push(exception);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (predicate(current))
            {
                return current;
            }

            if (current is AggregateException aggregateException)
            {
                for (var i = aggregateException.InnerExceptions.Count - 1; i >= 0; i--)
                {
                    pending.Push(aggregateException.InnerExceptions[i]);
                }
            }
            else if (current.InnerException is not null)
            {
                pending.Push(current.InnerException);
            }
        }

        return null;
    }

    private static bool IsTransientNetworkException(Exception exception)
        => exception switch
        {
            System.Net.Sockets.SocketException => true,
            TimeoutException => true,
            HttpRequestException httpRequestException => IsTransientHttpRequestException(httpRequestException),
            IOException ioException => IsResponseEndedException(ioException),
            _ => false,
        };

    private static bool IsTransientHttpRequestException(
        HttpRequestException exception)
    {
        var statusCode = GetStatusCode(exception);
        if (statusCode.HasValue)
        {
            return statusCode.Value.IsTransient();
        }

#if NET
        switch (exception.HttpRequestError)
        {
            case HttpRequestError.ConnectionError:
            case HttpRequestError.NameResolutionError:
            case HttpRequestError.ProxyTunnelError:
            case HttpRequestError.ResponseEnded:
                return true;
            case HttpRequestError.Unknown:
                break;
            default:
                return false;
        }
#endif

        // A failed connection wraps the socket or I/O error; a failed status check wraps nothing.
        return exception.InnerException is not null &&
               FindInChain(exception, x => x is System.Security.Authentication.AuthenticationException) is null;
    }

    private static HttpStatusCode? GetStatusCode(HttpRequestException exception)
#if NET
        => exception.StatusCode;
#else
        => HttpRequestExceptionStatusCode?.GetValue(exception) as HttpStatusCode?;
#endif

    private static bool IsResponseEndedException(IOException exception)
#if NET
        => exception is HttpIOException { HttpRequestError: HttpRequestError.ResponseEnded };
#else
        => string.Equals(exception.GetType().FullName, "System.Net.Http.HttpIOException", StringComparison.Ordinal) &&
           string.Equals(exception.GetType().GetProperty("HttpRequestError")?.GetValue(exception)?.ToString(), "ResponseEnded", StringComparison.Ordinal);
#endif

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