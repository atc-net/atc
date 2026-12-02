// ReSharper disable once CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extensions for the <see cref="ConstructorInfo"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ConstructorInfoExtensions
{
    /// <param name="constructorInfo">The constructor information.</param>
    extension(ConstructorInfo constructorInfo)
    {
        /// <summary>
        /// Returns a human-readable representation of the constructor signature, optionally using full type names
        /// and HTML formatting for the parameter types.
        /// </summary>
        /// <param name="useFullName">If <see langword="true"/>, parameter types are rendered with their fully-qualified names.</param>
        /// <param name="useHtmlFormat">If <see langword="true"/>, parameter type names are wrapped in HTML tags.</param>
        /// <returns>A string of the form <c>.ctor(TypeA paramA, TypeB paramB)</c>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="constructorInfo"/> is null.</exception>
        public string BeautifyName(
            bool useFullName = false,
            bool useHtmlFormat = false)
        {
            ArgumentNullException.ThrowIfNull(constructorInfo);

            var seq = constructorInfo
                .GetParameters()
                .Select(x =>
                {
                    var typeName = x.ParameterType.BeautifyName(useFullName, useHtmlFormat);

                    // ReSharper disable once InvertIf
                    if (x.ParameterType.Name.EndsWith('&'))
                    {
                        if (x.IsIn)
                        {
                            typeName = "in " + typeName.Replace("&", string.Empty, StringComparison.Ordinal);
                        }
                        else if (x.IsOut)
                        {
                            typeName = "out " + typeName.Replace("&", string.Empty, StringComparison.Ordinal);
                        }
                        else
                        {
                            typeName = "ref " + typeName.Replace("&", string.Empty, StringComparison.Ordinal);
                        }
                    }

                    return typeName + " " + x.Name;
                });

            return $".ctor({string.Join(", ", seq)})";
        }
    }
}