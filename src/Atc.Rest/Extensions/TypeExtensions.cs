// ReSharper disable CheckNamespace
namespace System;

/// <summary>
/// Extension methods for <see cref="Type"/> that provide API-specific naming functionality.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class TypeExtensions
{
    /// <param name="type">The type.</param>
    extension(Type type)
    {
        /// <summary>
        /// Gets a human-readable API name from the type's assembly.
        /// </summary>
        /// <param name="removeLastVerb">If true, removes the last word from the beautified assembly name.</param>
        /// <returns>A formatted API name derived from the type's assembly name.</returns>
        /// <seealso cref="System.Reflection.AssemblyExtensions.GetApiName"/>
        public string GetApiName(bool removeLastVerb = false)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type.Assembly.GetApiName(removeLastVerb);
        }
    }
}