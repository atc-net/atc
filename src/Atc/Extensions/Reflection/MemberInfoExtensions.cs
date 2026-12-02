// ReSharper disable once CheckNamespace
namespace System.Reflection;

/// <summary>
/// Extensions for the <see cref="MemberInfo"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class MemberInfoExtensions
{
    /// <param name="element">The member to check for custom attributes.</param>
    extension(MemberInfo element)
    {
        /// <summary>
        /// Determines whether the member has any custom attributes of the specified type.
        /// </summary>
        /// <typeparam name="T">The attribute type to check for. Must derive from <see cref="Attribute"/>.</typeparam>
        /// <returns><see langword="true"/> if the member has one or more custom attributes of type <typeparamref name="T"/>; otherwise, <see langword="false"/>.</returns>
        [SuppressMessage("", "CA2263:Prefer the generic overload", Justification = "OK")]
        public bool AnyCustomAttributes<T>()
            where T : Attribute
        {
            ArgumentNullException.ThrowIfNull(element);
            return element.IsDefined(typeof(T), inherit: false);
        }
    }

    /// <param name="memberInfo">The member information.</param>
    extension(MemberInfo memberInfo)
    {
        /// <summary>
        /// Determines whether [has exclude from code coverage attribute].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [has exclude from code coverage attribute] [the specified member information]; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">memberInfo.</exception>
        public bool HasExcludeFromCodeCoverageAttribute()
        {
            if (memberInfo is null)
            {
                throw new ArgumentNullException(nameof(memberInfo));
            }

            return memberInfo.IsDefined(typeof(ExcludeFromCodeCoverageAttribute), inherit: false);
        }

        /// <summary>
        /// Determines whether the member has the CompilerGenerated attribute.
        /// </summary>
        /// <returns><see langword="true"/> if the member has the CompilerGenerated attribute; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="memberInfo"/> is null.</exception>
        public bool HasCompilerGeneratedAttribute()
        {
            if (memberInfo is null)
            {
                throw new ArgumentNullException(nameof(memberInfo));
            }

            return memberInfo.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false);
        }

        /// <summary>
        /// Determines whether [has ignore display attribute].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [has ignore display attribute] [the specified member information]; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">memberInfo.</exception>
        public bool HasIgnoreDisplayAttribute()
        {
            if (memberInfo is null)
            {
                throw new ArgumentNullException(nameof(memberInfo));
            }

            return memberInfo.IsDefined(typeof(IgnoreDisplayAttribute), inherit: false);
        }

        /// <summary>
        /// Determines whether [has required attribute].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [has required attribute] [the specified member information]; otherwise, <see langword="false" />.
        /// </returns>
        /// <exception cref="ArgumentNullException">memberInfo.</exception>
        public bool HasRequiredAttribute()
        {
            if (memberInfo is null)
            {
                throw new ArgumentNullException(nameof(memberInfo));
            }

            return memberInfo.IsDefined(typeof(RequiredAttribute), inherit: false);
        }
    }

    /// <param name="member">The member to check.</param>
    extension(MemberInfo member)
    {
        /// <summary>
        /// Determines whether the member is a property with a setter method.
        /// </summary>
        /// <returns><see langword="true"/> if the member is a property with a setter; otherwise, <see langword="false"/>.</returns>
        public bool IsPropertyWithSetter()
        {
            var property = member as PropertyInfo;

            return property?.GetSetMethod(true) is not null;
        }

        /// <summary>
        /// Gets the underlying type of the member (event, field, method return, or property type).
        /// </summary>
        /// <returns>The underlying type of the member.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="member"/> is null.</exception>
        /// <exception cref="UnexpectedTypeException">Thrown when the member is not an EventInfo, FieldInfo, MethodInfo, or PropertyInfo.</exception>
        [SuppressMessage("Design", "CA1024:Use properties where appropriate", Justification = "Kept as a method: it was a classic extension method, and changing it to a property would break callers.")]
        public Type GetUnderlyingType()
        {
            if (member is null)
            {
                throw new ArgumentNullException(nameof(member));
            }

            return member.MemberType switch
            {
                MemberTypes.Event => ((EventInfo)member).EventHandlerType!,
                MemberTypes.Field => ((FieldInfo)member).FieldType,
                MemberTypes.Method => ((MethodInfo)member).ReturnType,
                MemberTypes.Property => ((PropertyInfo)member).PropertyType,
                _ => throw new UnexpectedTypeException("Input MemberInfo must be if type EventInfo, FieldInfo, MethodInfo, or PropertyInfo"),
            };
        }
    }
}