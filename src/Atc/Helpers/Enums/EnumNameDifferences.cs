namespace Atc.Helpers;

/// <summary>
/// The names that two enum types do not share, as found by
/// <see cref="EnumHelper.GetNameDifferences{TSource, TTarget}(bool)"/>, or that a list of values and an enum type
/// do not share, as found by <see cref="EnumHelper.GetNameDifferences{TSource, TTarget}(IEnumerable{TSource}, bool)"/>
/// and, by value on the wire, <see cref="EnumHelper.GetWireValueDifferences{TSource, TTarget}(IEnumerable{TSource}, bool)"/>.
/// </summary>
/// <param name="SourceType">
/// The first enum type, or the type of the values compared (such as a generated extensible enum), typically the one
/// values are mapped from.
/// </param>
/// <param name="TargetType">The second enum type, typically the one values are mapped to.</param>
/// <param name="OnlyInSource">
/// The names of <paramref name="SourceType"/> with no match in <paramref name="TargetType"/>, in declaration order
/// (or in the order of the values compared): the values that cannot be mapped by name from source to target.
/// </param>
/// <param name="OnlyInTarget">
/// The names of <paramref name="TargetType"/> with no match in <paramref name="SourceType"/>: for two enum types, in
/// declaration order, the values that <c>MapTo</c> cannot map back from target to source; for a list of values, the
/// names, or values on the wire, of the members whose value no value maps to.
/// </param>
public sealed record EnumNameDifferences(
    Type SourceType,
    Type TargetType,
    IReadOnlyList<string> OnlyInSource,
    IReadOnlyList<string> OnlyInTarget)
{
    /// <summary>
    /// Gets a value indicating whether either enum has a name the other lacks.
    /// </summary>
    public bool HasDifferences
        => OnlyInSource.Count > 0 || OnlyInTarget.Count > 0;

    /// <summary>
    /// Describes the differences, for use as an assertion message.
    /// </summary>
    /// <returns>
    /// For example "Only in PetType: None. Only in ApiPetType: Unknown.", or a sentence saying the names match.
    /// </returns>
    public override string ToString()
    {
        if (!HasDifferences)
        {
            return $"{SourceType.Name} and {TargetType.Name} have the same names.";
        }

        var parts = new List<string>(2);

        if (OnlyInSource.Count > 0)
        {
            parts.Add($"Only in {SourceType.Name}: {string.Join(", ", OnlyInSource)}.");
        }

        if (OnlyInTarget.Count > 0)
        {
            parts.Add($"Only in {TargetType.Name}: {string.Join(", ", OnlyInTarget)}.");
        }

        return string.Join(" ", parts);
    }
}