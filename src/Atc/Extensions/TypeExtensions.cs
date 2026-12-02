// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="Type"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class TypeExtensions
{
    private const string GenericSign = "`";

    /// <param name="type">The type.</param>
    extension(Type type)
    {
        /// <summary>
        /// Determines whether [has validation attributes].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [has validation attributes] [the specified type]; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">type.</exception>
        public bool HasValidationAttributes()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return
                type.IsInheritedFrom(typeof(DataTypeAttribute)) ||
                type.IsInheritedFrom(typeof(ValidationAttribute));
        }

        /// <summary>
        /// Determines whether this instance is delegate.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified type is delegate; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsDelegate()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.IsSubclassOf(typeof(Delegate)) || type == typeof(Delegate);
        }

        /// <summary>
        /// Determines whether this instance is nullable.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified type is nullable; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">type.</exception>
        public bool IsNullable()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                return true;
            }

            // ReSharper disable once ConvertIfStatementToReturnStatement
            if (type.IsByRef && type.Name.StartsWith("Nullable", StringComparison.Ordinal))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Determines whether this instance is simple.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified type is simple; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">type.</exception>
        public bool IsSimple()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            while (true)
            {
                // ReSharper disable once InvertIf
                if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    type = type.GetGenericArguments()[0];
                    continue;
                }

                return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal);
            }
        }

        /// <summary>
        /// Determines whether [is inherited from] [the specified inherit type].
        /// </summary>
        /// <param name="inheritType">Type of the inherit.</param>
        /// <returns>
        ///   <see langword="true" /> if [is inherited from] [the specified inherit type]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsInheritedFrom(Type inheritType)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (inheritType is null)
            {
                throw new ArgumentNullException(nameof(inheritType));
            }

            if (type.BaseType is null)
            {
                return false;
            }

            if (!type.BaseType.IsGenericType && !inheritType.IsGenericType)
            {
                return string.Equals(type.BaseType.FullName, inheritType.FullName, StringComparison.Ordinal) || type.BaseType.IsInheritedFrom(inheritType);
            }

            var baseTypeFullName = type.BaseType.FullName;
            if (baseTypeFullName is null)
            {
                return false;
            }

            if (type.BaseType.IsGenericType)
            {
                baseTypeFullName = baseTypeFullName.Substring(0, baseTypeFullName.IndexOf(GenericSign, StringComparison.Ordinal));
            }

            var inheritTypeFullName = inheritType.FullName;
            if (inheritTypeFullName is null)
            {
                return false;
            }

            if (inheritType.IsGenericType)
            {
                inheritTypeFullName = inheritTypeFullName.Substring(0, inheritTypeFullName.IndexOf(GenericSign, StringComparison.Ordinal));
            }

            return string.Equals(baseTypeFullName, inheritTypeFullName, StringComparison.Ordinal) || type.BaseType.IsInheritedFrom(inheritType);
        }

        /// <summary>
        /// Determines whether [is inherited from generic with argument type] [the specified inherit type].
        /// </summary>
        /// <param name="inheritType">Type of the inherit.</param>
        /// <param name="argumentType">Type of the argument.</param>
        /// <param name="matchAlsoOnArgumentTypeInterface">if set to <see langword="true" /> [match also on argument type interface].</param>
        /// <returns>
        ///   <see langword="true" /> if [is inherited from generic with argument type] [the specified inherit type]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsInheritedFromGenericWithArgumentType(
            Type inheritType,
            Type argumentType,
            bool matchAlsoOnArgumentTypeInterface = true)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (inheritType is null)
            {
                throw new ArgumentNullException(nameof(inheritType));
            }

            if (argumentType is null)
            {
                throw new ArgumentNullException(nameof(argumentType));
            }

            if (type.BaseType is null)
            {
                return false;
            }

            if (!inheritType.IsGenericType)
            {
                return false;
            }

            var baseTypeFullName = type.BaseType.FullName;
            if (baseTypeFullName is null)
            {
                return false;
            }

            if (type.BaseType.IsGenericType)
            {
                baseTypeFullName = baseTypeFullName.Substring(0, baseTypeFullName.IndexOf(GenericSign, StringComparison.Ordinal));
            }

            var inheritTypeFullName = inheritType.FullName;
            if (inheritTypeFullName is null)
            {
                return false;
            }

            return IsInheritedFromGenericWithArgumentTypeHelper(
                       type,
                       inheritType,
                       argumentType,
                       matchAlsoOnArgumentTypeInterface,
                       inheritTypeFullName,
                       baseTypeFullName) ||
                   type.BaseType.IsInheritedFromGenericWithArgumentType(inheritType, argumentType);
        }

        public Type GetNonNullableType()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return Nullable.GetUnderlyingType(type) ?? type;
        }

        /// <summary>
        /// Gets the type of the base type generic argument.
        /// </summary>
        public Type? GetBaseTypeGenericArgumentType()
        {
            var types = GetBaseTypeGenericArgumentTypes(type);
            if (types is not null && types.Length == 1)
            {
                return types[0];
            }

            return null;
        }

        /// <summary>
        /// Gets the base type generic argument types.
        /// </summary>
        [SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1011:Closing square brackets should be spaced correctly", Justification = "OK.")]
        [SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
        public Type[]? GetBaseTypeGenericArgumentTypes()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.BaseType is null
                ? null
                : type.BaseType.IsGenericType &&
                  type.BaseType.GetGenericArguments().Length == 1
                    ? type.BaseType.GetGenericArguments()
                    : null;
        }

        /// <summary>
        /// Gets the attribute.
        /// </summary>
        /// <typeparam name="T">The attribute type.</typeparam>
        public T? GetAttribute<T>()
            where T : Attribute
            => GetAttributes<T>(type).FirstOrDefault();

        /// <summary>
        /// Tries the get attribute.
        /// </summary>
        /// <typeparam name="T">The attribute type.</typeparam>
        [SuppressMessage("Microsoft.Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
        public T? TryGetAttribute<T>()
            where T : Attribute
        {
            T? attribute = null;
            try
            {
                attribute = type.GetAttribute<T>();
            }
            catch
            {
                // ignored
            }

            return attribute;
        }

        /// <summary>
        /// Gets the attributes.
        /// </summary>
        /// <typeparam name="T">The attribute type.</typeparam>
        public IEnumerable<T> GetAttributes<T>()
            where T : Attribute
            => type
                .GetTypeInfo()
                .GetCustomAttributes<T>(inherit: false);

        /// <summary>
        /// Gets a method from the type by its name using the specified string comparison.
        /// </summary>
        /// <param name="methodName">The name of the method to find.</param>
        /// <param name="comparison">The string comparison type to use when matching the method name. Defaults to <see cref="StringComparison.Ordinal"/>.</param>
        /// <returns>The <see cref="MethodInfo"/> representing the first method with the specified name.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="type"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="methodName"/> is null or empty.</exception>
        /// <exception cref="InvalidOperationException">Thrown when no method with the specified name is found.</exception>
        public MethodInfo GetMethodByName(
            string methodName,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (string.IsNullOrEmpty(methodName))
            {
                throw new ArgumentException("Method name cannot be null or empty.", nameof(methodName));
            }

            return type
                .GetMethods()
                .First(m => m.Name.Equals(methodName, comparison));
        }

        /// <summary>
        /// Gets the public declared only methods.
        /// </summary>
        /// <exception cref="ArgumentNullException">type.</exception>
        /// <remarks>Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly.</remarks>
        public MethodInfo[] GetPublicDeclaredOnlyMethods()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        }

        /// <summary>
        /// Gets the private declared only methods.
        /// </summary>
        /// <exception cref="ArgumentNullException">type.</exception>
        [SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "OK.")]
        public MethodInfo[] GetPrivateDeclaredOnlyMethods()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        }

        /// <summary>
        /// Gets the private declared only method.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="ArgumentNullException">type.</exception>
        public MethodInfo? GetPrivateDeclaredOnlyMethod(string name)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type
                .GetPrivateDeclaredOnlyMethods()
                .FirstOrDefault(x => x.Name.Equals(name, StringComparison.Ordinal));
        }

        /// <summary>
        /// Gets the public properties.
        /// </summary>
        /// <exception cref="ArgumentNullException">type.</exception>
        /// <remarks>Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static.</remarks>
        public PropertyInfo[] GetPublicProperties()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
        }

        /// <summary>
        /// Gets the public declared only properties.
        /// </summary>
        /// <exception cref="ArgumentNullException">type.</exception>
        /// <remarks>Uses: BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly.</remarks>
        public PropertyInfo[] GetPublicDeclaredOnlyProperties()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        }

        /// <summary>
        /// Gets the public declared only property value.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="System.ArgumentNullException">type</exception>
        public object? GetPublicDeclaredOnlyPropertyValue(string name)
        {
            ArgumentNullException.ThrowIfNull(type);

            var propertyInfo = type
                .GetPublicDeclaredOnlyProperties()
                .FirstOrDefault(x => x.Name.Equals(name, StringComparison.Ordinal));

            return propertyInfo?.GetValue(type, null);
        }

        /// <summary>
        /// Gets the private declared only properties.
        /// </summary>
        /// <exception cref="ArgumentNullException">type.</exception>
        [SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "OK.")]
        public PropertyInfo[] GetPrivateDeclaredOnlyProperties()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.GetProperties(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
        }

        /// <summary>
        /// Gets the private declared only property.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="ArgumentNullException">type.</exception>
        public PropertyInfo? GetPrivateDeclaredOnlyProperty(string name)
        {
            ArgumentNullException.ThrowIfNull(type);

            return type
                .GetPrivateDeclaredOnlyProperties()
                .FirstOrDefault(x => x.Name.Equals(name, StringComparison.Ordinal));
        }

        /// <summary>
        /// Get the name of the type without generic part.
        /// </summary>
        /// <param name="useFullName">if set to <see langword="true" /> [use full name].</param>
        /// <exception cref="ArgumentNullException">type.</exception>
        public string? GetNameWithoutGenericType(bool useFullName = false)
        {
            ArgumentNullException.ThrowIfNull(type);

            // ReSharper disable once InvertIf
            if (type.IsGenericType)
            {
                if (useFullName && type.FullName is not null)
                {
                    var indexOfGeneric = type.FullName.IndexOf(GenericSign, StringComparison.Ordinal);
                    return type.FullName.Substring(0, indexOfGeneric);
                }
                else
                {
                    var indexOfGeneric = type.Name.IndexOf(GenericSign, StringComparison.Ordinal);
                    return type.Name.Substring(0, indexOfGeneric);
                }
            }

            return useFullName
                ? type.FullName
                : type.Name;
        }

        /// <summary>
        /// Beautifies the name of the type of.
        /// </summary>
        /// <param name="useFullName">if set to <see langword="true" /> [use full name].</param>
        /// <param name="useHtmlFormat">if set to <see langword="true" /> [use HTML format].</param>
        public string BeautifyTypeOfName(
            bool useFullName = false,
            bool useHtmlFormat = false)
            => $"typeof({type.BeautifyName(useFullName, useHtmlFormat)})";

        /// <summary>
        /// Beautifies the name.
        /// </summary>
        /// <param name="useFullName">if set to <see langword="true" /> [use full name].</param>
        /// <param name="useHtmlFormat">if set to <see langword="true" /> [use HTML format].</param>
        /// <param name="useGenericParameterNamesAsT">if set to <see langword="true" /> [use generic parameter names as t].</param>
        /// <param name="useSuffixQuestionMarkForGeneric">if set to <see langword="true" /> [use suffix question mark for generic].</param>
        /// <exception cref="ArgumentNullException">type.</exception>
        [SuppressMessage("Major Code Smell", "S3358:Ternary operators should not be nested", Justification = "OK.")]
        public string BeautifyName(
            bool useFullName = false,
            bool useHtmlFormat = false,
            bool useGenericParameterNamesAsT = false,
            bool useSuffixQuestionMarkForGeneric = false)
        {
            ArgumentNullException.ThrowIfNull(type);

            string typeName = type.BeautifyTypeName(useFullName);
            if (!type.IsGenericType)
            {
                return typeName;
            }

            string genericArguments;
            if (useGenericParameterNamesAsT)
            {
                var sa = type
                    .GetGenericArguments()
                    .Select(x => x.BeautifyName(useFullName, useHtmlFormat, true))
                    .ToArray();
                for (var i = 0; i < sa.Length; i++)
                {
                    sa[i] = "T";
                }

                genericArguments = string.Join(", ", sa);
            }
            else
            {
                genericArguments = type
                    .GetGenericArguments()
                    .Select(x => x.BeautifyName(useFullName, useHtmlFormat))
                    .Aggregate((a, b) => $"{a}, {b}");
            }

            var indexOfGeneric = typeName.IndexOf(GenericSign, StringComparison.Ordinal);
            return indexOfGeneric == -1
                ? typeName
                : useHtmlFormat
                    ? $"{typeName.Substring(0, indexOfGeneric)}&lt;{genericArguments}&gt;"
                    : useSuffixQuestionMarkForGeneric
                        ? $"{genericArguments}?"
                        : $"{typeName.Substring(0, indexOfGeneric)}<{genericArguments}>";
        }

        /// <summary>
        /// Try to extract the enum-type.
        /// </summary>
        /// <param name="enumType">Type of the enum.</param>
        [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
        public bool TryGetEnumType(out Type enumType)
        {
            ArgumentNullException.ThrowIfNull(type);

            if (type.IsEnum)
            {
                enumType = type;
                return true;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                var underlyingType = Nullable.GetUnderlyingType(type);
                if (underlyingType is { IsEnum: true })
                {
                    enumType = underlyingType;
                    return true;
                }
            }
            else
            {
                var underlyingType = type.GetIEnumerableType();
                if (underlyingType is { IsEnum: true })
                {
                    enumType = underlyingType;
                    return true;
                }

                var interfaces = type.GetInterfaces();
                foreach (var interfaceType in interfaces)
                {
                    underlyingType = interfaceType.GetIEnumerableType();
                    if (underlyingType is not { IsEnum: true })
                    {
                        continue;
                    }

                    enumType = underlyingType;
                    return true;
                }
            }

            enumType = null!;
            return false;
        }

        private Type GetIEnumerableType()
        {
            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IEnumerable<>))
            {
                return null!;
            }

            var underlyingType = type.GetGenericArguments()[0];
            return underlyingType.IsEnum
                ? underlyingType
                : null!;
        }
    }

    /// <param name="type">The type.</param>
    extension(Type? type)
    {
        /// <summary>
        /// Beautifies the name of the type.
        /// </summary>
        /// <param name="useFullName">if set to <see langword="true" /> [use full name].</param>
        public string BeautifyTypeName(bool useFullName = false)
        {
            if (type is null || "Object".Equals(type.Name, StringComparison.Ordinal))
            {
                return "object";
            }

            if (type == typeof(void))
            {
                return "void";
            }

            var workOnType = type;
            var isNullable = false;
            if (type.IsNullable() && type.GetGenericArguments().Length == 1)
            {
                isNullable = true;
                workOnType = type.GetGenericArguments()[0];
            }

            string? typeName;
            if (workOnType.IsByRef)
            {
                typeName = SimpleTypeHelper.GetBeautifyTypeNameByRef(workOnType);
            }
            else if (workOnType.IsArray)
            {
                typeName = SimpleTypeHelper.GetBeautifyArrayTypeName(workOnType);
            }
            else
            {
                typeName = SimpleTypeHelper.GetBeautifyTypeName(workOnType);
            }

            typeName ??= useFullName
                ? workOnType.FullName ?? workOnType.Name
                : workOnType.Name;

            if (isNullable &&
                workOnType != typeof(string))
            {
                typeName += "?";
            }

            if (workOnType.IsByRef &&
                typeName.Contains('&', StringComparison.Ordinal))
            {
                typeName += "&";
            }

            return typeName;
        }
    }

    /// <param name="baseType">Type of the base.</param>
    extension(Type baseType)
    {
        /// <summary>
        /// Determines whether [is sub class of raw generic] [the specified derived type].
        /// </summary>
        /// <param name="derivedType">Type of the derived.</param>
        /// <returns>
        ///   <see langword="true" /> if [is sub class of raw generic] [the specified derived type]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsSubClassOfRawGeneric(Type derivedType)
        {
            while (derivedType is not null && derivedType != typeof(object))
            {
                var currentType = derivedType.IsGenericType
                    ? derivedType.GetGenericTypeDefinition()
                    : derivedType;
                if (baseType == currentType)
                {
                    return true;
                }

                derivedType = derivedType.BaseType!;
            }

            return false;
        }
    }

    private static bool IsInheritedFromGenericWithArgumentTypeHelper(
        Type type,
        Type inheritType,
        Type argumentType,
        bool matchAlsoOnArgumentTypeInterface,
        string inheritTypeFullName,
        string baseTypeFullName)
    {
        if (inheritType.IsGenericType)
        {
            inheritTypeFullName =
                inheritTypeFullName.Substring(0, inheritTypeFullName.IndexOf(GenericSign, StringComparison.Ordinal));
        }

        if (type.BaseType is null ||
            !type.BaseType.IsGenericType ||
            !string.Equals(baseTypeFullName, inheritTypeFullName, StringComparison.Ordinal))
        {
            return false;
        }

        var baseTypeGenericArgumentType = type.GetBaseTypeGenericArgumentType();
        if (baseTypeGenericArgumentType is null)
        {
            return false;
        }

        if (baseTypeGenericArgumentType.IsInterface)
        {
            if (!matchAlsoOnArgumentTypeInterface)
            {
                return false;
            }

            var interfaces = argumentType.GetInterfaces();
            if (interfaces.FirstOrDefault(x => string.Equals(x.FullName, baseTypeGenericArgumentType.FullName, StringComparison.Ordinal)) is not null)
            {
                return true;
            }
        }
        else if (string.Equals(baseTypeGenericArgumentType.FullName, argumentType.FullName, StringComparison.Ordinal))
        {
            return true;
        }

        return false;
    }
}