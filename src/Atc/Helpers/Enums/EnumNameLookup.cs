namespace Atc.Helpers;

/// <summary>
/// Finds the member of <typeparamref name="TEnum"/> that a text stands for, by member name or by value on the wire,
/// with the rule that the Atc enum name helpers share: an exact match wins; when case is ignored, a text that matches
/// members of one value maps to that value, and a text that matches members with different values only in another
/// casing, such as "ok" for <c>Ok</c> and <c>OK</c>, has no match.
/// </summary>
/// <remarks>
/// A member's value on the wire is its <see cref="JsonStringEnumMemberNameAttribute"/> name, else its
/// <see cref="EnumMemberAttribute"/> value, else its member name. Lookup by value on the wire also accepts the member
/// name, but a value on the wire written exactly wins over another member's name.
/// </remarks>
/// <typeparam name="TEnum">The enum type.</typeparam>
[SuppressMessage("Major Code Smell", "S2743:Static fields should not be used in generic types", Justification = "One table per enum type is the point.")]
internal static class EnumNameLookup<TEnum>
    where TEnum : Enum
{
    // Static initializers run in textual order: the members come before the indexes built from them
    private static readonly FieldInfo[] Fields = typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static);
    private static readonly string[] MemberNames = Array.ConvertAll(Fields, x => x.Name);
    private static readonly string[] MemberWireValues = Array.ConvertAll(Fields, GetWireValue);
    private static readonly TEnum[] MemberValues = Array.ConvertAll(Fields, x => (TEnum)x.GetValue(null)!);
    private static readonly NameIndex ByName = new(MemberNames);
    private static readonly NameIndex ByWireValue = new(MemberWireValues, MemberNames);

    /// <summary>
    /// Gets the member names, in declaration order.
    /// </summary>
    public static IReadOnlyList<string> Names => MemberNames;

    /// <summary>
    /// Gets the values on the wire of the members, in declaration order.
    /// </summary>
    public static IReadOnlyList<string> WireValues => MemberWireValues;

    /// <summary>
    /// Gets the values of the members, in declaration order.
    /// </summary>
    public static IReadOnlyList<TEnum> Values => MemberValues;

    /// <summary>
    /// Finds the member with this name.
    /// </summary>
    /// <param name="text">The member name to look up.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, a name that differs in case matches.</param>
    /// <param name="member">The index of the member found, in declaration order.</param>
    /// <returns><see langword="true"/> if <paramref name="text"/> names a member; otherwise, <see langword="false"/>.</returns>
    public static bool TryFindByName(
        string? text,
        bool ignoreCase,
        out int member)
        => ByName.TryFind(text, ignoreCase, out member);

    /// <summary>
    /// Finds the member with this value on the wire, or with this member name.
    /// </summary>
    /// <param name="text">The value on the wire or member name to look up.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, a text that differs in case matches.</param>
    /// <param name="member">The index of the member found, in declaration order.</param>
    /// <returns><see langword="true"/> if <paramref name="text"/> stands for a member; otherwise, <see langword="false"/>.</returns>
    public static bool TryFindByWireValue(
        string? text,
        bool ignoreCase,
        out int member)
        => ByWireValue.TryFind(text, ignoreCase, out member);

    /// <summary>
    /// Gets the value of the member with this value on the wire, or with this member name.
    /// </summary>
    /// <param name="text">The value on the wire or member name to look up.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, a text that differs in case matches.</param>
    /// <param name="value">The value found, or the default value.</param>
    /// <returns><see langword="true"/> if <paramref name="text"/> stands for a member; otherwise, <see langword="false"/>.</returns>
    public static bool TryGetValueByWireValue(
        string? text,
        bool ignoreCase,
        out TEnum value)
    {
        if (ByWireValue.TryFind(text, ignoreCase, out var member))
        {
            value = MemberValues[member];
            return true;
        }

        value = default!;
        return false;
    }

    /// <summary>
    /// Parses a member name, trimmed, or for a <see cref="FlagsAttribute"/> enum a comma-separated list of them.
    /// A number is no name, so it never parses.
    /// </summary>
    /// <param name="value">The text to parse.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, a name that differs in case matches.</param>
    /// <param name="result">The value parsed, or the default value.</param>
    /// <returns><see langword="true"/> if every part of <paramref name="value"/> names a member; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseNames(
        string? value,
        bool ignoreCase,
        out TEnum result)
    {
        result = default!;

        var text = value.TrimToNull();
        if (text is null)
        {
            return false;
        }

        var parts = text.Split(',');
        if (parts.Length == 1)
        {
            if (!ByName.TryFind(text, ignoreCase, out var member))
            {
                return false;
            }

            result = MemberValues[member];
            return true;
        }

        if (!typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return false;
        }

        for (var i = 0; i < parts.Length; i++)
        {
            if (!ByName.TryFind(parts[i].Trim(), ignoreCase, out var member))
            {
                return false;
            }

            parts[i] = MemberNames[member];
        }

        // Every part is now a member name written exactly, so this cannot fail
        result = (TEnum)Enum.Parse(typeof(TEnum), string.Join(",", parts), ignoreCase: false);
        return true;
    }

    private static string GetWireValue(FieldInfo field)
        => field.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name ??
           field.GetCustomAttribute<EnumMemberAttribute>()?.Value ??
           field.Name;

    /// <summary>
    /// The texts of the members, looked up exactly and ignoring case. A text that members with different values
    /// share is ambiguous and has no match.
    /// </summary>
    private sealed class NameIndex
    {
        private const int Ambiguous = -1;

        private readonly Dictionary<string, int> exact = new(StringComparer.Ordinal);
        private readonly Dictionary<string, int> ignoringCase = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Initializes a new instance of the <see cref="NameIndex"/> class.
        /// </summary>
        /// <param name="tiers">
        /// The texts of the members, indexed in declaration order, by precedence: a text written exactly that an
        /// earlier tier has keeps its member there. Ignoring case, the texts of all tiers count alike.
        /// </param>
        public NameIndex(params string[][] tiers)
        {
            foreach (var tier in tiers)
            {
                var earlier = new HashSet<string>(exact.Keys, StringComparer.Ordinal);

                for (var member = 0; member < tier.Length; member++)
                {
                    if (!earlier.Contains(tier[member]))
                    {
                        Add(exact, tier[member], member);
                    }

                    Add(ignoringCase, tier[member], member);
                }
            }
        }

        public bool TryFind(
            string? text,
            bool ignoreCase,
            out int member)
        {
            if (text is not null &&
                (exact.TryGetValue(text, out member) ||
                 (ignoreCase && ignoringCase.TryGetValue(text, out member))))
            {
                // An ambiguous exact text stops here, as it is ambiguous ignoring case too
                return member != Ambiguous;
            }

            member = Ambiguous;
            return false;
        }

        private static void Add(
            Dictionary<string, int> map,
            string text,
            int member)
        {
            if (!map.TryGetValue(text, out var existing))
            {
                map[text] = member;
                return;
            }

            if (existing != Ambiguous &&
                !EqualityComparer<TEnum>.Default.Equals(MemberValues[existing], MemberValues[member]))
            {
                map[text] = Ambiguous;
            }
        }
    }
}