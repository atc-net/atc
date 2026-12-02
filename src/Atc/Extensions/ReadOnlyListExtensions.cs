// ReSharper disable once CheckNamespace
namespace System.Collections.Generic;

[ExcludeFromCodeCoverage]
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class ReadOnlyListExtensions
{
    extension(IReadOnlyList<string> list)
    {
        public IEnumerable<IEnumerable<string>> GetUniqueCombinations()
        {
            if (list is null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return GetPowerSet(list).Where(subset => subset.Any());
        }

        public IEnumerable<string> GetUniqueCombinationsAsCommaSeparated()
        {
            if (list is null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            return GetPowerSet(list)
                .Select(subset => string.Join(",", subset.ToArray()))
                .Where(x => x.Length > 0)
                .ToList();
        }
    }

    extension<T>(IReadOnlyList<T> list)
    {
        public IEnumerable<IEnumerable<T>> GetPowerSet()
        {
            if (list is null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            if (list.Count >= 31)
            {
                throw new ArgumentOutOfRangeException(nameof(list), $"Cannot compute a power set for a list with {list.Count} elements; the bitmask overflows int at 31.");
            }

            return from m in Enumerable.Range(0, 1 << list.Count)
                select
                    from i in Enumerable.Range(0, list.Count)
                    where (m & (1 << i)) != 0
                    select list[i];
        }
    }
}