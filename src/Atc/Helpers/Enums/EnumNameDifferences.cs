namespace Atc.Helpers;

/// <summary>
/// The names that two enum types do not share, as found by
/// <see cref="EnumHelper.GetNameDifferences{TSource, TTarget}(bool)"/>.
/// </summary>
/// <param name="SourceType">The first enum type, typically the one values are mapped from.</param>
/// <param name="TargetType">The second enum type, typically the one values are mapped to.</param>
/// <param name="OnlyInSource">
/// The names of <paramref name="SourceType"/> with no match in <paramref name="TargetType"/>, in declaration order:
/// the values that <c>MapTo</c> cannot map from source to target.
/// </param>
/// <param name="OnlyInTarget">
/// The names of <paramref name="TargetType"/> with no match in <paramref name="SourceType"/>, in declaration order:
/// the values that <c>MapTo</c> cannot map back from target to source.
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