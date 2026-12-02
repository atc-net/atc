// ReSharper disable once CheckNamespace
namespace Microsoft.CodeAnalysis;

/// <summary>
/// Extension methods for <see cref="Compilation"/>, to ask which assemblies a project references,
/// for example to let a source generator emit code only when a framework is present.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
[SuppressMessage(
    "Usage",
    "CA2208:Instantiate argument exceptions correctly",
    Justification = "False positive on C# 14 extension blocks; the receiver is a parameter of the generated method.")]
public static class CompilationExtensions
{
    /// <param name="compilation">The compilation to inspect.</param>
    extension(Compilation compilation)
    {
        /// <summary>
        /// Determines whether the compilation references an assembly with the given name. The match is case-insensitive.
        /// </summary>
        /// <param name="assemblyName">The simple assembly name, for example <c>Microsoft.AspNetCore.Http.Abstractions</c>.</param>
        /// <returns><see langword="true"/> when the assembly is referenced; otherwise <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="compilation"/> or <paramref name="assemblyName"/> is null.</exception>
        public bool References(string assemblyName)
        {
            if (compilation is null)
            {
                throw new ArgumentNullException(nameof(compilation));
            }

            if (assemblyName is null)
            {
                throw new ArgumentNullException(nameof(assemblyName));
            }

            return compilation.ReferencedAssemblyNames
                .Any(x => string.Equals(x.Name, assemblyName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Determines whether the compilation references any assembly whose name starts with the given prefix,
        /// for example <c>Microsoft.AspNetCore</c>. The match is case-insensitive.
        /// </summary>
        /// <param name="prefix">The assembly name prefix.</param>
        /// <returns><see langword="true"/> when at least one matching assembly is referenced; otherwise <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="compilation"/> or <paramref name="prefix"/> is null.</exception>
        public bool ReferencesAnyStartingWith(string prefix)
        {
            if (compilation is null)
            {
                throw new ArgumentNullException(nameof(compilation));
            }

            if (prefix is null)
            {
                throw new ArgumentNullException(nameof(prefix));
            }

            return compilation.ReferencedAssemblyNames
                .Any(x => x.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the version of a referenced assembly. The name match is case-insensitive.
        /// </summary>
        /// <param name="assemblyName">The simple assembly name.</param>
        /// <returns>The referenced version, or <see langword="null"/> when the assembly is not referenced.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="compilation"/> or <paramref name="assemblyName"/> is null.</exception>
        public Version? VersionOf(string assemblyName)
        {
            if (compilation is null)
            {
                throw new ArgumentNullException(nameof(compilation));
            }

            if (assemblyName is null)
            {
                throw new ArgumentNullException(nameof(assemblyName));
            }

            return compilation.ReferencedAssemblyNames
                .FirstOrDefault(x => string.Equals(x.Name, assemblyName, StringComparison.OrdinalIgnoreCase))?
                .Version;
        }
    }
}