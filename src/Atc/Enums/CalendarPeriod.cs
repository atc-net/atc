// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// Defines a calendar period, used to find where a day, week, month or year starts.
/// </summary>
public enum CalendarPeriod
{
    /// <summary>
    /// A calendar day, starting at midnight.
    /// </summary>
    Day,

    /// <summary>
    /// A calendar week, starting at midnight on a chosen first day of the week.
    /// </summary>
    Week,

    /// <summary>
    /// A calendar month, starting at midnight on the 1st.
    /// </summary>
    Month,

    /// <summary>
    /// A calendar year, starting at midnight on 1 January.
    /// </summary>
    Year,
}