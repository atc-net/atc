// ReSharper disable CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extension methods for <see cref="Assembly"/> related to FluentValidation.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class AssemblyExtensions
{
    /// <param name="assembly">The assembly to search for validator types.</param>
    extension(Assembly assembly)
    {
        /// <summary>
        /// Gets all types from the assembly that are validators (inherit from <see cref="AbstractValidator{T}"/>).
        /// </summary>
        /// <returns>An array of types that are validators.</returns>
        public Type[] GetValidationTypes()
        {
            ArgumentNullException.ThrowIfNull(assembly);

            var types = assembly
                .GetExportedTypes()
                .Where(x => typeof(AbstractValidator<>).IsSubClassOfRawGeneric(x))
                .ToArray();
            return types;
        }
    }
}