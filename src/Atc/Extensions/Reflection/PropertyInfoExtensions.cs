// ReSharper disable once CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extensions for the <see cref="PropertyInfo"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class PropertyInfoExtensions
{
    /// <param name="propertyInfo">The property information.</param>
    extension(PropertyInfo propertyInfo)
    {
        /// <summary>
        /// Gets a beautified name of the property's type.
        /// </summary>
        /// <returns>A beautified string representation of the property's type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyInfo"/> is null.</exception>
        public string BeautifyName()
        {
            if (propertyInfo is null)
            {
                throw new ArgumentNullException(nameof(propertyInfo));
            }

            var underlyingType = Nullable.GetUnderlyingType(propertyInfo.PropertyType)!;
            if (underlyingType is not null)
            {
                return underlyingType.BeautifyTypeName() + "?";
            }

            // ReSharper disable once InvertIf
            if (propertyInfo.PropertyType.IsSimple())
            {
                // ReSharper disable once ConvertIfStatementToReturnStatement
                if (propertyInfo.PropertyType.IsEnum)
                {
                    return typeof(int).BeautifyTypeName();
                }

                return propertyInfo.PropertyType.BeautifyTypeName();
            }

            return propertyInfo.PropertyType.ToString();
        }

        /// <summary>
        /// Gets the display name of the property from DisplayName, Display, or the property name itself.
        /// </summary>
        /// <returns>The display name of the property.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyInfo"/> is null.</exception>
        public string GetName()
        {
            if (propertyInfo is null)
            {
                throw new ArgumentNullException(nameof(propertyInfo));
            }

            var attributeValue = GetAttributeValue<DisplayNameAttribute, string>(propertyInfo, arg => arg.DisplayName);
            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = GetAttributeValue<DisplayAttribute, string>(propertyInfo, arg => arg.Name!);
            }

            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = propertyInfo.Name;
            }

            return attributeValue;
        }

        /// <summary>
        /// Gets the description of the property from various description attributes or the property name.
        /// </summary>
        /// <param name="useLocalizedIfPossible">If set to <see langword="true"/>, attempts to use localized description first.</param>
        /// <returns>The description of the property.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyInfo"/> is null.</exception>
        public string GetDescription(bool useLocalizedIfPossible = true)
        {
            ArgumentNullException.ThrowIfNull(propertyInfo);

            string? attributeValue = null;
            if (useLocalizedIfPossible)
            {
                attributeValue = GetAttributeValue<LocalizedDescriptionAttribute, string>(propertyInfo, arg => arg.Description!);
            }

            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = GetAttributeValue<DescriptionAttribute, string>(propertyInfo, arg => arg.Description);
            }

            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = GetAttributeValue<DisplayNameAttribute, string>(propertyInfo, arg => arg.DisplayName);
            }

            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = GetAttributeValue<DisplayAttribute, string>(propertyInfo, arg => arg.Description ?? string.Empty);
            }

            if (string.IsNullOrEmpty(attributeValue))
            {
                attributeValue = propertyInfo.Name;
            }

            return attributeValue!;
        }

        /// <summary>
        /// Determines whether the property type is a nullable value type.
        /// </summary>
        /// <returns><see langword="true"/> if the property is a nullable value type; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyInfo"/> is null.</exception>
        public bool IsNullable()
        {
            if (propertyInfo is null)
            {
                throw new ArgumentNullException(nameof(propertyInfo));
            }

            return Nullable.GetUnderlyingType(propertyInfo.PropertyType) is not null;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private TExpected GetAttributeValue<T, TExpected>(
            Func<T, TExpected> expression)
            where T : Attribute
        {
            var attribute = propertyInfo
                .GetCustomAttributes(typeof(T), true)
                .Cast<T>()
                .SingleOrDefault();

            return (attribute is null
                ? default
                : expression(attribute))!;
        }
    }
}