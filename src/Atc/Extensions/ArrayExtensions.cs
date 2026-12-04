// ReSharper disable RedundantArgumentDefaultValue
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the <see cref="Array"/> class.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ArrayExtensions
{
    /// <param name="array">The array to process.</param>
    extension(Array array)
    {
        /// <summary>
        /// Removes duplicate elements from the array.
        /// </summary>
        /// <returns>An array with duplicate elements removed.</returns>
        public Array RemoveDuplicates()
            => ToList(array, SortDirectionType.None, removeDuplicates: true).ToArray();

        /// <summary>
        /// Converts the array to a sorted array, optionally removing duplicates.
        /// </summary>
        /// <param name="sortDirectionType">The sort direction (None, Ascending, or Descending).</param>
        /// <param name="removeDuplicates">If set to <see langword="true"/>, removes duplicate elements.</param>
        /// <returns>A new array with the specified sorting and duplicate removal applied.</returns>
        public Array ToArray(
            SortDirectionType sortDirectionType = SortDirectionType.None,
            bool removeDuplicates = false)
            => ToList(array, sortDirectionType, removeDuplicates).ToArray();

        /// <summary>
        /// Converts the array to a list of strings, optionally sorting and removing duplicates.
        /// </summary>
        /// <param name="sortDirectionType">The sort direction (None, Ascending, or Descending).</param>
        /// <param name="removeDuplicates">If set to <see langword="true"/>, removes duplicate elements.</param>
        /// <returns>A list of strings with the specified sorting and duplicate removal applied.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="array"/> is null.</exception>
        public List<string> ToList(
            SortDirectionType sortDirectionType = SortDirectionType.None,
            bool removeDuplicates = false)
        {
            ArgumentNullException.ThrowIfNull(array);

            var list = new List<string>(array.Length);
            var seen = removeDuplicates ? new HashSet<string>(StringComparer.OrdinalIgnoreCase) : null;

            for (var i = 0; i < array.Length; i++)
            {
                var s = array.GetValue(i)?.ToString() ?? string.Empty;
                if (seen is null || seen.Add(s))
                {
                    list.Add(s);
                }
            }

            return sortDirectionType switch
            {
                SortDirectionType.None => list,
                SortDirectionType.Ascending => list
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .ToList(),
                SortDirectionType.Descending => list
                    .OrderByDescending(x => x, StringComparer.Ordinal)
                    .ToList(),
                _ => throw new SwitchCaseDefaultException(sortDirectionType),
            };
        }
    }
}