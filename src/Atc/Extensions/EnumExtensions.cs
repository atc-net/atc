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

    /// <param name="enumeration">The enum value the extension is called on.</param>
    extension(Enum enumeration)
    {
        /// <summary>
        /// Determines whether all specified flags of another enumeration are set in the current enumeration.
        /// </summary>
        /// <param name="flags">The flags to verify within the enumeration.</param>
        /// <returns>True if all specified flags are set; otherwise, false.</returns>
        /// <example>
        /// <code>
        /// bool areFlagsSet = DayOfWeek.Monday.AreFlagsSet(DayOfWeek.Monday);
        /// Assert.True(areFlagsSet);
        /// </code>
        /// </example>
        public bool AreFlagsSet(Enum flags)
            => enumeration.IsSet(flags);

        /// <summary>
        /// Determines whether all bits of <paramref name="matchTo"/> are set in <paramref name="enumeration"/>,
        /// equivalent to <c>enumeration.HasFlag(matchTo)</c>. Works for all underlying numeric types including
        /// <see langword="long"/>-backed enumerations.
        /// </summary>
        /// <param name="matchTo">The flags that must all be present in <paramref name="enumeration"/>.</param>
        /// <returns><see langword="true"/> if every bit in <paramref name="matchTo"/> is also set in <paramref name="enumeration"/>; otherwise, <see langword="false"/>.</returns>
        /// <code><![CDATA[bool match = DayOfWeek.Monday.IsSet(DayOfWeek.Monday);]]></code>
        /// <example><![CDATA[
        /// Assert.True(DayOfWeek.Monday.IsSet(DayOfWeek.Monday));
        /// ]]></example>
        public bool IsSet(Enum matchTo)
        {
            ArgumentNullException.ThrowIfNull(enumeration);

            ArgumentNullException.ThrowIfNull(matchTo);

            return enumeration.HasFlag(matchTo);
        }

        /// <summary>Gets the name from the enumeration.</summary>
        /// <returns>The name from the enumeration.</returns>
        /// <code><![CDATA[string day = value.GetName();]]></code>
        /// <example><![CDATA[
        /// Assert.Equal("Monday", DayOfWeek.Monday.GetName());
        /// ]]></example>
        public string GetName()
        {
            ArgumentNullException.ThrowIfNull(enumeration);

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
        /// <param name="useLocalizedIfPossible">true to use attribute for localized/description/display if possible, default is the name; false to just use the name.</param>
        /// <returns>The description from the enumeration.</returns>
        /// <code><![CDATA[string day = value.GetDescription();]]></code>
        /// <example><![CDATA[
        /// Assert.Equal("Monday", DayOfWeek.Monday.GetDescription());
        /// ]]></example>
        public string GetDescription(bool useLocalizedIfPossible = true)
        {
            ArgumentNullException.ThrowIfNull(enumeration);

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
        public string ToStringUpperCase()
        {
            ArgumentNullException.ThrowIfNull(enumeration);

            return enumeration
                .ToString()
                .ToUpperInvariant();
        }

        /// <summary>
        /// Converts the named constant to <see langword="string"/> in lower case.
        /// </summary>
        [SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Triggers warnings, but is irrelevant for this case.")]
        public string ToStringLowerCase()
        {
            ArgumentNullException.ThrowIfNull(enumeration);

            return enumeration
                .ToString()
                .ToLowerInvariant();
        }
    }

    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="enumeration">The enum value the extension is called on.</param>
    extension<T>(T enumeration)
        where T : struct, Enum
    {
        /// <summary>
        /// Determines whether the specified flags are set in the current enumeration value, without boxing.
        /// </summary>
        /// <param name="flags">The flags to verify.</param>
        /// <returns><see langword="true"/> if the flags are set; otherwise, <see langword="false"/>.</returns>
        public bool IsSet(T flags)
            => enumeration.HasFlag(flags);
    }

    /// <param name="source">The source enum value.</param>
    extension(Enum source)
    {
        /// <summary>
        /// Maps the current enum value to a target enum type by matching the name (case-insensitive).
        /// Returns <paramref name="defaultValue"/> if no matching name is found,
        /// or throws an <see cref="InvalidOperationException"/> when <paramref name="defaultValue"/> is <see langword="null"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// A value that isn't defined in its own enum, such as <c>(PetType)99</c>, has no name, so it has no match,
        /// even when <typeparamref name="TTarget"/> has a member with that number.
        /// </para>
        /// <para>
        /// When target names differ only in case, such as <c>Ok</c> and <c>OK</c>, the name written exactly wins, and a
        /// name that matches both only when case is ignored, such as <c>ok</c>, has no match. The same holds for every
        /// <c>MapTo</c> and <c>TryMapTo</c> overload.
        /// </para>
        /// <para>
        /// To require an exact match, pass <c>ignoreCase: false</c> to
        /// <see cref="MapTo{TTarget}(Enum, TTarget, bool)"/> or <see cref="TryMapTo{TTarget}(Enum, bool, out TTarget)"/>.
        /// </para>
        /// </remarks>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="defaultValue">The default value if no match is found, or <see langword="null"/> to throw on mismatch.</param>
        /// <returns>The matched target enum value, or <paramref name="defaultValue"/>.</returns>
        /// <exception cref="InvalidOperationException">Thrown when no matching name is found and <paramref name="defaultValue"/> is <see langword="null"/>.</exception>
        public TTarget MapTo<TTarget>(TTarget? defaultValue = null)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            if (TryMapByName<TTarget>(source, ignoreCase: true, out var result))
            {
                return result;
            }

            return defaultValue ?? throw CannotMap<TTarget>(source);
        }

        /// <summary>
        /// Maps the current enum value to a target enum type by matching the name,
        /// or returns <paramref name="defaultValue"/> if no matching name is found.
        /// </summary>
        /// <remarks>
        /// <para>
        /// The target type is inferred from <paramref name="defaultValue"/>, so
        /// <c>status.MapTo(ApiStatus.Unknown)</c> needs no type argument. Use
        /// <see cref="MapTo{TTarget}(Enum, TTarget?)"/> without a default to throw on a mismatch instead.
        /// </para>
        /// <para>
        /// A value that isn't defined in its own enum, such as <c>(PetType)99</c>, has no name, so it has no match,
        /// even when <typeparamref name="TTarget"/> has a member with that number.
        /// A <see langword="default"/> literal, as in <c>MapTo&lt;ApiStatus&gt;(default)</c>, is
        /// <c>default(ApiStatus)</c> here, not a missing default.
        /// </para>
        /// </remarks>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="defaultValue">The value to return when no matching name is found.</param>
        /// <param name="ignoreCase">if set to <see langword="true" /> (the default), names that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
        /// <returns>The matched target enum value, or <paramref name="defaultValue"/>.</returns>
        public TTarget MapTo<TTarget>(
            TTarget defaultValue,
            bool ignoreCase = true)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            return TryMapByName<TTarget>(source, ignoreCase, out var result)
                ? result
                : defaultValue;
        }

        /// <summary>
        /// Tries to map the current enum value to a target enum type by matching the name (case-insensitive).
        /// Unlike <see cref="MapTo{TTarget}(Enum, TTarget?)"/>, this method never throws — it returns <see langword="false"/> when no match is found.
        /// </summary>
        /// <remarks>
        /// A value that isn't defined in its own enum, such as <c>(PetType)99</c>, has no name, so it has no match,
        /// even when <typeparamref name="TTarget"/> has a member with that number.
        /// To require an exact match, use <see cref="TryMapTo{TTarget}(Enum, bool, out TTarget)"/>.
        /// </remarks>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="result">
        /// When this method returns <see langword="true"/>, the matched target value; otherwise, the default value of <typeparamref name="TTarget"/>.
        /// </param>
        /// <returns><see langword="true"/> if a matching named value was found in <typeparamref name="TTarget"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryMapTo<TTarget>(out TTarget result)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            return TryMapByName(source, ignoreCase: true, out result);
        }

        /// <summary>
        /// Tries to map the current enum value to a target enum type by matching the name, comparing case as
        /// <paramref name="ignoreCase"/> says. It never throws — it returns <see langword="false"/> when no match is found.
        /// </summary>
        /// <remarks>
        /// A value that isn't defined in its own enum, such as <c>(PetType)99</c>, has no name, so it has no match,
        /// even when <typeparamref name="TTarget"/> has a member with that number.
        /// </remarks>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="ignoreCase">if set to <see langword="true" />, names that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
        /// <param name="result">
        /// When this method returns <see langword="true"/>, the matched target value; otherwise, the default value of <typeparamref name="TTarget"/>.
        /// </param>
        /// <returns><see langword="true"/> if a matching named value was found in <typeparamref name="TTarget"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryMapTo<TTarget>(
            bool ignoreCase,
            out TTarget result)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            return TryMapByName(source, ignoreCase, out result);
        }
    }

    /// <param name="source">The collection of enum values to map.</param>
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
        /// A value that isn't defined in its own enum has no name, so it has no match and throws.
        /// To require an exact match, use <see cref="MapTo{TTarget}(IEnumerable, bool, IEnumerable{TTarget})"/>.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a value has no matching name in <typeparamref name="TTarget"/>.</exception>
        public List<TTarget> MapTo<TTarget>(
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
            => source.MapTo(ignoreCase: true, excluded);

        /// <summary>
        /// Maps each enum value in the collection to the target enum type by name, comparing case as
        /// <paramref name="ignoreCase"/> says, in source order.
        /// </summary>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="ignoreCase">if set to <see langword="true" />, names that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
        /// <param name="excluded">
        /// Target values to leave out of the result, such as <c>Unknown</c> or <c>None</c>.
        /// <see langword="null"/> or empty leaves nothing out.
        /// </param>
        /// <returns>A new list with the mapped values, in source order.</returns>
        /// <remarks>
        /// Every item must be an enum value. Duplicates in the source are kept. The result is built when the method is
        /// called, so a value with no match throws here and not when the result is enumerated, even when
        /// <paramref name="excluded"/> is given. A value that isn't defined in its own enum has no name, so it has no
        /// match and throws.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a value has no matching name in <typeparamref name="TTarget"/>.</exception>
        public List<TTarget> MapTo<TTarget>(
            bool ignoreCase,
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            var excludedSet = excluded is null ? null : new HashSet<TTarget>(excluded);
            var result = new List<TTarget>();

            foreach (var item in source)
            {
                var value = AsEnum(item, nameof(source));
                if (!TryMapByName<TTarget>(value, ignoreCase, out var mapped))
                {
                    throw CannotMap<TTarget>(value);
                }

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
        /// A value that isn't defined in its own enum has no name, so it has no match and is left out.
        /// To require an exact match, use <see cref="MapToOrSkip{TTarget}(IEnumerable, bool, IEnumerable{TTarget})"/>.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        public List<TTarget> MapToOrSkip<TTarget>(
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
            => source.MapToOrSkip(ignoreCase: true, excluded);

        /// <summary>
        /// Maps each enum value in the collection to the target enum type by name, comparing case as
        /// <paramref name="ignoreCase"/> says, in source order, and leaves out values with no matching name.
        /// </summary>
        /// <typeparam name="TTarget">The target enum type.</typeparam>
        /// <param name="ignoreCase">if set to <see langword="true" />, names that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
        /// <param name="excluded">
        /// Target values to leave out of the result, such as <c>Unknown</c> or <c>None</c>.
        /// <see langword="null"/> or empty leaves nothing out.
        /// </param>
        /// <returns>A new list with the values that matched, in source order.</returns>
        /// <remarks>
        /// Every item must be an enum value. Duplicates in the source are kept. This method never throws for a value
        /// with no match. A value that isn't defined in its own enum has no name, so it has no match and is left out.
        /// </remarks>
        /// <exception cref="ArgumentNullException">Thrown when the source collection is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException">Thrown when an item in the collection is <see langword="null"/> or not an enum value.</exception>
        public List<TTarget> MapToOrSkip<TTarget>(
            bool ignoreCase,
            IEnumerable<TTarget>? excluded = null)
            where TTarget : struct, Enum
        {
            ArgumentNullException.ThrowIfNull(source);

            var excludedSet = excluded is null ? null : new HashSet<TTarget>(excluded);
            var result = new List<TTarget>();

            foreach (var item in source)
            {
                if (TryMapByName<TTarget>(AsEnum(item, nameof(source)), ignoreCase, out var mapped) &&
                    (excludedSet is null || !excludedSet.Contains(mapped)))
                {
                    result.Add(mapped);
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Parses the name of <paramref name="source"/> as a <typeparamref name="TTarget"/> value, by the rule of
    /// <see cref="EnumNameLookup{TEnum}"/>. A value that isn't defined in its own enum has no name:
    /// <see cref="Enum.ToString()"/> gives its number, such as "99" or "-5", which is no name, so it never maps.
    /// </summary>
    private static bool TryMapByName<TTarget>(
        Enum source,
        bool ignoreCase,
        out TTarget result)
        where TTarget : struct, Enum
    {
        if (EnumNameLookup<TTarget>.TryParseNames(source.ToString(), ignoreCase, out result) &&
            Enum.IsDefined(typeof(TTarget), result))
        {
            return true;
        }

        result = default;
        return false;
    }

    private static InvalidOperationException CannotMap<TTarget>(Enum source)
        => new($"Cannot map '{source}' from {source.GetType().Name} to {typeof(TTarget).Name}.");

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
        Enum enumeration,
        Func<T, TExpected> expression)
        where T : Attribute
    {
        ArgumentNullException.ThrowIfNull(enumeration);

        ArgumentNullException.ThrowIfNull(expression);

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