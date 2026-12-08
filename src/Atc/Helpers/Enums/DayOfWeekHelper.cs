// ReSharper disable once CheckNamespace
namespace Atc.Helpers;

/// <summary>
/// DayOfWeekHelper.
/// </summary>
public static class DayOfWeekHelper
{
    /// <summary>
    /// Gets the description.
    /// </summary>
    /// <param name="dayOfWeek">The day of week.</param>
    /// <param name="culture">The culture.</param>
    public static string GetDescription(
        DayOfWeek dayOfWeek,
        CultureInfo? culture = null)
    {
        string? description = null;

        if (culture is null)
        {
            if (DateTimeFormatInfo.CurrentInfo is not null)
            {
                description = DateTimeFormatInfo.CurrentInfo.GetDayName(dayOfWeek);
            }
        }
        else
        {
            description = culture.DateTimeFormat.GetDayName(dayOfWeek);
        }

        return description?.PascalCase() ?? dayOfWeek.ToString();
    }

    /// <summary>
    /// Gets the descriptions.
    /// </summary>
    /// <param name="culture">The culture.</param>
    public static Dictionary<DayOfWeek, string> GetDescriptions(
        CultureInfo? culture = null)
    {
        var list = new Dictionary<DayOfWeek, string>
        {
            { DayOfWeek.Sunday, GetDescription(DayOfWeek.Sunday, culture) },
            { DayOfWeek.Monday, GetDescription(DayOfWeek.Monday, culture) },
            { DayOfWeek.Tuesday, GetDescription(DayOfWeek.Tuesday, culture) },
            { DayOfWeek.Wednesday, GetDescription(DayOfWeek.Wednesday, culture) },
            { DayOfWeek.Thursday, GetDescription(DayOfWeek.Thursday, culture) },
            { DayOfWeek.Friday, GetDescription(DayOfWeek.Friday, culture) },
            { DayOfWeek.Saturday, GetDescription(DayOfWeek.Saturday, culture) },
        };
        return list;
    }

    /// <summary>
    /// Tries the parse description.
    /// </summary>
    /// <remarks>
    /// The description is matched case-insensitively. Use
    /// <see cref="TryParseDescription(string, bool, out DayOfWeek, CultureInfo)"/> with <c>ignoreCase: false</c> to
    /// require an exact match.
    /// </remarks>
    /// <param name="value">The value.</param>
    /// <param name="dayOfWeek">The day of week.</param>
    /// <param name="culture">The culture.</param>
    public static bool TryParseDescription(
        string value,
        out DayOfWeek dayOfWeek,
        CultureInfo? culture = null)
        => TryParseDescription(value, ignoreCase: true, out dayOfWeek, culture);

    /// <summary>
    /// Tries to parse the localized description of a day of the week, such as "Monday" or "mandag".
    /// </summary>
    /// <param name="value">The description to parse.</param>
    /// <param name="ignoreCase">if set to <see langword="true" />, a description that differs only in case matches; set it to <see langword="false" /> to require an exact match.</param>
    /// <param name="dayOfWeek">When this method returns <see langword="true"/>, the day with that description; otherwise, <see cref="DayOfWeek.Sunday"/>.</param>
    /// <param name="culture">The culture of the descriptions, or <see langword="null"/> for the current UI culture.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is the description of a day; otherwise, <see langword="false"/>.</returns>
    [SuppressMessage("Major Bug", "S1751:Loops with at most one iteration should be refactored", Justification = "OK.")]
    public static bool TryParseDescription(
        string value,
        bool ignoreCase,
        out DayOfWeek dayOfWeek,
        CultureInfo? culture = null)
    {
        dayOfWeek = DayOfWeek.Sunday;

        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var descriptions = GetDescriptions(culture);
        var comparison = ignoreCase
            ? StringComparison.OrdinalIgnoreCase
            : StringComparison.Ordinal;

        foreach (var pair in descriptions.Where(x => x.Value.Equals(value, comparison)))
        {
            dayOfWeek = pair.Key;
            return true;
        }

        return false;
    }
}