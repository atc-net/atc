// ReSharper disable UseDeconstruction
// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Rest.Extended.Filters;

/// <summary>
/// Swagger <see cref="IDocumentFilter"/> that enriches enum types with descriptions showing their numeric values and names.
/// Adds detailed enum value mappings to both schema definitions and operation parameters.
/// </summary>
public class SwaggerEnumDescriptionsDocumentFilter : IDocumentFilter
{
    /// <summary>
    /// Applies the filter to add enum descriptions to the Swagger document.
    /// </summary>
    /// <param name="swaggerDoc">The <see cref="OpenApiDocument"/> to modify.</param>
    /// <param name="context">The <see cref="DocumentFilterContext"/> containing API descriptions.</param>
    [SuppressMessage("Minor Code Smell", "S1643:Strings should not be concatenated using '+' in a loop", Justification = "OK. For now.")]
    public void Apply(
        OpenApiDocument swaggerDoc,
        DocumentFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(swaggerDoc);
        ArgumentNullException.ThrowIfNull(context);

        // Add enum descriptions to result models
        foreach (var item in (swaggerDoc.Components?.Schemas ?? new Dictionary<string, IOpenApiSchema>(StringComparer.Ordinal)).Where(x => x.Value?.Enum?.Count > 0))
        {
            var propertyEnums = item.Value.Enum;
            if (propertyEnums is not null && propertyEnums.Count > 0)
            {
                item.Value.Description += DescribeEnum(propertyEnums, item.Key);
            }
        }

        // Add enum descriptions to input parameters
        foreach (var item in swaggerDoc.Paths)
        {
            DescribeEnumParameters(item.Value.Operations, swaggerDoc, context.ApiDescriptions, item.Key);
        }
    }

    [SuppressMessage("Minor Code Smell", "S1643:Strings should not be concatenated using '+' in a loop", Justification = "OK.")]
    private static void DescribeEnumParameters(
        IDictionary<HttpMethod, OpenApiOperation>? operations,
        OpenApiDocument document,
        IEnumerable<ApiDescription> apiDescriptions,
        string path)
    {
        if (operations is null)
        {
            return;
        }

        path = path.Trim('/');

        var pathDescriptions = apiDescriptions
            .Where(a => string.Equals(a.RelativePath, path, StringComparison.Ordinal))
            .ToList();

        foreach (var operation in operations)
        {
            var operationDescription = pathDescriptions.Find(a => a.HttpMethod!.Equals(operation.Key.Method, StringComparison.OrdinalIgnoreCase));

            foreach (var param in operation.Value.Parameters ?? [])
            {
                var parameterDescription = operationDescription?.ParameterDescriptions.FirstOrDefault(a => string.Equals(a.Name, param.Name, StringComparison.Ordinal));

                if (parameterDescription?.Type is null)
                {
                    continue;
                }

                if (!parameterDescription.Type.TryGetEnumType(out var enumType))
                {
                    continue;
                }

                var paramEnum = (document.Components?.Schemas ?? new Dictionary<string, IOpenApiSchema>(StringComparer.Ordinal)).FirstOrDefault(x => string.Equals(x.Key, enumType.Name, StringComparison.Ordinal));
                if (paramEnum.Value?.Enum is not null)
                {
                    param.Description += DescribeEnum(paramEnum.Value.Enum!, paramEnum.Key);
                }
            }
        }
    }

    private static string DescribeEnum(
        IEnumerable<JsonNode> enums,
        string propertyTypeName)
    {
        var enumDescriptions = new List<string>();
        var enumType = GetEnumTypeByName(propertyTypeName);
        if (enumType is null)
        {
            return null!;
        }

        foreach (var item in enums)
        {
            if (item is JsonValue jsonValue)
            {
                if (jsonValue.TryGetValue<int>(out var intValue))
                {
                    enumDescriptions.Add($"{intValue} = {Enum.GetName(enumType, intValue)}");
                }
                else if (jsonValue.TryGetValue<string>(out var stringValue))
                {
                    var enumInt = (int)Enum.Parse(enumType, stringValue);
                    enumDescriptions.Add($"{enumInt} = {stringValue}");
                }
            }
        }

        return string.Join("<br />", enumDescriptions.ToArray());
    }

    private static Type? GetEnumTypeByName(string enumTypeName)
        => AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(GetEnumTypesFromAssembly)
                .Where(x => string.Equals(x.Name, enumTypeName, StringComparison.Ordinal))
                .ToArray()
            switch
            {
                { Length: 1 } a => a[0],
                _ => null,
            };

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Assembly.GetExportedTypes can fail for many reasons; fall back to empty on any error.")]
    private static IEnumerable<Type> GetEnumTypesFromAssembly(Assembly assembly)
    {
        try
        {
            return assembly.GetExportedTypes().Where(t => t.IsEnum);
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t?.IsEnum == true).Select(t => t!);
        }
        catch
        {
            return [];
        }
    }
}