namespace Atc.CodeDocumentation.XmlDocument;

internal static class XmlDocumentCommentParser
{
    private static readonly Regex MemberAttributeRegex = new(
        @"(.):(.+)\.([^.()]+)?(\(.+\)|$)",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(5));

    private static readonly Regex ParaTagRegex = new(
        @"<para\s*\/>|<\/para>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex SeeCrefRegex = new(
        @"<see cref=""\w:([^\""]*)""\s*\/>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex ParamRefRegex = new(
        @"<(type)*paramref name=""([^\""]*)""\s*\/>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex CodeTagRegex = new(
        @"<c\b[^>]*>(.*?)<\/c>",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex ExtensionMarkerRegex = new(
        @"^T:(.+\.<G>\$[^.]+)\.<M>\$[^.]+$",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex ExtensionGroupingCrefRegex = new(
        @"^M:(.+\.<G>\$[^.(]+)\.",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    private static readonly Regex TypeNameSuffixRegex = new(
        @"\.(?:.(?!\.))+$",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    internal static XmlDocumentComment?[] ParseXmlComment(
        XDocument xDocument,
        string? namespaceMatch)
    {
        var members = xDocument
            .Descendants("member")
            .ToList();

        var membersByName = new Dictionary<string, XElement>(StringComparer.Ordinal);

        foreach (var member in members)
        {
            var memberName = member.Attribute("name")?.Value;
            if (memberName is not null && !membersByName.ContainsKey(memberName))
            {
                membersByName.Add(memberName, member);
            }
        }

        var receiverParametersByGrouping = CollectExtensionReceiverParameters(membersByName);

        return members
            .Select(memberElement =>
            {
                var attributeValue = memberElement.Attribute("name")?.Value;
                if (attributeValue is null)
                {
                    return null;
                }

                var match = MemberAttributeRegex.Match(attributeValue);
                if (!match.Groups[1].Success)
                {
                    return null;
                }

                var memberType = (MemberType)match.Groups[1].Value[0];
                if (memberType == MemberType.None)
                {
                    return null;
                }

                var className = memberType == MemberType.Type
                    ? match.Groups[2].Value + "." + match.Groups[3].Value
                    : match.Groups[2].Value;

                var x = ResolveInheritDoc(memberElement, membersByName, out var inheritedFrom);
                var receiverParameters = GetReceiverParameters(inheritedFrom, receiverParametersByGrouping);
                var summary = x.ParseElementText("summary", namespaceMatch);
                var returns = x.ParseElementText("returns", namespaceMatch);
                var remarks = x.ParseElementText("remarks", namespaceMatch);

                var code = x.Element("code")?.Value ?? string.Empty;
                if (code.Length > 0)
                {
                    code = TrimCode(code, trimEachLine: true);
                }

                var example = x.Element("example")?.Value ?? string.Empty;
                if (example.Length > 0)
                {
                    example = TrimCode(example, trimEachLine: false);
                }

                var parameters = x
                    .Elements("param")
                    .Select(e => Tuple.Create(e.Attribute("name")?.Value ?? "Unknown", e))
                    .Distinct(new TupleEqualityComparer<string, XElement>())
                    .GroupBy(e => e.Item1, StringComparer.Ordinal)
                    .ToDictionary(g => g.Key, g => g.First().Item2.Value, StringComparer.Ordinal);

                return new XmlDocumentComment
                {
                    MemberType = memberType,
                    ClassName = className,
                    MemberName = match.Groups[3].Value,
                    Summary = summary,
                    Remarks = remarks,
                    Code = code,
                    Example = example,
                    Parameters = parameters,
                    Returns = returns,
                    ParameterSignature = match.Groups[4].Value,
                    ReceiverParameters = receiverParameters,
                };
            })
            .Where(x => x is not null)
            .ToArray();
    }

    /// <summary>
    /// Returns the element that holds a member's documentation. A member with no
    /// <c>summary</c> of its own and an <c>inheritdoc cref</c> to another member in the same file
    /// takes that member's documentation. The compiler writes C# 14 extension-block members this way:
    /// the public method points to a generated <c>&lt;G&gt;$...</c> member that holds the real docs.
    /// </summary>
    private static XElement ResolveInheritDoc(
        XElement member,
        Dictionary<string, XElement> membersByName,
        out string? inheritedFrom)
    {
        inheritedFrom = null;

        if (member.Element("summary") is not null)
        {
            return member;
        }

        var cref = member.Element("inheritdoc")?.Attribute("cref")?.Value;
        if (cref is null || !membersByName.TryGetValue(cref, out var target))
        {
            return member;
        }

        inheritedFrom = cref;
        return target;
    }

    /// <summary>
    /// Collects the receiver <c>param</c> docs of C# 14 extension blocks. The compiler writes each
    /// block's receiver docs on a marker type (<c>T:Class.&lt;G&gt;$X.&lt;M&gt;$Y</c>) inside the grouping
    /// type (<c>&lt;G&gt;$X</c>) that holds the block's members.
    /// </summary>
    private static Dictionary<string, Dictionary<string, string>> CollectExtensionReceiverParameters(
        Dictionary<string, XElement> membersByName)
    {
        var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);

        foreach (var pair in membersByName)
        {
            var match = ExtensionMarkerRegex.Match(pair.Key);
            if (!match.Success)
            {
                continue;
            }

            var grouping = match.Groups[1].Value;
            if (!result.TryGetValue(grouping, out var parameters))
            {
                parameters = new Dictionary<string, string>(StringComparer.Ordinal);
                result.Add(grouping, parameters);
            }

            foreach (var param in pair.Value.Elements("param"))
            {
                var name = param.Attribute("name")?.Value;
                if (name is not null && !parameters.ContainsKey(name))
                {
                    parameters.Add(name, param.Value);
                }
            }
        }

        return result;
    }

    private static Dictionary<string, string>? GetReceiverParameters(
        string? inheritedFrom,
        Dictionary<string, Dictionary<string, string>> receiverParametersByGrouping)
    {
        if (inheritedFrom is null)
        {
            return null;
        }

        var match = ExtensionGroupingCrefRegex.Match(inheritedFrom);
        if (!match.Success)
        {
            return null;
        }

        return receiverParametersByGrouping.TryGetValue(match.Groups[1].Value, out var parameters)
            ? parameters
            : null;
    }

    [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
    private static string TrimCode(
        string code,
        bool trimEachLine)
    {
        var sb = new StringBuilder();
        var sa = code.Split(new[] { '\n' }, StringSplitOptions.None);
        var ei = sa.Length - 1;
        const string lineStartOverheadSpaces = "            ";

        for (var i = 0; i < sa.Length; i++)
        {
            if (i == 0 && sa[i].Length == 0)
            {
                continue;
            }

            if (i == ei && sa[i].TrimExtended().Length == 0)
            {
                continue;
            }

            if (trimEachLine)
            {
                sb.AppendLine(sa[i].TrimExtended());
            }
            else
            {
                sb.AppendLine(sa[i].StartsWith(lineStartOverheadSpaces, StringComparison.Ordinal)
                    ? sa[i][lineStartOverheadSpaces.Length..]
                    : sa[i]);
            }
        }

        var s = sb.ToString();
        var charsToRemove = 0;

        if (s.EndsWith(Environment.NewLine, StringComparison.Ordinal))
        {
            charsToRemove += 2;
        }

        if (s.EndsWith(".", StringComparison.Ordinal))
        {
            charsToRemove++;
        }

        return charsToRemove > 0
            ? s[..^charsToRemove]
            : s;
    }

    [SuppressMessage("Style", "ATC203:Method chains with 2 or more calls should be broken down to separate lines", Justification = "OK")]
    private static string ResolveSeeElement(
        Match m,
        string? ns)
    {
        var typeName = m.Groups[1].Value;

        if (string.IsNullOrWhiteSpace(ns))
        {
            return $"`{typeName}`";
        }

        return typeName.StartsWith(ns, StringComparison.Ordinal)
            ? $"[{typeName}]({TypeNameSuffixRegex.Replace(typeName, me => me.Groups[0].Value.Replace('.', '#').ToLower(GlobalizationConstants.EnglishCultureInfo))})"
            : $"`{typeName}`";
    }

    private static string ParseElementText(
        this XElement x,
        string name,
        string? @namespace)
    {
        var innerXml = x.Element(name)?.ToString();
        if (innerXml is not { Length: > 0 })
        {
            return string.Empty;
        }

        innerXml = innerXml.Replace("<para>", string.Empty, StringComparison.Ordinal);
        innerXml = innerXml.Replace("\r\n", " ", StringComparison.Ordinal);
        innerXml = innerXml.Replace("\n", " ", StringComparison.Ordinal);
        innerXml = innerXml.Replace("\r", " ", StringComparison.Ordinal);
        innerXml = Regex.Replace(innerXml, @$"<\/?{name}>", string.Empty, RegexOptions.None, TimeSpan.FromSeconds(1)).Trim();
        innerXml = ParaTagRegex.Replace(innerXml, Environment.NewLine);
        innerXml = SeeCrefRegex.Replace(innerXml, m => ResolveSeeElement(m, @namespace));
        innerXml = ParamRefRegex.Replace(innerXml, e => $"`{e.Groups[2].Value}`");
        innerXml = CodeTagRegex.Replace(innerXml, e => $"`{e.Groups[1].Value}`");
        innerXml = innerXml.TrimExtended();

        var lines = innerXml
            .Split(new[] { "\r", "\n", "\t" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(y => y.Trim());

        return string.Join("  ", lines);
    }
}