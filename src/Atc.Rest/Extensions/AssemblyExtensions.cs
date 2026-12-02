// ReSharper disable once CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extension methods for <see cref="Assembly"/> that provide API-specific naming functionality.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class AssemblyExtensions
{
    /// <param name="assembly">The assembly.</param>
    extension(Assembly assembly)
    {
        /// <summary>
        /// Gets a human-readable API name from the assembly, replacing "Api" with "API" for proper casing.
        /// </summary>
        /// <param name="removeLastVerb">If true, removes the last word from the beautified assembly name.</param>
        /// <returns>A formatted API name derived from the assembly name.</returns>
        /// <example>
        /// For an assembly named "MyService.Api", this returns "My Service API".
        /// If <paramref name="removeLastVerb"/> is true, it returns "My Service".
        /// </example>
        public string GetApiName(bool removeLastVerb = false)
        {
            ArgumentNullException.ThrowIfNull(assembly);

            var assemblyName = assembly
                .GetBeautifiedName()
                .Replace("Api", "API", StringComparison.Ordinal);

            return removeLastVerb
                ? assemblyName[..assemblyName.LastIndexOf(' ')]
                : assemblyName;
        }
    }
}