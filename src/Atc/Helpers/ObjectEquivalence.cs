namespace Atc.Helpers;

/// <summary>
/// Compares two object graphs property by property, for <c>IsEquivalentTo</c> and <c>GetChangedPropertyNames</c>.
/// </summary>
internal static class ObjectEquivalence
{
    /// <summary>
    /// How deep the comparison goes before it gives up; it protects against getters that return a new object
    /// on every read, which the cycle check cannot see.
    /// </summary>
    public const int MaxDepth = 64;

    private static readonly ConcurrentDictionary<Type, Member[]> MemberCache = new();

    public static List<string> GetDifferences(
        object? first,
        object? second,
        IEnumerable<string>? excludePropertyNames,
        bool stopAtFirst)
    {
        var context = new Context(excludePropertyNames, stopAtFirst, startDepth: 0);
        Compare(first, second, string.Empty, context);
        return context.Differences;
    }

    private static void Compare(
        object? first,
        object? second,
        string path,
        Context context)
    {
        if (context.IsDone ||
            ReferenceEquals(first, second))
        {
            return;
        }

        if (first is null ||
            second is null ||
            first.GetType() != second.GetType())
        {
            context.Add(path);
            return;
        }

        var type = first.GetType();
        if (TryCompareAsValue(first, second, type, path, context))
        {
            return;
        }

        if (!context.Enter(first, second, path))
        {
            // Already comparing this pair further up: a cycle. Its differences are reported there.
            return;
        }

        try
        {
            switch (first)
            {
                case IDictionary firstDictionary:
                    CompareDictionaries(firstDictionary, (IDictionary)second, path, context);
                    break;
                case IEnumerable firstSequence when IsSet(type):
                    CompareSets(firstSequence, (IEnumerable)second, path, context);
                    break;
                case IEnumerable firstSequence:
                    CompareSequences(firstSequence, (IEnumerable)second, path, context);
                    break;
                default:
                    CompareProperties(first, second, type, path, context);
                    break;
            }
        }
        finally
        {
            context.Exit(first, second);
        }
    }

    private static bool TryCompareAsValue(
        object first,
        object second,
        Type type,
        string path,
        Context context)
    {
        bool isEqual;

        if (first is FileSystemInfo firstFileSystemInfo)
        {
            // A file or directory is its path; its properties (such as Root) return new objects on every read.
            isEqual = string.Equals(firstFileSystemInfo.FullName, ((FileSystemInfo)second).FullName, StringComparison.Ordinal);
        }
        else if (IsLeaf(type))
        {
            isEqual = first.Equals(second);
        }
        else
        {
            return false;
        }

        if (!isEqual)
        {
            context.Add(path);
        }

        return true;
    }

    private static void CompareProperties(
        object first,
        object second,
        Type type,
        string path,
        Context context)
    {
        foreach (var member in GetMembers(type))
        {
            var propertyPath = path.Length == 0
                ? member.Name
                : path + "." + member.Name;
            if (context.IsExcluded(member.Name, propertyPath))
            {
                continue;
            }

            var firstRead = member.TryGetValue(first, out var firstValue, out var firstError);
            var secondRead = member.TryGetValue(second, out var secondValue, out var secondError);
            if (firstRead && secondRead)
            {
                Compare(firstValue, secondValue, propertyPath, context);
            }
            else if (firstRead || secondRead || firstError!.GetType() != secondError!.GetType())
            {
                // A getter that throws on one side only, or throws different exceptions, is a difference.
                context.Add(propertyPath);
            }

            if (context.IsDone)
            {
                return;
            }
        }
    }

    private static void CompareSequences(
        IEnumerable first,
        IEnumerable second,
        string path,
        Context context)
    {
        var firstItems = first.Cast<object?>().ToList();
        var secondItems = second.Cast<object?>().ToList();
        if (firstItems.Count != secondItems.Count)
        {
            context.Add(path);
            return;
        }

        for (var i = 0; i < firstItems.Count && !context.IsDone; i++)
        {
            Compare(firstItems[i], secondItems[i], path + "[" + i.ToString(CultureInfo.InvariantCulture) + "]", context);
        }
    }

    private static void CompareSets(
        IEnumerable first,
        IEnumerable second,
        string path,
        Context context)
    {
        var firstItems = first.Cast<object?>().ToList();
        var unmatched = second.Cast<object?>().ToList();
        if (firstItems.Count != unmatched.Count)
        {
            context.Add(path);
            return;
        }

        foreach (var item in firstItems)
        {
            var index = unmatched.FindIndex(x => context.AreEquivalent(item, x));
            if (index < 0)
            {
                context.Add(path);
                return;
            }

            unmatched.RemoveAt(index);
        }
    }

    private static void CompareDictionaries(
        IDictionary first,
        IDictionary second,
        string path,
        Context context)
    {
        foreach (DictionaryEntry entry in first)
        {
            var entryPath = path + "[" + Convert.ToString(entry.Key, CultureInfo.InvariantCulture) + "]";

            if (second.Contains(entry.Key))
            {
                Compare(entry.Value, second[entry.Key], entryPath, context);
            }
            else
            {
                context.Add(entryPath);
            }

            if (context.IsDone)
            {
                return;
            }
        }

        foreach (DictionaryEntry entry in second)
        {
            if (!first.Contains(entry.Key))
            {
                context.Add(path + "[" + Convert.ToString(entry.Key, CultureInfo.InvariantCulture) + "]");

                if (context.IsDone)
                {
                    return;
                }
            }
        }
    }

    private static bool IsLeaf(Type type)
        => type.IsPrimitive ||
           type.IsEnum ||
           type == typeof(string) ||
           type == typeof(decimal) ||
           type == typeof(Uri) ||
           type == typeof(Version) ||
           typeof(Type).IsAssignableFrom(type) ||
           typeof(Delegate).IsAssignableFrom(type) ||
           (string.Equals(type.Namespace, "System", StringComparison.Ordinal) &&
            typeof(IEquatable<>).MakeGenericType(type).IsAssignableFrom(type)) ||
           (!typeof(IEnumerable).IsAssignableFrom(type) && GetMembers(type).Length == 0);

    private static bool IsSet(Type type)
        => Array.Exists(
            type.GetInterfaces(),
            x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(ISet<>));

    private static Member[] GetMembers(Type type)
        => MemberCache.GetOrAdd(
            type,
            x => x
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetMethod is { IsPublic: true } &&
                            p.GetIndexParameters().Length == 0 &&
                            !IsByRefLike(p.PropertyType))
                .OrderBy(p => p.MetadataToken)
                .Cast<MemberInfo>()
                .Concat(x.GetFields(BindingFlags.Public | BindingFlags.Instance).OrderBy(f => f.MetadataToken))
                .Select(m => new Member(m))
                .ToArray());

    private static bool IsByRefLike(Type type)
#if NET
        => type.IsByRefLike;
#else
        => type.GetCustomAttributes(inherit: false)
            .Any(x => string.Equals(x.GetType().FullName, "System.Runtime.CompilerServices.IsByRefLikeAttribute", StringComparison.Ordinal));
#endif

    private sealed class Member
    {
        private readonly PropertyInfo? property;
        private readonly FieldInfo? field;

        public Member(MemberInfo member)
        {
            Name = member.Name;
            property = member as PropertyInfo;
            field = member as FieldInfo;
        }

        public string Name { get; }

        public bool TryGetValue(
            object instance,
            out object? value,
            out Exception? error)
        {
            if (field is not null)
            {
                value = field.GetValue(instance);
                error = null;
                return true;
            }

            try
            {
                value = property!.GetValue(instance);
                error = null;
                return true;
            }
            catch (TargetInvocationException ex)
            {
                // A getter that throws, such as Stream.ReadTimeout on a stream without timeouts.
                value = null;
                error = ex.InnerException ?? ex;
                return false;
            }
        }
    }

    private sealed class Context
    {
        private readonly HashSet<string> excluded;
        private readonly bool stopAtFirst;
        private readonly HashSet<ObjectPair> visiting = new();
        private int depth;

        public Context(
            IEnumerable<string>? excludePropertyNames,
            bool stopAtFirst,
            int startDepth)
        {
            excluded = excludePropertyNames is null
                ? new HashSet<string>(StringComparer.Ordinal)
                : new HashSet<string>(excludePropertyNames.Where(x => !string.IsNullOrEmpty(x)), StringComparer.Ordinal);
            this.stopAtFirst = stopAtFirst;
            depth = startDepth;
        }

        public List<string> Differences { get; } = new();

        public bool IsDone
            => stopAtFirst && Differences.Count > 0;

        public void Add(string path)
            => Differences.Add(path);

        public bool IsExcluded(
            string propertyName,
            string propertyPath)
            => excluded.Contains(propertyName) || excluded.Contains(propertyPath);

        public bool Enter(
            object first,
            object second,
            string path)
        {
            if (!visiting.Add(new ObjectPair(first, second)))
            {
                return false;
            }

            if (++depth > MaxDepth)
            {
                throw new InvalidOperationException(
                    $"The objects are nested more than {MaxDepth} levels deep at '{path}'. A property may return a new object on every read; exclude it from the comparison.");
            }

            return true;
        }

        public void Exit(
            object first,
            object second)
        {
            visiting.Remove(new ObjectPair(first, second));
            depth--;
        }

        public bool AreEquivalent(
            object? first,
            object? second)
        {
            var probe = new Context(excluded, stopAtFirst: true, startDepth: depth);
            Compare(first, second, string.Empty, probe);
            return probe.Differences.Count == 0;
        }
    }

    private readonly struct ObjectPair : IEquatable<ObjectPair>
    {
        private readonly object first;
        private readonly object second;

        public ObjectPair(
            object first,
            object second)
        {
            this.first = first;
            this.second = second;
        }

        public bool Equals(ObjectPair other)
            => ReferenceEquals(first, other.first) && ReferenceEquals(second, other.second);

        public override bool Equals(object? obj)
            => obj is ObjectPair other && Equals(other);

        public override int GetHashCode()
            => (RuntimeHelpers.GetHashCode(first) * 397) ^ RuntimeHelpers.GetHashCode(second);
    }
}