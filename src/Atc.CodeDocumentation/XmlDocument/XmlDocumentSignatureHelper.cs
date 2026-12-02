namespace Atc.CodeDocumentation.XmlDocument;

/// <summary>
/// Builds the parameter part of a method's XML documentation ID, such as
/// <c>(System.Enum,System.Nullable{``0})</c>, so overloads can be told apart.
/// </summary>
internal static class XmlDocumentSignatureHelper
{
    private static readonly Regex GenericArityRegex = new(
        @"`\d+",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    /// <summary>
    /// Gets the parameter part of the XML documentation ID for a method.
    /// </summary>
    /// <param name="method">The method or constructor.</param>
    /// <returns>
    /// The parameter types in XML documentation ID format, in parentheses,
    /// or an empty string when the method has no parameters.
    /// </returns>
    internal static string GetParameterSignature(MethodBase method)
    {
        var parameters = method.GetParameters();
        return parameters.Length == 0
            ? string.Empty
            : "(" + string.Join(",", parameters.Select(x => GetTypeName(x.ParameterType))) + ")";
    }

    private static string GetTypeName(Type type)
    {
        if (type.IsByRef)
        {
            return GetTypeName(type.GetElementType()!) + "@";
        }

        if (type.IsPointer)
        {
            return GetTypeName(type.GetElementType()!) + "*";
        }

        if (type.IsArray)
        {
            var rank = type.GetArrayRank();
            var suffix = rank == 1
                ? "[]"
                : "[" + string.Join(",", Enumerable.Repeat("0:", rank)) + "]";
            return GetTypeName(type.GetElementType()!) + suffix;
        }

        if (type.IsGenericParameter)
        {
            var prefix = type.DeclaringMethod is null ? "`" : "``";
            return prefix + type.GenericParameterPosition.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        var definition = type.IsGenericType ? type.GetGenericTypeDefinition() : type;
        var name = GenericArityRegex
            .Replace(definition.FullName ?? definition.Name, string.Empty)
            .Replace('+', '.');

        if (!type.IsGenericType || type.IsGenericTypeDefinition)
        {
            return name;
        }

        return name + "{" + string.Join(",", type.GetGenericArguments().Select(GetTypeName)) + "}";
    }
}