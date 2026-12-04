// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="Uri"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class UriExtensions
{
    /// <param name="uri">The URI to add query parameters to; absolute or relative.</param>
    extension(Uri uri)
    {
        /// <summary>
        /// Returns a copy of the URI with a query parameter added, keeping any query and fragment it already has.
        /// </summary>
        /// <param name="name">The parameter name.</param>
        /// <param name="value">The parameter value; when <see langword="null"/>, nothing is added.</param>
        /// <returns>The URI with the parameter added, absolute or relative like <paramref name="uri"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="uri"/> or <paramref name="name"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
        public Uri WithQueryString(
            string name,
            string? value)
            => uri.WithQueryString(new[] { new KeyValuePair<string, string?>(name, value) });

        /// <summary>
        /// Returns a copy of the URI with query parameters added, keeping any query and fragment it already has.
        /// Names and values are URI-escaped.
        /// </summary>
        /// <param name="parameters">The parameters to add, in order; those with a <see langword="null"/> value are skipped.</param>
        /// <returns>The URI with the parameters added, absolute or relative like <paramref name="uri"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="uri"/>, <paramref name="parameters"/> or a parameter name is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">A parameter name is empty.</exception>
        public Uri WithQueryString(
            IEnumerable<KeyValuePair<string, string?>> parameters)
        {
            ArgumentNullException.ThrowIfNull(uri);
            ArgumentNullException.ThrowIfNull(parameters);

            var query = new StringBuilder();

            foreach (var parameter in parameters)
            {
                if (string.IsNullOrEmpty(parameter.Key))
                {
                    throw new ArgumentException("A query parameter needs a name.", nameof(parameters));
                }

                if (parameter.Value is null)
                {
                    continue;
                }

                if (query.Length > 0)
                {
                    query.Append('&');
                }

                query
                    .Append(Uri.EscapeDataString(parameter.Key))
                    .Append('=')
                    .Append(Uri.EscapeDataString(parameter.Value));
            }

            if (query.Length == 0)
            {
                return uri;
            }

            var text = uri.OriginalString;
            var fragmentIndex = text.IndexOf('#', StringComparison.Ordinal);
            var fragment = fragmentIndex < 0 ? string.Empty : text.Substring(fragmentIndex);
            var withoutFragment = fragmentIndex < 0 ? text : text.Substring(0, fragmentIndex);
            var separator = !withoutFragment.Contains('?', StringComparison.Ordinal)
                ? "?"
                : withoutFragment.EndsWith("?", StringComparison.Ordinal) || withoutFragment.EndsWith("&", StringComparison.Ordinal)
                    ? string.Empty
                    : "&";

            return new Uri(
                withoutFragment + separator + query + fragment,
                uri.IsAbsoluteUri ? UriKind.Absolute : UriKind.Relative);
        }
    }
}