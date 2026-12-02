// ReSharper disable once CheckNamespace
namespace Microsoft.CodeAnalysis.CSharp.Syntax;

/// <summary>
/// Extension methods for <see cref="UsingDirectiveSyntax"/>.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class UsingDirectiveSyntaxExtensions
{
    /// <param name="usingDirectives">The list of using directives to sort.</param>
    extension(SyntaxList<UsingDirectiveSyntax> usingDirectives)
    {
        /// <summary>
        /// Sorts a list of using directives by type and namespace.
        /// </summary>
        /// <param name="placeSystemNamespaceFirst">If <c>true</c>, places System namespace directives first; otherwise, sorts alphabetically.</param>
        /// <returns>A sorted <see cref="SyntaxList{T}"/> of <see cref="UsingDirectiveSyntax"/>.</returns>
        internal SyntaxList<UsingDirectiveSyntax> Sort(
            bool placeSystemNamespaceFirst = true) =>
            SyntaxFactory.List(
                usingDirectives
                    .OrderBy(Compare)
                    .ThenBy(x => x.Alias?.ToString(), StringComparer.Ordinal)
                    .ThenByDescending(x => placeSystemNamespaceFirst &&
                                           (x.Name?.ToString() is { } n &&
                                            (n == nameof(System) ||
                                             n.StartsWith(nameof(System) + ".", StringComparison.Ordinal))))
                    .ThenBy(x => x.Name!.ToString(), StringComparer.Ordinal));
    }

    private static int Compare(UsingDirectiveSyntax directive)
    {
        var alternativeComparison = directive.Alias is null
            ? 0
            : 2;

        return directive.StaticKeyword.IsKind(SyntaxKind.StaticKeyword)
            ? 1
            : alternativeComparison;
    }
}