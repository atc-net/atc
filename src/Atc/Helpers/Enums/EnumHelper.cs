// ReSharper disable UnreachableSwitchCaseDueToIntegerAnalysis
// ReSharper disable once CheckNamespace
// ReSharper disable LoopCanBeConvertedToQuery
// ReSharper disable ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
namespace Atc.Helpers;

/// <summary>
/// Enumeration Helper: EnumHelper.
/// </summary>
public static class EnumHelper
{
    /// <summary>
    /// Gets the name.
    /// </summary>
    /// <param name="enumeration">The enumeration.</param>
    public static string GetName(Enum enumeration)
    {
        ArgumentNullException.ThrowIfNull(enumeration);
        return enumeration.GetName();
    }

    /// <summary>
    /// Gets the enum value.
    /// </summary>
    /// <remarks>
    /// Like <see cref="Enum.Parse(Type, string, bool)"/>, it accepts a name or a defined numeric value, so "3" gives
    /// the member with the value 3. To accept names only, use <c>ToEnumByNameOrDefault</c> or
    /// <c>TryParseEnumByName</c> on the string.
    /// </remarks>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="ignoreCase">if set to <see langword="true" /> [ignore case].</param>
    /// <returns>If parsed successfully and defined as a valid enum value, the enum value is returned; Otherwise the default value is returned.</returns>
    public static T GetEnumValue<T>(
        string value,
        bool ignoreCase = true)
        where T : Enum
    {
        if (value is null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        if (value.Length == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        var type = typeof(T);
        if (!type.IsEnum)
        {
            throw new UnexpectedTypeException($"Type {type.FullName} is not a enumerated type");
        }

        if (!Enum<T>.TryParse(value, ignoreCase, out var returnedValue))
        {
            return default!;
        }

        return (Enum.IsDefined(type, returnedValue)
            ? returnedValue
            : default)!;
    }

    /// <summary>
    /// Gets the description.
    /// </summary>
    /// <param name="enumeration">The enumeration.</param>
    public static string GetDescription(Enum enumeration)
    {
        ArgumentNullException.ThrowIfNull(enumeration);
        return enumeration.GetDescription();
    }

    /// <summary>
    /// Gets the value from the description.
    /// </summary>
    /// <remarks>
    /// The description is matched case-insensitively against the member names and their localized description,
    /// <see cref="DescriptionAttribute"/>, <see cref="DisplayNameAttribute"/> and <see cref="DisplayAttribute"/>.
    /// Use <see cref="GetValueFromDescription{T}(string, bool)"/> with <c>ignoreCase: false</c> to require an exact match.
    /// </remarks>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="description">The description.</param>
    /// <returns>The associated enumeration value.</returns>
    public static T GetValueFromDescription<T>(string description)
        => GetValueFromDescription<T>(description, ignoreCase: true);

    /// <summary>
    /// Gets the value from the description.
    /// </summary>
    /// <remarks>
    /// The description is matched against the member names and their localized description,
    /// <see cref="DescriptionAttribute"/>, <see cref="DisplayNameAttribute"/> and <see cref="DisplayAttribute"/>.
    /// </remarks>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="description">The description.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, text that differs only in case matches; set it to <see langword="false" /> to require an exact match.</param>
    /// <returns>The associated enumeration value, or the default value of <typeparamref name="T"/> when nothing matches.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="description"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="description"/> is empty.</exception>
    /// <exception cref="UnexpectedTypeException">Thrown when <typeparamref name="T"/> is not an enum type.</exception>
    [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
    public static T GetValueFromDescription<T>(
        string description,
        bool ignoreCase)
    {
        if (description is null)
        {
            throw new ArgumentNullException(nameof(description));
        }

        if (description.Length == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(description));
        }

        var type = typeof(T);
        if (!type.IsEnum)
        {
            throw new UnexpectedTypeException($"Type {type.FullName} is not a enumerated type");
        }

        var comparison = ignoreCase
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        foreach (var fieldInfo in type.GetFields())
        {
            if (fieldInfo.Name.Equals(description, comparison))
            {
                return (T)fieldInfo.GetValue(null)!;
            }

            var localizedDescriptionAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(LocalizedDescriptionAttribute)) as LocalizedDescriptionAttribute;
            if (localizedDescriptionAttribute?.Description is not null &&
                localizedDescriptionAttribute.Description.Equals(description, comparison))
            {
                return (T)fieldInfo.GetValue(null)!;
            }

            var descriptionAttributeOrg = Attribute.GetCustomAttribute(fieldInfo, typeof(DescriptionAttribute)) as DescriptionAttribute;
            if (descriptionAttributeOrg?.Description is not null &&
                descriptionAttributeOrg.Description.Equals(description, comparison))
            {
                return (T)fieldInfo.GetValue(null)!;
            }

            var displayNameAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(DisplayNameAttribute)) as DisplayNameAttribute;
            if (displayNameAttribute?.DisplayName is not null &&
                displayNameAttribute.DisplayName.Equals(description, comparison))
            {
                return (T)fieldInfo.GetValue(null)!;
            }

            var displayAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(DisplayAttribute)) as DisplayAttribute;
            if (displayAttribute?.Description is not null &&
                displayAttribute.Description.Equals(description, comparison))
            {
                return (T)fieldInfo.GetValue(null)!;
            }
        }

        return default!;
    }

    /// <summary>
    /// Converts the enum to array.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="dropDownFirstItemType">Type of the dropdown first item.</param>
    /// <param name="useDescriptionAttribute">if set to <see langword="true" /> [use description attribute].</param>
    /// <param name="includeDefault">if set to <see langword="true" /> [include default].</param>
    /// <param name="sortDirectionType">Type of the sort direction.</param>
    /// <param name="byFlagIncludeBase">if set to <see langword="true" /> [by flag include base].</param>
    /// <param name="byFlagIncludeCombined">if set to <see langword="true" /> [by flag include combined].</param>
    public static Array ConvertEnumToArray(
        Type enumType,
        DropDownFirstItemType dropDownFirstItemType = DropDownFirstItemType.None,
        bool useDescriptionAttribute = false,
        bool includeDefault = true,
        SortDirectionType sortDirectionType = SortDirectionType.None,
        bool byFlagIncludeBase = true,
        bool byFlagIncludeCombined = true)
    {
        var dictionary = ConvertEnumToDictionary(
            enumType,
            dropDownFirstItemType,
            useDescriptionAttribute,
            includeDefault,
            sortDirectionType,
            byFlagIncludeBase,
            byFlagIncludeCombined);

        return dictionary
            .Select(pair => pair.Value)
            .ToArray();
    }

    /// <summary>
    /// Converts the enum to dictionary.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="dropDownFirstItemType">Type of the dropdown first item.</param>
    /// <param name="useDescriptionAttribute">if set to <see langword="true" /> [use description attribute].</param>
    /// <param name="includeDefault">if set to <see langword="true" /> [include default].</param>
    /// <param name="sortDirectionType">Type of the sort direction.</param>
    /// <param name="byFlagIncludeBase">if set to <see langword="true" /> [by flag include base].</param>
    /// <param name="byFlagIncludeCombined">if set to <see langword="true" /> [by flag include combined].</param>
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
    public static Dictionary<int, string> ConvertEnumToDictionary(
        Type enumType,
        DropDownFirstItemType dropDownFirstItemType = DropDownFirstItemType.None,
        bool useDescriptionAttribute = false,
        bool includeDefault = true,
        SortDirectionType sortDirectionType = SortDirectionType.None,
        bool byFlagIncludeBase = true,
        bool byFlagIncludeCombined = true)
    {
        if (enumType is null)
        {
            throw new ArgumentNullException(nameof(enumType));
        }

        if (!enumType.IsEnum)
        {
            throw new UnexpectedTypeException($"Type {enumType.FullName} is not a enumerated type");
        }

        var list = new Dictionary<int, string>();
        var enums = Enum.GetValues(enumType);
        var hasFlagAttribute = enumType.IsDefined(typeof(FlagsAttribute), false);

        foreach (var e in enums)
        {
            var objEnumValue = e;
            if (ShouldEnumValueBeSkipped(objEnumValue, includeDefault, hasFlagAttribute, byFlagIncludeBase, byFlagIncludeCombined))
            {
                continue;
            }

            var value = objEnumValue.ToString() ?? string.Empty;

            if (useDescriptionAttribute)
            {
                var description = ((objEnumValue as Enum)!).GetDescription();
                if (!string.IsNullOrEmpty(description))
                {
                    value = description;
                }
            }

            if (dropDownFirstItemType == DropDownFirstItemType.None)
            {
                if (!list.ContainsKey(Convert.ToInt32(objEnumValue, CultureInfo.InvariantCulture)))
                {
                    list.Add(Convert.ToInt32(objEnumValue, CultureInfo.InvariantCulture), value);
                }
            }
            else if (!list.ContainsKey(Convert.ToInt32(objEnumValue, CultureInfo.InvariantCulture)))
            {
                list.Add(Convert.ToInt32(objEnumValue, CultureInfo.InvariantCulture), value);
            }
        }

        var orderList = sortDirectionType switch
        {
            SortDirectionType.None => list.ToList(),
            SortDirectionType.Ascending => list
                .OrderBy(x => x.Value, StringComparer.Ordinal)
                .ToList(),
            SortDirectionType.Descending => list
                .OrderByDescending(x => x.Value, StringComparer.Ordinal)
                .ToList(),
            _ => throw new SwitchCaseDefaultException(sortDirectionType),
        };

        if (dropDownFirstItemType == DropDownFirstItemType.None || enumType == typeof(DropDownFirstItemType))
        {
            return orderList.ToDictionary(x => x.Key, x => x.Value);
        }

        if (useDescriptionAttribute)
        {
            switch (dropDownFirstItemType)
            {
                case DropDownFirstItemType.None:
                    break;
                case DropDownFirstItemType.Blank:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.Blank, string.Empty));
                    break;
                case DropDownFirstItemType.PleaseSelect:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.PleaseSelect, EnumResources.DropDownFirstItemTypePleaseSelect));
                    break;
                case DropDownFirstItemType.IncludeAll:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.IncludeAll, EnumResources.DropDownFirstItemTypeIncludeAll));
                    break;
                default:
                    throw new SwitchCaseDefaultException(dropDownFirstItemType);
            }
        }
        else
        {
            switch (dropDownFirstItemType)
            {
                case DropDownFirstItemType.None:
                    break;
                case DropDownFirstItemType.Blank:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.Blank, DropDownFirstItemType.Blank.ToString()));
                    break;
                case DropDownFirstItemType.PleaseSelect:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.PleaseSelect, DropDownFirstItemType.PleaseSelect.ToString()));
                    break;
                case DropDownFirstItemType.IncludeAll:
                    orderList.Insert(0, new KeyValuePair<int, string>((int)DropDownFirstItemType.IncludeAll, DropDownFirstItemType.IncludeAll.ToString()));
                    break;
                default:
                    throw new SwitchCaseDefaultException(dropDownFirstItemType);
            }
        }

        return orderList.ToDictionary(x => x.Key, x => x.Value);
    }

    /// <summary>
    /// Builds a read-only map from each defined enum member to its underlying <see cref="int"/> value.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="includeDefault">If set to <see langword="true"/> the <c>0</c>-valued member is included.</param>
    /// <param name="byFlagIncludeBase">For <see cref="FlagsAttribute"/> enums, include the single-bit base values.</param>
    /// <param name="byFlagIncludeCombined">For <see cref="FlagsAttribute"/> enums, include the multi-bit combined values.</param>
    /// <returns>
    /// An <see cref="IReadOnlyDictionary{TKey, TValue}"/> keyed by the typed enum value with its
    /// underlying <see cref="int"/> as the value. Suitable for severity-rank or threshold lookup
    /// tables that previously required a hand-rolled <c>Dictionary&lt;TEnum, int&gt;</c> literal.
    /// </returns>
    public static IReadOnlyDictionary<T, int> ConvertEnumToReadOnlyDictionary<T>(
        bool includeDefault = true,
        bool byFlagIncludeBase = true,
        bool byFlagIncludeCombined = true)
        where T : Enum
    {
        var enumType = typeof(T);
        var hasFlagAttribute = enumType.IsDefined(typeof(FlagsAttribute), inherit: false);

        var map = new Dictionary<T, int>();

        foreach (var raw in Enum.GetValues(enumType))
        {
            if (ShouldEnumValueBeSkipped(
                    raw,
                    includeDefault,
                    hasFlagAttribute,
                    byFlagIncludeBase,
                    byFlagIncludeCombined))
            {
                continue;
            }

            var typed = (T)raw!;
            map[typed] = Convert.ToInt32(typed, GlobalizationConstants.EnglishCultureInfo);
        }

        return map;
    }

    /// <summary>
    /// Converts the enum to dictionary with string key.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="dropDownFirstItemType">Type of the dropdown first item.</param>
    /// <param name="useDescriptionAttribute">if set to <see langword="true" /> [use description attribute].</param>
    /// <param name="includeDefault">if set to <see langword="true" /> [include default].</param>
    /// <param name="sortDirectionType">Type of the sort direction.</param>
    /// <param name="byFlagIncludeBase">if set to <see langword="true" /> [by flag include base].</param>
    /// <param name="byFlagIncludeCombined">if set to <see langword="true" /> [by flag include combined].</param>
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
    public static Dictionary<string, string> ConvertEnumToDictionaryWithStringKey(
        Type enumType,
        DropDownFirstItemType dropDownFirstItemType = DropDownFirstItemType.None,
        bool useDescriptionAttribute = false,
        bool includeDefault = true,
        SortDirectionType sortDirectionType = SortDirectionType.None,
        bool byFlagIncludeBase = true,
        bool byFlagIncludeCombined = true)
    {
        if (enumType is null)
        {
            throw new ArgumentNullException(nameof(enumType));
        }

        if (!enumType.IsEnum)
        {
            throw new UnexpectedTypeException($"Type {enumType.FullName} is not a enumerated type");
        }

        var list = new Dictionary<string, string>(StringComparer.Ordinal);
        var enums = Enum.GetValues(enumType);
        var hasFlagAttribute = enumType.IsDefined(typeof(FlagsAttribute), false);

        foreach (var e in enums)
        {
            var objEnumValue = e;
            if (ShouldEnumValueBeSkipped(objEnumValue, includeDefault, hasFlagAttribute, byFlagIncludeBase, byFlagIncludeCombined))
            {
                continue;
            }

            var value = objEnumValue.ToString()!;

            if (useDescriptionAttribute)
            {
                var description = ((objEnumValue as Enum)!).GetDescription();
                if (!string.IsNullOrEmpty(description))
                {
                    value = description;
                }
            }

            if (dropDownFirstItemType == DropDownFirstItemType.None)
            {
                if (!list.ContainsKey(objEnumValue.ToString()!))
                {
                    list.Add(objEnumValue.ToString()!, value);
                }
            }
            else if (!list.ContainsKey(objEnumValue.ToString()!))
            {
                list.Add(objEnumValue.ToString()!, value);
            }
        }

        var orderList = sortDirectionType switch
        {
            SortDirectionType.None => list.ToList(),
            SortDirectionType.Ascending => list
                .OrderBy(x => x.Value, StringComparer.Ordinal)
                .ToList(),
            SortDirectionType.Descending => list
                .OrderByDescending(x => x.Value, StringComparer.Ordinal)
                .ToList(),
            _ => throw new SwitchCaseDefaultException(sortDirectionType),
        };

        if (dropDownFirstItemType == DropDownFirstItemType.None || enumType == typeof(DropDownFirstItemType))
        {
            return orderList.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        }

        if (useDescriptionAttribute)
        {
            switch (dropDownFirstItemType)
            {
                case DropDownFirstItemType.None:
                    break;
                case DropDownFirstItemType.Blank:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.Blank.ToString(), string.Empty));
                    break;
                case DropDownFirstItemType.PleaseSelect:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.PleaseSelect.ToString(), EnumResources.DropDownFirstItemTypePleaseSelect));
                    break;
                case DropDownFirstItemType.IncludeAll:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.IncludeAll.ToString(), EnumResources.DropDownFirstItemTypeIncludeAll));
                    break;
                default:
                    throw new SwitchCaseDefaultException(dropDownFirstItemType);
            }
        }
        else
        {
            switch (dropDownFirstItemType)
            {
                case DropDownFirstItemType.None:
                    break;
                case DropDownFirstItemType.Blank:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.Blank.ToString(), DropDownFirstItemType.Blank.ToString()));
                    break;
                case DropDownFirstItemType.PleaseSelect:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.PleaseSelect.ToString(), DropDownFirstItemType.PleaseSelect.ToString()));
                    break;
                case DropDownFirstItemType.IncludeAll:
                    orderList.Insert(0, new KeyValuePair<string, string>(DropDownFirstItemType.IncludeAll.ToString(), DropDownFirstItemType.IncludeAll.ToString()));
                    break;
                default:
                    throw new SwitchCaseDefaultException(dropDownFirstItemType);
            }
        }

        return orderList.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Finds the names that two enum types do not share. Use it in a unit test as a safety net for
    /// name-based mapping with <c>MapTo</c>, so adding a value to one enum and not the other fails the
    /// build instead of throwing at run time.
    /// </summary>
    /// <remarks>
    /// Only names are compared, not numeric values, by the rule <c>MapTo</c> follows: leave
    /// <paramref name="ignoreCase"/> set to match how it compares names. A name that matches names of the other enum
    /// that differ only in case, such as <c>ok</c> for <c>Ok</c> and <c>OK</c>, has no match there, as in <c>MapTo</c>.
    /// </remarks>
    /// <example>
    /// <code>
    /// var differences = EnumHelper.GetNameDifferences&lt;PetType, ApiPetType&gt;();
    /// Assert.False(differences.HasDifferences, differences.ToString());
    ///
    /// // When the target may have extra values, check one direction only:
    /// Assert.Empty(differences.OnlyInSource);
    /// </code>
    /// </example>
    /// <typeparam name="TSource">The first enum type, typically the one values are mapped from.</typeparam>
    /// <typeparam name="TTarget">The second enum type, typically the one values are mapped to.</typeparam>
    /// <param name="ignoreCase">if set to <see langword="true" />, names that differ only in case match, as in <c>MapTo</c>.</param>
    /// <returns>The names found in only one of the two enums; both lists are empty when the names match.</returns>
    public static EnumNameDifferences GetNameDifferences<TSource, TTarget>(
        bool ignoreCase = true)
        where TSource : struct, Enum
        where TTarget : struct, Enum
    {
        var sourceNames = Enum.GetNames(typeof(TSource));
        var targetNames = Enum.GetNames(typeof(TTarget));

        return new EnumNameDifferences(
            typeof(TSource),
            typeof(TTarget),
            Array.FindAll(sourceNames, x => !EnumNameLookup<TTarget>.TryFindByName(x, ignoreCase, out _)),
            Array.FindAll(targetNames, x => !EnumNameLookup<TSource>.TryFindByName(x, ignoreCase, out _)));
    }

    /// <summary>
    /// Finds the names that a list of values and an enum type do not share. Use it in a unit test as a safety net
    /// for mapping by name between your own enum and something that is not one, such as an extensible enum generated
    /// by Atc.Rest.Api.SourceGenerator, so a value added on one side and not the other fails the build instead of
    /// falling back at run time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The name of each value is its <see cref="object.ToString"/>: the value on the wire for a generated extensible
    /// enum, the string itself for a string. Duplicates count once, and <see langword="null"/> items are ignored.
    /// The names are matched with the member names of <typeparamref name="TTarget"/> as
    /// <c>ToEnumByNameOrDefault</c> matches them, so it guards a mapping by that method; it doesn't read
    /// <see cref="EnumMemberAttribute"/> or <see cref="JsonStringEnumMemberNameAttribute"/>: for a mapping by
    /// <c>ToEnumByWireValueOrDefault</c>, use
    /// <see cref="GetWireValueDifferences{TSource, TTarget}(IEnumerable{TSource}, bool)"/>.
    /// </para>
    /// <para>
    /// <see cref="EnumNameDifferences.OnlyInSource"/> lists the values with no member in <typeparamref name="TTarget"/>:
    /// they fall back when mapped onto it. <see cref="EnumNameDifferences.OnlyInTarget"/> lists the members whose value
    /// no value maps to, such as your own <c>Unknown</c>.
    /// </para>
    /// <para>
    /// Names are compared case-insensitively by default, as <c>ToEnumByNameOrDefault</c> compares them. When the
    /// mapping passes <c>ignoreCase: false</c>, pass it here too, so <c>online</c> and <c>Online</c> differ here as
    /// they do in the mapping. A value that matches member names that differ only in case, such as <c>ok</c> for
    /// <c>Ok</c> and <c>OK</c>, has no match, as in the mapping.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var differences = EnumHelper.GetNameDifferences&lt;ApiDeviceStatus, DeviceStatus&gt;(ApiDeviceStatus.KnownValues);
    /// Assert.Empty(differences.OnlyInSource);
    /// </code>
    /// </example>
    /// <typeparam name="TSource">The type of the values, typically a generated extensible enum.</typeparam>
    /// <typeparam name="TTarget">The enum type, typically your own enum the values are mapped onto.</typeparam>
    /// <param name="values">The values to compare with the names of <typeparamref name="TTarget"/>, such as the
    /// <c>KnownValues</c> of a generated extensible enum.</param>
    /// <param name="ignoreCase">if set to <see langword="true" /> (the default), names that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
    /// <returns>The names found on only one of the two sides; both lists are empty when the names match.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <see langword="null"/>.</exception>
    public static EnumNameDifferences GetNameDifferences<TSource, TTarget>(
        IEnumerable<TSource> values,
        bool ignoreCase = true)
        where TTarget : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(values);

        return GetValueDifferences<TSource, TTarget>(
            values,
            x => EnumNameLookup<TTarget>.TryParseNames(x, ignoreCase, out var result)
                ? result
                : null,
            EnumNameLookup<TTarget>.Names);
    }

    /// <summary>
    /// Finds the values on the wire that a list of values and an enum type do not share, where the enum carries its
    /// values on the wire with <see cref="EnumMemberAttribute"/> or <see cref="JsonStringEnumMemberNameAttribute"/>.
    /// Use it in a unit test as a safety net for mapping with <c>ToEnumByWireValueOrDefault</c>, such as from an
    /// extensible enum generated by Atc.Rest.Api.SourceGenerator, so a value added on one side and not the other fails
    /// the build instead of falling back at run time.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The value on the wire of each value is its <see cref="object.ToString"/>. Duplicates count once, and
    /// <see langword="null"/> items are ignored. They are matched with <typeparamref name="TTarget"/> exactly as
    /// <c>ToEnumByWireValueOrDefault</c> matches them: by the <see cref="JsonStringEnumMemberNameAttribute"/> name,
    /// else the <see cref="EnumMemberAttribute"/> value, and also the member name, case-insensitively unless
    /// <paramref name="ignoreCase"/> is <see langword="false"/>. A value that matches members with different values
    /// only when case is ignored has no match, as in the mapping.
    /// </para>
    /// <para>
    /// <see cref="EnumNameDifferences.OnlyInSource"/> lists the values with no member in <typeparamref name="TTarget"/>:
    /// they fall back when mapped onto it. <see cref="EnumNameDifferences.OnlyInTarget"/> lists the values on the wire
    /// of the members whose value no value maps to, such as <c>Unknown</c> for your own <c>Unknown</c> member.
    /// </para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var differences = EnumHelper.GetWireValueDifferences&lt;ApiDeviceStatus, DeviceStatus&gt;(ApiDeviceStatus.KnownValues);
    /// Assert.Empty(differences.OnlyInSource);
    /// </code>
    /// </example>
    /// <typeparam name="TSource">The type of the values, typically a generated extensible enum.</typeparam>
    /// <typeparam name="TTarget">The enum type, typically your own enum the values are mapped onto.</typeparam>
    /// <param name="values">The values to compare with the values on the wire of <typeparamref name="TTarget"/>,
    /// such as the <c>KnownValues</c> of a generated extensible enum.</param>
    /// <param name="ignoreCase">if set to <see langword="true" /> (the default), values that differ only in case match; set it to <see langword="false" /> to require an exact match.</param>
    /// <returns>The values on the wire found on only one of the two sides; both lists are empty when they match.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is <see langword="null"/>.</exception>
    public static EnumNameDifferences GetWireValueDifferences<TSource, TTarget>(
        IEnumerable<TSource> values,
        bool ignoreCase = true)
        where TTarget : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(values);

        return GetValueDifferences<TSource, TTarget>(
            values,
            x => EnumNameLookup<TTarget>.TryGetValueByWireValue(x.TrimToNull(), ignoreCase, out var result)
                ? result
                : null,
            EnumNameLookup<TTarget>.WireValues);
    }

    /// <summary>
    /// Retrieves individual flag values from a enum.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="includeDefault">Includes the default '0' value if true.</param>
    /// <returns>A list of individual values.</returns>
    /// <exception cref="InvalidOperationException">Thrown if T is not an enum.</exception>
    public static IList<T> GetIndividualValues<T>(bool includeDefault = true)
        where T : Enum
    {
        if (!typeof(T).IsEnum)
        {
            throw new InvalidOperationException("The generic type parameter must be an enum.");
        }

        return typeof(T).GetCustomAttribute<FlagsAttribute>() is null
            ? GetIndividualValuesFromEnum<T>(includeDefault)
            : GetIndividualValuesFromFlagEnum<T>(includeDefault);
    }

    /// <summary>
    /// Retrieves individual flag values from a flag-based enum.
    /// </summary>
    /// <typeparam name="T">The enum type with <c>[Flags]</c> attribute.</typeparam>
    /// <param name="includeDefault">Includes the default '0' value if true.</param>
    /// <returns>A list of individual flag values.</returns>
    /// <exception cref="InvalidOperationException">Thrown if T is not an enum with the <c>[Flags]</c> attribute.</exception>
    public static IList<T> GetIndividualValuesFromFlagEnum<T>(
        bool includeDefault = true)
        where T : Enum
    {
        if (!typeof(T).IsEnum ||
            typeof(T).GetCustomAttribute<FlagsAttribute>() is null)
        {
            throw new InvalidOperationException("The generic type parameter must be an enum with the [Flags] attribute.");
        }

        var allValues = Enum
            .GetValues(typeof(T))
            .Cast<T>()
            .ToList();

        var individualValues = new List<T>();

        foreach (var value in allValues)
        {
            var valueAsLong = Convert.ToInt64(value, GlobalizationConstants.EnglishCultureInfo);
            if (!includeDefault &&
                valueAsLong == 0)
            {
                continue;
            }

            var bitCount = CountBitsForEnumValue(valueAsLong);

            if (includeDefault)
            {
                if (bitCount is 0 or 1)
                {
                    individualValues.Add(value);
                }
            }
            else
            {
                if (bitCount == 1)
                {
                    individualValues.Add(value);
                }
            }
        }

        return individualValues;
    }

    /// <summary>
    /// Extracts and returns individual flags from a combined flag value.
    /// </summary>
    /// <typeparam name="T">The enum type with <c>[Flags]</c> attribute.</typeparam>
    /// <param name="combinedValue">The aggregate value of flags.</param>
    /// <param name="includeDefault">Includes the default '0' value if true.</param>
    /// <returns>A list of matching individual flags.</returns>
    /// <exception cref="InvalidOperationException">Thrown if T is not an enum with the <c>[Flags]</c> attribute or the combined value is invalid.</exception>
    public static IList<T> GetIndividualValuesByCombinedValueFromFlagEnum<T>(
        T combinedValue,
        bool includeDefault = true)
        where T : Enum
    {
        if (!typeof(T).IsEnum ||
            typeof(T).GetCustomAttribute<FlagsAttribute>() is null)
        {
            throw new InvalidOperationException("The generic type parameter must be an enum with the [Flags] attribute.");
        }

        var combinedValueAsLong = Convert.ToInt64(combinedValue, GlobalizationConstants.EnglishCultureInfo);
        if (CountBitsForEnumValue(combinedValueAsLong) == 1)
        {
            throw new InvalidOperationException("The combined value is invalid.");
        }

        var matchingValues = new List<T>();

        foreach (T value in Enum.GetValues(typeof(T)))
        {
            var valueAsLong = Convert.ToInt64(value, GlobalizationConstants.EnglishCultureInfo);
            if (!includeDefault &&
                valueAsLong == 0)
            {
                continue;
            }

            var bitCount = CountBitsForEnumValue(valueAsLong);

            if ((combinedValueAsLong & valueAsLong) != valueAsLong)
            {
                continue;
            }

            if (includeDefault)
            {
                if (bitCount is 0 or 1)
                {
                    matchingValues.Add(value);
                }
            }
            else
            {
                if (bitCount == 1)
                {
                    matchingValues.Add(value);
                }
            }
        }

        return matchingValues;
    }

    /// <summary>
    /// Retrieves values from a regular (non-flag) enum.
    /// </summary>
    /// <typeparam name="T">The enum type without the <c>[Flags]</c> attribute.</typeparam>
    /// <param name="includeDefault">Includes the default '0' value if true.</param>
    /// <returns>A list of enum values.</returns>
    /// <exception cref="InvalidOperationException">Thrown if T is an enum with the <c>[Flags]</c> attribute.</exception>
    public static IList<T> GetIndividualValuesFromEnum<T>(
        bool includeDefault = true)
        where T : Enum
    {
        if (!typeof(T).IsEnum ||
            typeof(T).GetCustomAttribute<FlagsAttribute>() is not null)
        {
            throw new InvalidOperationException("The generic type parameter must be an enum without the [Flags] attribute.");
        }

        var allValues = Enum
            .GetValues(typeof(T))
            .Cast<T>()
            .ToList();

        var individualValues = new List<T>();

        foreach (var value in allValues)
        {
            var valueAsLong = Convert.ToInt64(value, GlobalizationConstants.EnglishCultureInfo);
            if (!includeDefault &&
                valueAsLong == 0)
            {
                continue;
            }

            individualValues.Add(value);
        }

        return individualValues;
    }

    private static int CountBitsForEnumValue(long value)
    {
        var count = 0;

        while (value != 0)
        {
            count++;
            value &= value - 1; // Clear the least significant bit set.
        }

        return count;
    }

    private static bool ShouldEnumValueBeSkipped(
        object objEnumValue,
        bool includeDefault,
        bool hasFlagAttribute,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
    {
        if (!includeDefault && Convert.ToInt64(objEnumValue, CultureInfo.InvariantCulture) == 0L)
        {
            return true;
        }

        if (!hasFlagAttribute)
        {
            return false;
        }

        var n = Convert.ToInt64(objEnumValue, CultureInfo.InvariantCulture);
        if (!byFlagIncludeBase && n.IsBinarySequence())
        {
            return true;
        }

        if (byFlagIncludeCombined)
        {
            return false;
        }

        if (n.IsBinarySequence())
        {
            return false;
        }

        return !includeDefault || Convert.ToInt64(objEnumValue, CultureInfo.InvariantCulture) != 0L;
    }

    /// <summary>
    /// Compares a list of values with an enum type by a mapping: the values that map to no member, and the texts of
    /// the members whose value no value maps to, each once, in order.
    /// </summary>
    private static EnumNameDifferences GetValueDifferences<TSource, TTarget>(
        IEnumerable<TSource> values,
        Func<string, TTarget?> map,
        IReadOnlyList<string> targetTexts)
        where TTarget : struct, Enum
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var mapped = new HashSet<TTarget>();
        var onlyInSource = new List<string>();

        foreach (var value in values)
        {
            var text = value?.ToString();
            if (text is null ||
                !seen.Add(text))
            {
                continue;
            }

            if (map(text) is { } member)
            {
                mapped.Add(member);
            }
            else
            {
                onlyInSource.Add(text);
            }
        }

        var onlyInTarget = new List<string>();
        var listed = new HashSet<string>(StringComparer.Ordinal);

        for (var i = 0; i < targetTexts.Count; i++)
        {
            if (!mapped.Contains(EnumNameLookup<TTarget>.Values[i]) &&
                listed.Add(targetTexts[i]))
            {
                onlyInTarget.Add(targetTexts[i]);
            }
        }

        return new EnumNameDifferences(
            typeof(TSource),
            typeof(TTarget),
            onlyInSource,
            onlyInTarget);
    }
}