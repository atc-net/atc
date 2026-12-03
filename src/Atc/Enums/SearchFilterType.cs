// ReSharper disable once CheckNamespace
namespace Atc;

/// <summary>
/// What a single-value search filter holds, as found by <see cref="Helpers.SearchQueryHelper.ParseFilter"/>.
/// </summary>
public enum SearchFilterType
{
    /// <summary>
    /// No filter: the value was missing, blank or only wildcards.
    /// </summary>
    None,

    /// <summary>
    /// A GUID, typically matched as an exact identifier.
    /// </summary>
    Identifier,

    /// <summary>
    /// A number, typically matched against numeric columns as well as text.
    /// </summary>
    Number,

    /// <summary>
    /// Any other text.
    /// </summary>
    Text,
}