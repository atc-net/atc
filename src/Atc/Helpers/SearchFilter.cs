namespace Atc.Helpers;

/// <summary>
/// A single-value search filter, normalized and classified by <see cref="SearchQueryHelper.ParseFilter"/>.
/// </summary>
/// <param name="Type">What the filter holds.</param>
/// <param name="Text">The normalized filter text; <see langword="null"/> when <paramref name="Type"/> is <see cref="SearchFilterType.None"/>.</param>
/// <param name="Identifier">The GUID when <paramref name="Type"/> is <see cref="SearchFilterType.Identifier"/>; otherwise, <see langword="null"/>.</param>
/// <param name="Number">The number when <paramref name="Type"/> is <see cref="SearchFilterType.Number"/>; otherwise, <see langword="null"/>.</param>
public sealed record SearchFilter(
    SearchFilterType Type,
    string? Text,
    Guid? Identifier = null,
    decimal? Number = null);