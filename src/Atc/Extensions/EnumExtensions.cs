// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extension methods for enumerations.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class EnumExtensions
{
    private static readonly ConcurrentDictionary<(Type EnumType, string MemberName, Type AttributeType), object?> AttributeCache = new();

    /// <summary>
    /// Determines whether all specified flags of another enumeration are set in the current enumeration.
    /// </summary>
    /// <param name="enumeration">The enumeration to check for flags.</param>
    /// <param name="flags">The flags to verify within the enumeration.</param>
    /// <returns>True if all specified flags are set; otherwise, false.</returns>
    /// <example>
    /// <code>
    /// bool areFlagsSet = DayOfWeek.Monday.AreFlagsSet(DayOfWeek.Monday);
    /// Assert.True(areFlagsSet);
    /// </code>
    /// </example>
    public static bool AreFlagsSet(
        this Enum enumeration,
        Enum flags)
        => IsSet(enumeration, flags);

    /// <summary>
    /// Determines whether all bits of <paramref name="matchTo"/> are set in <paramref name="enumeration"/>,
    /// equivalent to <c>enumeration.HasFlag(matchTo)</c>. Works for all underlying numeric types including
    /// <see langword="long"/>-backed enumerations.
    /// </summary>
    /// <param name="enumeration">The enumeration to check.</param>
    /// <param name="matchTo">The flags that must all be present in <paramref name="enumeration"/>.</param>
    /// <returns><see langword="true"/> if every bit in <paramref name="matchTo"/> is also set in <paramref name="enumeration"/>; otherwise, <see langword="false"/>.</returns>
    /// <code><![CDATA[bool match = DayOfWeek.Monday.IsSet(DayOfWeek.Monday);]]></code>
    /// <example><![CDATA[
    /// Assert.True(DayOfWeek.Monday.IsSet(DayOfWeek.Monday));
    /// ]]></example>
    public static bool IsSet(
        this Enum enumeration,
        Enum matchTo)
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        if (matchTo is null)
        {
            throw new ArgumentNullException(nameof(matchTo));
        }

        return enumeration.HasFlag(matchTo);
    }

    /// <summary>
    /// Determines whether the specified flags are set in the current enumeration value, without boxing.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="enumeration">The enumeration value to check.</param>
    /// <param name="flags">The flags to verify.</param>
    /// <returns><see langword="true"/> if the flags are set; otherwise, <see langword="false"/>.</returns>
    public static bool IsSet<T>(
        this T enumeration,
        T flags)
        where T : struct, Enum
        => enumeration.HasFlag(flags);

    /// <summary>Gets the name from the enumeration.</summary>
    /// <param name="enumeration">The enumeration.</param>
    /// <returns>The name from the enumeration.</returns>
    /// <code><![CDATA[string day = value.GetName();]]></code>
    /// <example><![CDATA[
    /// Assert.Equal("Monday", DayOfWeek.Monday.GetName());
    /// ]]></example>
    public static string GetName(this Enum enumeration)
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        var attributeValue = GetAttributeValue<DisplayNameAttribute, string>(enumeration, arg => arg.DisplayName);
        if (string.IsNullOrEmpty(attributeValue))
        {
            attributeValue = GetAttributeValue<DisplayAttribute, string>(enumeration, arg => arg.Name!);
        }

        if (string.IsNullOrEmpty(attributeValue))
        {
            attributeValue = enumeration.ToString();
        }

        return attributeValue;
    }

    /// <summary>Gets the description from the enumeration.</summary>
    /// <param name="enumeration">The enumeration.</param>
    /// <param name="useLocalizedIfPossible">true to use attribute for localized/description/display if possible, default is the name; false to just use the name.</param>
    /// <returns>The description from the enumeration.</returns>
    /// <code><![CDATA[string day = value.GetDescription();]]></code>
    /// <example><![CDATA[
    /// Assert.Equal("Monday", DayOfWeek.Monday.GetDescription());
    /// ]]></example>
    public static string GetDescription(
        this Enum enumeration,
        bool useLocalizedIfPossible = true)
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        string? attributeValue = null;
        if (useLocalizedIfPossible)
        {
            attributeValue = GetAttributeValue<LocalizedDescriptionAttribute, string>(enumeration, arg => arg.Description);
        }

        if (string.IsNullOrEmpty(attributeValue))
        {
            attributeValue = GetAttributeValue<DescriptionAttribute, string>(enumeration, arg => arg.Description);
        }

        if (string.IsNullOrEmpty(attributeValue))
        {
            attributeValue = GetAttributeValue<DisplayNameAttribute, string>(enumeration, arg => arg.DisplayName);
        }

        if (string.IsNullOrEmpty(attributeValue))
        {
            attributeValue = GetAttributeValue<DisplayAttribute, string>(enumeration, arg => arg.Description ?? string.Empty);
        }

        return string.IsNullOrEmpty(attributeValue)
            ? enumeration
                .ToString()
                .Humanize()
            : attributeValue!;
    }

    /// <summary>
    /// Converts the named constant to <see langword="string"/> in upper case.
    /// </summary>
    /// <param name="enumeration">The enum.</param>
    public static string ToStringUpperCase(this Enum enumeration)
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        return enumeration
            .ToString()
            .ToUpperInvariant();
    }

    /// <summary>
    /// Converts the named constant to <see langword="string"/> in lower case.
    /// </summary>
    /// <param name="enumeration">The enum.</param>
    [SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Triggers warnings, but is irrelevant for this case.")]
    public static string ToStringLowerCase(this Enum enumeration)
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        return enumeration
            .ToString()
            .ToLowerInvariant();
    }

    /// <summary>
    /// Maps the current enum value to a target enum type by matching the name (case-insensitive).
    /// Returns <paramref name="defaultValue"/> if no matching name is found,
    /// or throws an <see cref="InvalidOperationException"/> when <paramref name="defaultValue"/> is <see langword="null"/>.
    /// </summary>
    /// <typeparam name="TTarget">The target enum type.</typeparam>
    /// <param name="source">The source enum value.</param>
    /// <param name="defaultValue">The default value if no match is found, or <see langword="null"/> to throw on mismatch.</param>
    /// <returns>The matched target enum value, or <paramref name="defaultValue"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no matching name is found and <paramref name="defaultValue"/> is <see langword="null"/>.</exception>
    public static TTarget MapTo<TTarget>(
        this Enum source,
        TTarget? defaultValue = null)
        where TTarget : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(source);

        if (Enum.TryParse<TTarget>(source.ToString(), ignoreCase: true, out var result) &&
            Enum.IsDefined(typeof(TTarget), result))
        {
            return result;
        }

        return defaultValue ?? throw new InvalidOperationException($"Cannot map '{source}' from {source.GetType().Name} to {typeof(TTarget).Name}.");
    }

    /// <summary>
    /// Tries to map the current enum value to a target enum type by matching the name (case-insensitive).
    /// Unlike <see cref="MapTo{TTarget}(Enum, TTarget?)"/>, this method never throws — it returns <see langword="false"/> when no match is found.
    /// </summary>
    /// <typeparam name="TTarget">The target enum type.</typeparam>
    /// <param name="source">The source enum value.</param>
    /// <param name="result">
    /// When this method returns <see langword="true"/>, the matched target value; otherwise, the default value of <typeparamref name="TTarget"/>.
    /// </param>
    /// <returns><see langword="true"/> if a matching named value was found in <typeparamref name="TTarget"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryMapTo<TTarget>(
        this Enum source,
        out TTarget result)
        where TTarget : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(source);

        if (Enum.TryParse<TTarget>(source.ToString(), ignoreCase: true, out result) &&
            Enum.IsDefined(typeof(TTarget), result))
        {
            return true;
        }

        result = default;
        return false;
    }

    extension(IEnumerable source)
    {
        /// <summary>
        /// Maps each enum value in the collection to the target enum type by name (case-insensitive), in source order.
        /// </summary>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="excluded">
        /// Target values to leave out of the result, such as <c>Unknown</c> or <c>None</c>.
        /// <see langword="null"/> or empty leaves nothing out.
        /// Unlike the <c>defaultValue</c> of the single-value
        /// <see cref="MapTo{TTarget}(Enum, TTarget?)"/>, these values are removed, not used as a fallback.
        /// </param>
        /// <returns>A new list with the mapped values, in source order.</returns>
        /// <remarks>
        /// The collection is non-generic so callers give only <typeparamref name="TTarget"/>
        /// (<c>values.MapTo&lt;ApiRoleType&gt;()</c>); every item must be an enum value.
        /// Duplicates in the source are kept. The result is built when the method is called,
        /// so a value with no match throws here and not when the result is enumerated.
        /// Exclusion applies only to values that map: a value with no match still throws,
        /// even when <paramref name="excluded"/> is given.
        /// Matching uses the value's name, so a value that isn't defined in its own enum
        /// is matched by its number.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a value has no matching name in <typeparamref name="TTarget"/>.</exception>
        public List<TTarget> MapTo<TTarget>(
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            var excludedSet = excluded is null ? null : new HashSet<TTarget>(excluded);
            var result = new List<TTarget>();
            foreach (var item in source)
            {
                var mapped = AsEnum(item, nameof(source)).MapTo<TTarget>();
                if (excludedSet is null || !excludedSet.Contains(mapped))
                {
                    result.Add(mapped);
                }
            }

            return result;
        }

        /// <summary>
        /// Maps each enum value in the collection to the target enum type by name (case-insensitive), in source order,
        /// and leaves out values with no matching name.
        /// </summary>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="excluded">
        /// Target values to leave out of the result, such as <c>Unknown</c> or <c>None</c>.
        /// <see langword="null"/> or empty leaves nothing out.
        /// </param>
        /// <returns>A new list with the values that matched, in source order.</returns>
        /// <remarks>
        /// The collection is non-generic so callers give only <typeparamref name="TTarget"/>
        /// (<c>values.MapToOrSkip&lt;ApiRoleType&gt;()</c>); every item must be an enum value.
        /// Duplicates in the source are kept. This method never throws for a value with no match.
        /// Matching uses the value's name, so a value that isn't defined in its own enum
        /// is matched by its number.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        public List<TTarget> MapToOrSkip<TTarget>(
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            var excludedSet = excluded is null ? null : new HashSet<TTarget>(excluded);
            var result = new List<TTarget>();
            foreach (var item in source)
            {
                if (AsEnum(item, nameof(source)).TryMapTo<TTarget>(out var mapped) &&
                    (excludedSet is null || !excludedSet.Contains(mapped)))
                {
                    result.Add(mapped);
                }
            }

            return result;
        }
    }

    private static Enum AsEnum(
        object? item,
        string paramName)
        => item as Enum
           ?? throw new ArgumentException($"The collection contains '{item ?? "null"}' of type {item?.GetType().Name ?? "null"}, which is not an enum value.", paramName);

    /// <summary>Gets the attribute value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <typeparam name="TExpected">The type of the expected.</typeparam>
    /// <param name="enumeration">The enumeration.</param>
    /// <param name="expression">The expression.</param>
    /// <returns>The string attribute value of the enumeration.</returns>
    private static TExpected GetAttributeValue<T, TExpected>(
        this Enum enumeration,
        Func<T, TExpected> expression)
        where T : Attribute
    {
        if (enumeration is null)
        {
            throw new ArgumentNullException(nameof(enumeration));
        }

        if (expression is null)
        {
            throw new ArgumentNullException(nameof(expression));
        }

        var cacheKey = (enumeration.GetType(), enumeration.ToString(), typeof(T));
        var attribute = (T?)AttributeCache.GetOrAdd(cacheKey, _ =>
        {
            var members = enumeration.GetType().GetMember(enumeration.ToString());
            return members.Length == 0
                ? null
                : members[0]
                    .GetCustomAttributes(typeof(T), true)
                    .Cast<T>()
                    .SingleOrDefault();
        });

        return (attribute is null
            ? default
            : expression(attribute))!;
    }
}