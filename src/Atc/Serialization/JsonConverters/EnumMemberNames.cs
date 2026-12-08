namespace Atc.Serialization.JsonConverters;

/// <summary>
/// The JSON names of the members of <typeparamref name="TEnum"/>, shared by the string-enum converters.
/// A member's name is its <see cref="JsonStringEnumMemberNameAttribute"/> value, else its
/// <see cref="EnumMemberAttribute"/> value, else the member name; reading also accepts the member name, as
/// <see cref="EnumNameLookup{TEnum}"/> finds it.
/// </summary>
/// <typeparam name="TEnum">The enum type.</typeparam>
internal static class EnumMemberNames<TEnum>
    where TEnum : Enum
{
    private static readonly Dictionary<TEnum, string> ValueToName = BuildValueToName();
    private static readonly HashSet<TEnum> ExactNames = BuildExactNames();

    /// <summary>
    /// Finds the member with this JSON name or member name, ignoring case, by the rule of
    /// <see cref="EnumNameLookup{TEnum}"/>: an exact match wins, and a name that members with different values share
    /// in another casing has no match.
    /// </summary>
    /// <param name="name">The JSON name or member name to look up.</param>
    /// <param name="value">The member found, or the default value.</param>
    /// <returns><see langword="true"/> if a member has that name; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetValue(
        string? name,
        out TEnum value)
        => EnumNameLookup<TEnum>.TryGetValueByWireValue(name, ignoreCase: true, out value);

    public static void Write(
        Utf8JsonWriter writer,
        TEnum value,
        JsonSerializerOptions options)
    {
        var enumValue = ValueToName.TryGetValue(value, out var name) ? name : value.ToString();

        // A JsonStringEnumMemberName is the exact JSON name, as in System.Text.Json; other names follow the policy.
        if (ExactNames.Contains(value))
        {
            writer.WriteStringValue(enumValue);
            return;
        }

        writer.WriteStringValue(options.PropertyNamingPolicy == JsonNamingPolicy.CamelCase
            ? enumValue.EnsureFirstCharacterToLower()
            : enumValue.EnsureFirstCharacterToUpper());
    }

    private static HashSet<TEnum> BuildExactNames()
    {
        var set = new HashSet<TEnum>();

        foreach (var field in typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.GetCustomAttribute<JsonStringEnumMemberNameAttribute>() is not null)
            {
                set.Add((TEnum)field.GetValue(null)!);
            }
        }

        return set;
    }

    private static Dictionary<TEnum, string> BuildValueToName()
    {
        var map = new Dictionary<TEnum, string>();

        for (var i = 0; i < EnumNameLookup<TEnum>.Values.Count; i++)
        {
            var value = EnumNameLookup<TEnum>.Values[i];
            if (!map.ContainsKey(value))
            {
                map[value] = EnumNameLookup<TEnum>.WireValues[i];
            }
        }

        return map;
    }
}