namespace Atc.Rest.Extended.Extensions;

/// <summary>
/// Extension methods for <see cref="OperationFilterContext"/> in Swagger operation filters.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class OperationFilterContextExtensions
{
    /// <param name="context">The <see cref="OperationFilterContext"/> instance.</param>
    extension(OperationFilterContext context)
    {
        /// <summary>
        /// Gets attributes of the specified type from both the controller and action method.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <returns>A collection of attributes found on the controller type and action method.</returns>
        public IEnumerable<T> GetControllerAndActionAttributes<T>()
            where T : Attribute
        {
            ArgumentNullException.ThrowIfNull(context);

            if (context.MethodInfo is null)
            {
                return Enumerable.Empty<T>();
            }

            var controllerAttributes = context.MethodInfo.DeclaringType?.GetTypeInfo().GetCustomAttributes<T>();
            var actionAttributes = context.MethodInfo.GetCustomAttributes<T>();

            var result = new List<T>(actionAttributes);

            if (controllerAttributes is not null)
            {
                result.AddRange(controllerAttributes);
            }

            return result;
        }

        public List<T> GetControllerAndActionAttributesAsList<T>()
            where T : Attribute
            => context
                .GetControllerAndActionAttributes<T>()
                .ToList();

        public bool AnyControllerAndActionAttributes<T>()
            where T : Attribute
            => context
                .GetControllerAndActionAttributes<T>()
                .Any();
    }
}