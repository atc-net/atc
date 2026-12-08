// ReSharper disable ConditionIsAlwaysTrueOrFalse
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
// ReSharper disable ConvertIfStatementToReturnStatement
// ReSharper disable ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
// ReSharper disable LoopCanBeConvertedToQuery
// ReSharper disable ReplaceSubstringWithRangeIndexer
// ReSharper disable SwitchStatementHandlesSomeKnownEnumValuesWithDefault
// ReSharper disable SwitchStatementMissingSomeEnumCasesNoDefault
// ReSharper disable SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// Extensions for the string class.
/// </summary>
[SuppressMessage("Spacing Rules", "SA1028:Code should not contain trailing whitespace", Justification = "OK - #if")]
[SuppressMessage("Documentation Rules", "SA1625:Element documentation should not be copied and pasted", Justification = "OK - #if")]
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class StringExtensions
{
    private static string CapitalizeWord(string word)
        => InvariantCasingHelper.ToUpper(word[0]) + InvariantCasingHelper.ToLower(word.Substring(1));

    private static void AddWordIfNotEmpty(
        List<string> words,
        StringBuilder currentWord)
    {
        if (currentWord.Length == 0)
        {
            return;
        }

        words.Add(currentWord.ToString());
        currentWord.Clear();
    }

    /// <summary>
    /// The regex expression for split lines.
    /// </summary>
    /// <remarks>
    /// This regex don't use the platform dependent System.Environment.Newline
    /// but instead works for all platforms as Windows, Unix and Mac.
    /// "\r\n" (\u000D\u000A) for Windows
    /// "\n" (\u000A) for Unix
    /// "\r" (\u000D) for Mac
    /// </remarks>
    private static readonly Lazy<Regex> RxSplitLines = new(() => new Regex("\r\n|\n|\r", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(5)));
    private static readonly Lazy<Regex> RxStringFormatParameterSingleTemplatePlaceholder = new(() => new Regex("{.*?}", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(5)));
    private static readonly Lazy<Regex> RxStringFormatParameterDoubleTemplatePlaceholder = new(() => new Regex("{{.*?}}", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(5)));
    private static readonly Lazy<Regex> RxUnderscore = new(() => new Regex(@"_", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxCamelCase = new(() => new Regex(@"[a-z][A-Z]", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxWordCountClean = new(() => new Regex("[^a-zA-Z0-9 ]", RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxWordCountSplit = new(() => new Regex(@"[\S]+", RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxAnsiEscapeSequence = new(() => new Regex(@"\x1B(?:\[[0-?]*[ -/]*[@-~]|\][^\x07\x1B]*(?:\x07|\x1B\\)|[ -/]*[0-~])", RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<MatchEvaluator> SplitCamelCaseString = new(() => m =>
    {
        var x = m.ToString();
        return x[0] + " " + x.Substring(1);
    });

    private static readonly char[] TrimCharsForTryParseVersion = { '[', ']', '(', ')', ',' };

    /// <param name="value">The string to search within.</param>
    extension(string value)
    {
        /// <summary>
        /// Finds all indexes of a pattern within the string.
        /// </summary>
        /// <param name="pattern">The pattern to search for.</param>
        /// <param name="ignoreCaseSensitive">If set to <see langword="true" />, performs case-insensitive matching.</param>
        /// <param name="useEndOfPatternToMatch">If set to <see langword="true" />, returns the index at the end of each pattern match; otherwise returns the start index.</param>
        /// <returns>An array of integers representing all indexes where the pattern was found.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> or <paramref name="pattern"/> is <see langword="null"/>.</exception>
        public int[] IndexersOf(
            string pattern,
            bool ignoreCaseSensitive = true,
            bool useEndOfPatternToMatch = false)
        {
            ArgumentNullException.ThrowIfNull(value);

            ArgumentNullException.ThrowIfNull(pattern);

            var indexes = new List<int>();
            var index = 0;
            while ((index = value.IndexOf(
                       pattern,
                       index,
                       ignoreCaseSensitive ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) != -1)
            {
                if (useEndOfPatternToMatch)
                {
                    indexes.Add(index++ + pattern.Length);
                }
                else
                {
                    indexes.Add(index++);
                }
            }

            return indexes.ToArray();
        }

        /// <summary>
        /// Counts the number of words in the string, excluding special characters.
        /// </summary>
        /// <returns>The count of words in the string, or -1 if the string is <see langword="null"/> or empty.</returns>
        public int WordCount()
        {
            if (string.IsNullOrEmpty(value))
            {
                return -1;
            }

            value = RxWordCountClean.Value.Replace(value, string.Empty);

            return RxWordCountSplit.Value.Matches(value).Count;
        }

        /// <summary>
        /// Extracts the content between the first less-than (&lt;) and greater-than (&gt;) characters if they exist.
        /// </summary>
        /// <returns>The content between &lt; and &gt; characters, or the original string if no such pattern exists.</returns>
        public string GetValueBetweenLessAndGreaterThanCharsIfExist()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var indexStart = value.IndexOf('<', StringComparison.Ordinal);
            if (indexStart == -1)
            {
                return value;
            }

            indexStart++;
            var indexEnd = value.IndexOf('>', StringComparison.Ordinal);
            return indexEnd > indexStart
                ? value.Substring(indexStart, indexEnd - indexStart)
                : value;
        }

        /// <summary>
        /// Counts the unique numeric placeholders in a string format pattern (e.g., {0}, {1}, {2}).
        /// </summary>
        /// <returns>The count of unique numeric placeholders, or -1 if the string is invalid or placeholders are unbalanced.</returns>
        public int GetStringFormatParameterNumericCount()
        {
            if (string.IsNullOrEmpty(value))
            {
                return -1;
            }

            if (!value.IsStringFormatParametersBalanced())
            {
                return -1;
            }

            var parameterIds = new List<int>();
            var sa = value.Split('{');

            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var s in sa)
            {
                if (!s.Contains('}', StringComparison.Ordinal))
                {
                    continue;
                }

                var sas = s.Split('}');

                // ReSharper disable once InvertIf
                if (sas.Length > 0 && int.TryParse(sas[0], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo, out var x))
                {
                    if (!parameterIds.Contains(x))
                    {
                        parameterIds.Add(x);
                    }
                }
                else
                {
                    return -1;
                }
            }

            return parameterIds.Count;
        }

        /// <summary>
        /// Counts the unique literal (non-numeric) placeholders in a string format pattern (e.g., {name}, {value}).
        /// </summary>
        /// <returns>The count of unique literal placeholders, or -1 if the string is invalid or placeholders are unbalanced.</returns>
        public int GetStringFormatParameterLiteralCount()
        {
            if (string.IsNullOrEmpty(value))
            {
                return -1;
            }

            if (!value.IsStringFormatParametersBalanced(false))
            {
                return -1;
            }

            var parameterLiterals = new List<string>();
            var sa = value.Split('{');

            // ReSharper disable once NotAccessedVariable
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var s in sa)
            {
                if (!s.Contains('}', StringComparison.Ordinal))
                {
                    continue;
                }

                var sas = s.Split('}');

                // ReSharper disable once InvertIf
                if (sas.Length > 0 && !int.TryParse(sas[0], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo, out _))
                {
                    if (!parameterLiterals.Contains(sas[0], StringComparer.Ordinal))
                    {
                        parameterLiterals.Add(sas[0]);
                    }
                }
                else
                {
                    return -1;
                }
            }

            return parameterLiterals.Count;
        }

        /// <summary>
        /// Extracts all template placeholders from a string format pattern using curly braces notation.
        /// </summary>
        /// <param name="useDoubleBracket">If set to <see langword="true" />, matches double-bracket placeholders ({{placeholder}}); otherwise matches single-bracket placeholders ({placeholder}).</param>
        /// <returns>A list of all template placeholders found in the string.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public List<string> GetStringFormatParameterTemplatePlaceholders(
            bool useDoubleBracket = true)
        {
            ArgumentNullException.ThrowIfNull(value);

            var matches = useDoubleBracket
                    ? RxStringFormatParameterDoubleTemplatePlaceholder.Value.Matches(value)
                    : RxStringFormatParameterSingleTemplatePlaceholder.Value.Matches(value);

            return (from Match match
                    in matches
                    select match.Value).ToList();
        }

        /// <summary>
        /// Replaces template placeholders in a string with their corresponding values from a dictionary.
        /// </summary>
        /// <param name="replacements">A dictionary mapping placeholder names to their replacement values.</param>
        /// <param name="useDoubleBracket">If set to <see langword="true" />, replaces double-bracket placeholders ({{placeholder}}); otherwise replaces single-bracket placeholders ({placeholder}).</param>
        /// <param name="comparison">The string comparison method used for key matching. Defaults to <see cref="StringComparison.Ordinal"/>.</param>
        /// <returns>The string with all matched placeholders replaced by their corresponding values.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> or <paramref name="replacements"/> is <see langword="null"/>.</exception>
        public string SetStringFormatParameterTemplatePlaceholders(
            IDictionary<string, string> replacements,
            bool useDoubleBracket = true,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(value);

            ArgumentNullException.ThrowIfNull(replacements);

            var placeholders = value.GetStringFormatParameterTemplatePlaceholders(useDoubleBracket: useDoubleBracket);

            if (useDoubleBracket)
            {
                foreach (var pair in replacements)
                {
                    var isPlaceholder = pair.Key.StartsWith("{{", StringComparison.Ordinal) &&
                                        pair.Key.EndsWith("}}", StringComparison.Ordinal);
                    var placeholder = isPlaceholder ? pair.Key : "{{" + pair.Key + "}}";
                    var s = placeholders.Find(x => string.Equals(x, placeholder, comparison))!;

                    if (!string.IsNullOrEmpty(s))
                    {
                        value = value.Replace(s, pair.Value, StringComparison.Ordinal);
                    }
                }
            }
            else
            {
                foreach (var pair in replacements)
                {
                    var isPlaceholder = pair.Key.StartsWith('{') &&
                                        pair.Key.EndsWith('}');
                    var placeholder = isPlaceholder ? pair.Key : '{' + pair.Key + '}';
                    var s = placeholders.Find(x => string.Equals(x, placeholder, comparison))!;

                    if (!string.IsNullOrEmpty(s))
                    {
                        value = value.Replace(s, pair.Value, StringComparison.Ordinal);
                    }
                }
            }

            return value;
        }

        /// <summary>
        /// Determines if the provided string contains specific template patterns based on the specified TemplatePatternType.
        /// </summary>
        /// <param name="templatePatternType">The type of template pattern to look for. Defaults to HardBrackets.</param>
        /// <returns>True if the string contains the specified template pattern; otherwise, false.</returns>
        /// <exception cref="SwitchCaseDefaultException">Thrown when an undefined TemplatePatternType is provided.</exception>
        public bool ContainsTemplatePattern(
            TemplatePatternType templatePatternType = TemplatePatternType.HardBrackets)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            return templatePatternType switch
            {
                TemplatePatternType.None => false,
                TemplatePatternType.SingleHardBrackets => value.Contains('[', StringComparison.Ordinal) &&
                                                          value.Contains(']', StringComparison.Ordinal),
                TemplatePatternType.HardBrackets => value.Contains('[', StringComparison.Ordinal) &&
                                                    value.Contains(']', StringComparison.Ordinal),
                TemplatePatternType.DoubleHardBrackets => value.Contains("[[", StringComparison.Ordinal) &&
                                                          value.Contains("]]", StringComparison.Ordinal),
                TemplatePatternType.SingleCurlyBraces => value.Contains('{', StringComparison.Ordinal) &&
                                                         value.Contains('}', StringComparison.Ordinal),
                TemplatePatternType.CurlyBraces => value.Contains('{', StringComparison.Ordinal) &&
                                                   value.Contains('}', StringComparison.Ordinal),
                TemplatePatternType.DoubleCurlyBraces => value.Contains("{{", StringComparison.Ordinal) &&
                                                         value.Contains("}}", StringComparison.Ordinal),
                TemplatePatternType.All => (value.Contains('[', StringComparison.Ordinal) &&
                                            value.Contains(']', StringComparison.Ordinal)) ||
                                           (value.Contains('{', StringComparison.Ordinal) &&
                                            value.Contains('}', StringComparison.Ordinal)),
                _ => throw new SwitchCaseDefaultException(templatePatternType),
            };
        }

        /// <summary>
        /// Extracts template keys from the provided string based on the specified TemplatePatternType.
        /// </summary>
        /// <param name="templatePatternType">The type of template pattern to use for extraction. Defaults to HardBrackets.</param>
        /// <param name="includeTemplatePattern">Indicates whether to include the template pattern in the returned keys.</param>
        /// <returns>A list of extracted template keys. If no keys are found, an empty list is returned.</returns>
        /// <exception cref="SwitchCaseDefaultException">Thrown when an undefined TemplatePatternType is provided.</exception>
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        public IList<string> GetTemplateKeys(
            TemplatePatternType templatePatternType = TemplatePatternType.HardBrackets,
            bool includeTemplatePattern = false)
        {
            var result = new List<string>();

            if (string.IsNullOrEmpty(value) ||
                templatePatternType == TemplatePatternType.None)
            {
                return result;
            }

            var regexPattern = templatePatternType switch
            {
                TemplatePatternType.SingleHardBrackets => @"\[(.*?)\]",
                TemplatePatternType.DoubleHardBrackets => @"\[\[(.*?)\]\]",
                TemplatePatternType.HardBrackets => @"\[(.*?)\]",
                TemplatePatternType.SingleCurlyBraces => @"\{(.*?)\}",
                TemplatePatternType.DoubleCurlyBraces => @"\{\{(.*?)\}\}",
                TemplatePatternType.CurlyBraces => @"\{(.*?)\}",
                TemplatePatternType.All => @"\[(.*?)\]",
                TemplatePatternType.None => throw new SwitchCaseDefaultException(templatePatternType),
                _ => throw new SwitchCaseDefaultException(templatePatternType),
            };

            var tmpResult = new Regex(
                regexPattern,
                RegexOptions.Multiline | RegexOptions.ExplicitCapture,
                TimeSpan.FromSeconds(1))
                .Matches(value)
                .Select(match => match.Groups[0].Value)
                .ToList();

            if (templatePatternType == TemplatePatternType.All)
            {
                var matches = new Regex(
                    @"\{(.*?)\}",
                    RegexOptions.Multiline | RegexOptions.ExplicitCapture,
                    TimeSpan.FromSeconds(1))
                    .Matches(value);

                tmpResult.AddRange(matches.Select(match => match.Groups[0].Value));
            }

            if (includeTemplatePattern)
            {
                foreach (var str in tmpResult)
                {
                    switch (templatePatternType)
                    {
                        case TemplatePatternType.HardBrackets:
                            result.Add(str.StartsWith("[[", StringComparison.Ordinal)
                                ? str.Replace("]", "]]", StringComparison.Ordinal)
                                : str);
                            break;
                        case TemplatePatternType.CurlyBraces:
                            result.Add(str.StartsWith("{{", StringComparison.Ordinal)
                                ? str.Replace("}", "}}", StringComparison.Ordinal)
                                : str);
                            break;
                        case TemplatePatternType.All:
                            if (str.StartsWith("[[", StringComparison.Ordinal))
                            {
                                result.Add(str.Replace("]", "]]", StringComparison.Ordinal));
                            }
                            else if (str.StartsWith("{{", StringComparison.Ordinal))
                            {
                                result.Add(str.Replace("}", "}}", StringComparison.Ordinal));
                            }
                            else
                            {
                                result.Add(str);
                            }

                            break;
                        default:
                            result.Add(str);
                            break;
                    }
                }
            }
            else
            {
                foreach (var str in tmpResult)
                {
                    switch (templatePatternType)
                    {
                        case TemplatePatternType.SingleHardBrackets:
                            result.Add(str
                                .Replace("[", string.Empty, StringComparison.Ordinal)
                                .Replace("]", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.DoubleHardBrackets:
                            result.Add(str
                                .Replace("[[", string.Empty, StringComparison.Ordinal)
                                .Replace("]]", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.SingleCurlyBraces:
                            result.Add(str
                                .Replace("{", string.Empty, StringComparison.Ordinal)
                                .Replace("}", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.DoubleCurlyBraces:
                            result.Add(str
                                .Replace("{{", string.Empty, StringComparison.Ordinal)
                                .Replace("}}", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.HardBrackets:
                            result.Add(str
                                .Replace("[[", string.Empty, StringComparison.Ordinal)
                                .Replace("]]", string.Empty, StringComparison.Ordinal)
                                .Replace("[", string.Empty, StringComparison.Ordinal)
                                .Replace("]", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.CurlyBraces:
                            result.Add(str
                                .Replace("{{", string.Empty, StringComparison.Ordinal)
                                .Replace("}}", string.Empty, StringComparison.Ordinal)
                                .Replace("{", string.Empty, StringComparison.Ordinal)
                                .Replace("}", string.Empty, StringComparison.Ordinal));
                            break;
                        case TemplatePatternType.All:
                            result.Add(str
                                .Replace("[[", string.Empty, StringComparison.Ordinal)
                                .Replace("]]", string.Empty, StringComparison.Ordinal)
                                .Replace("[", string.Empty, StringComparison.Ordinal)
                                .Replace("]", string.Empty, StringComparison.Ordinal)
                                .Replace("{{", string.Empty, StringComparison.Ordinal)
                                .Replace("}}", string.Empty, StringComparison.Ordinal)
                                .Replace("{", string.Empty, StringComparison.Ordinal)
                                .Replace("}", string.Empty, StringComparison.Ordinal));
                            break;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Gets unique template keys from the input string and counts their occurrences.
        /// </summary>
        /// <param name="templatePatternType">The type of template pattern to match.</param>
        /// <param name="includeTemplatePattern">Determines whether to include the template pattern itself.</param>
        /// <returns>A dictionary where keys are unique template keys, and values are the number of times each
        /// key appears in the input string.</returns>
        public IDictionary<string, int> GetUniqueTemplateKeysWithOccurrence(
            TemplatePatternType templatePatternType = TemplatePatternType.HardBrackets,
            bool includeTemplatePattern = false)
        {
            var templateKeys = value.GetTemplateKeys(
                templatePatternType,
                includeTemplatePattern);

            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var templateKey in templateKeys)
            {
                if (!result.TryAdd(templateKey, 1))
                {
                    result[templateKey]++;
                }
            }

            return result;
        }

        /// <summary>
        /// Replaces a template key in the input string with a specified template value based on the given template pattern type.
        /// </summary>
        /// <param name="templateKey">The template key to be replaced.</param>
        /// <param name="templateValue">The value to replace the template key with.</param>
        /// <param name="templatePatternType">The type of template pattern to match in the input string.</param>
        /// <returns>The modified input string with the template key replaced by the template value.</returns>
        public string ReplaceTemplateKeyWithValue(
            string templateKey,
            string templateValue,
            TemplatePatternType templatePatternType = TemplatePatternType.HardBrackets)
        {
            if (string.IsNullOrEmpty(value) ||
                templatePatternType == TemplatePatternType.None)
            {
                return value;
            }

            switch (templatePatternType)
            {
                case TemplatePatternType.SingleHardBrackets:
                    return value.Replace($"[{templateKey}]", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.DoubleHardBrackets:
                    return value.Replace($"[[{templateKey}]]", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.SingleCurlyBraces:
                    return value.Replace($"{{{templateKey}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.DoubleCurlyBraces:
                    return value.Replace($"{{{{{templateKey}}}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.HardBrackets:
                    value = value.Replace($"[[{templateKey}]]", templateValue, StringComparison.OrdinalIgnoreCase);
                    return value.Replace($"[{templateKey}]", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.CurlyBraces:
                    value = value.Replace($"{{{{{templateKey}}}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                    return value.Replace($"{{{templateKey}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                case TemplatePatternType.All:
                    value = value.Replace($"[[{templateKey}]]", templateValue, StringComparison.OrdinalIgnoreCase);
                    value = value.Replace($"[{templateKey}]", templateValue, StringComparison.OrdinalIgnoreCase);
                    value = value.Replace($"{{{{{templateKey}}}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                    return value.Replace($"{{{templateKey}}}", templateValue, StringComparison.OrdinalIgnoreCase);
                default:
                    throw new SwitchCaseDefaultException(templatePatternType);
            }
        }

        /// <summary>
        /// Replaces multiple template keys in the input string with their corresponding template values
        /// based on the given template pattern type and a dictionary of key-value pairs.
        /// </summary>
        /// <param name="templateKeyValues">A dictionary of key-value pairs where keys are template keys
        /// and values are the replacements for those keys.</param>
        /// <param name="templatePatternType">The type of template pattern to match in the input string.</param>
        /// <returns>The modified input string with template keys replaced by their corresponding template values.</returns>
        public string ReplaceTemplateKeysWithValues(
            IDictionary<string, string> templateKeyValues,
            TemplatePatternType templatePatternType = TemplatePatternType.HardBrackets)
        {
            if (string.IsNullOrEmpty(value) ||
                templateKeyValues is null ||
                templatePatternType == TemplatePatternType.None)
            {
                return value;
            }

            foreach (var templateKeyValue in templateKeyValues)
            {
                value = value.ReplaceTemplateKeyWithValue(
                    templateKeyValue.Key,
                    templateKeyValue.Value,
                    templatePatternType);
            }

            return value;
        }

        /// <summary>
        /// Parses a string in ISO 8601 format to a <see cref="DateTime"/> object.
        /// </summary>
        /// <returns>A <see cref="DateTime"/> object representing the parsed date.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        /// <exception cref="FormatException">Thrown when the string is not in valid ISO 8601 format.</exception>
        public DateTime ParseDateFromIso8601()
        {
            ArgumentNullException.ThrowIfNull(value);

            if (TryParseDateFromIso8601(value, out var dateTime))
            {
                return dateTime;
            }

            throw new FormatException("Invalid ISO8601 format");
        }

        /// <summary>
        /// Attempts to parse a string in ISO 8601 format to a <see cref="DateTime"/> object.
        /// </summary>
        /// <param name="dateTime">When this method returns, contains the <see cref="DateTime"/> object if parsing succeeded; otherwise, the default value.</param>
        /// <returns><see langword="true"/> if the string was successfully parsed; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public bool TryParseDateFromIso8601(out DateTime dateTime)
        {
            ArgumentNullException.ThrowIfNull(value);

            return DateTime.TryParseExact(
                value,
                GlobalizationConstants.DateTimeIso8601,
                GlobalizationConstants.EnglishCultureInfo,
                DateTimeStyles.None,
                out dateTime);
        }

        /// <summary>
        /// Attempts to parse a string to a <see cref="DateTime"/> object using the English culture.
        /// </summary>
        /// <param name="dateTime">When this method returns, contains the <see cref="DateTime"/> object if parsing succeeded; otherwise, <see cref="DateTime.MinValue"/>.</param>
        /// <returns><see langword="true"/> if the string was successfully parsed; otherwise, <see langword="false"/>.</returns>
        public bool TryParseDate(out DateTime dateTime)
            => TryParseDate(value, out dateTime, GlobalizationConstants.EnglishCultureInfo);

        /// <summary>
        /// Attempts to parse a string to a <see cref="DateTime"/> object using the specified culture and styles.
        /// </summary>
        /// <param name="dateTime">When this method returns, contains the <see cref="DateTime"/> object if parsing succeeded; otherwise, <see cref="DateTime.MinValue"/>.</param>
        /// <param name="cultureInfo">The culture-specific format information.</param>
        /// <param name="dateTimeStyles">The style elements that can be present in the input string. Defaults to <see cref="DateTimeStyles.None"/>.</param>
        /// <returns><see langword="true"/> if the string was successfully parsed; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
        public bool TryParseDate(
            out DateTime dateTime,
            CultureInfo cultureInfo,
            DateTimeStyles dateTimeStyles = DateTimeStyles.None)
        {
            ArgumentNullException.ThrowIfNull(value);

            dateTime = DateTime.MinValue;
            return !string.IsNullOrEmpty(value) &&
                   DateTime.TryParse(value, cultureInfo, dateTimeStyles, out dateTime);
        }

        /// <summary>
        /// Attempts to parse a string into a <see cref="Version"/> object.
        /// Handles input with brackets or braces and varying number of version components.
        /// </summary>
        /// <param name="version">When this method returns, contains the <see cref="Version"/> object if parsing succeeded, or a default version if parsing failed.</param>
        /// <returns><see langword="true" /> if the string was successfully parsed; otherwise, <see langword="false" />.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> is <c>null</c>.</exception>
        [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
        public bool TryParseVersion(out Version version)
        {
            ArgumentNullException.ThrowIfNull(value);

            version = new Version();

            if (value.IndexOfAny(TrimCharsForTryParseVersion) != -1)
            {
                value = value
                    .TrimStart('[').TrimEnd(']')
                    .TrimStart('(').TrimEnd(')')
                    .Trim(',');
            }

            var segments = value.Split('.');
            if (segments.Length is > 4 or 0)
            {
                return false;
            }

            try
            {
                var major = segments.Length > 0 ? int.Parse(segments[0], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo) : 0;
                var minor = segments.Length > 1 ? int.Parse(segments[1], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo) : 0;
                var build = segments.Length > 2 ? int.Parse(segments[2], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo) : 0;
                var revision = segments.Length > 3 ? int.Parse(segments[3], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo) : 0;
                version = new Version(major, minor, build, revision);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Encodes the <paramref name="value"/> to Base64 in UTF8.
        /// </summary>
        public string Base64Encode()
            => value.Base64Encode(Encoding.UTF8);

        /// <summary>
        /// Encodes the <paramref name="value"/> to Base64 using the specified <paramref name="encoding"/>.
        /// </summary>
        /// <param name="encoding">The encoding.</param>
        public string Base64Encode(Encoding encoding)
        {
            ArgumentNullException.ThrowIfNull(encoding);

            return Convert.ToBase64String(encoding.GetBytes(value));
        }

        /// <summary>
        /// Sorts letters in the string alphabetically.
        /// </summary>
        /// <returns>The string sorted alphabetically.</returns>
        public string Alphabetize()
        {
            if (!value.IsAlphaNumericOnly())
            {
                return value;
            }

            // 1.
            // Convert to char array.
            var charArray = value.ToCharArray();

            // 2.
            // Sort letters.
            Array.Sort(charArray);

            // 3.
            // Return modified string.
            return new string(charArray);
        }

        /// <summary>
        /// Normalizes the accents.
        /// </summary>
        /// <returns>The string that is normalize for accent-letter.</returns>
        public string NormalizeAccents()
            => NormalizeAccents(value, LetterAccentType.All, decode: true, forLower: true, forUpper: true);

        /// <summary>
        /// Normalizes the accents.
        /// </summary>
        /// <param name="letterAccentType">Type of the letter accent.</param>
        /// <param name="decode">if set to <see langword="true" /> [decode].</param>
        /// <param name="forLower">if set to <see langword="true" /> [for lower].</param>
        /// <param name="forUpper">if set to <see langword="true" /> [for upper].</param>
        /// <returns>The string that is normalize for accent-letter.</returns>
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
        public string NormalizeAccents(
            LetterAccentType letterAccentType,
            bool decode,
            bool forLower,
            bool forUpper)
        {
            //// http://symbolcodes.tlt.psu.edu/web/codehtml.html
            ////-------------------------------------------------------------
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            if (decode)
            {
                if (forLower)
                {
                    // ReSharper disable once SwitchStatementMissingSomeCases
                    switch (letterAccentType)
                    {
                        case LetterAccentType.Grave:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode: true, forLower: true, forUpper);
                            break;
                        case LetterAccentType.Acute:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode: true, forLower: true, forUpper);
                            break;
                        case LetterAccentType.Circumflex:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode: true, forLower: true, forUpper);
                            break;
                        case LetterAccentType.Tilde:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode: true, forLower: true, forUpper);
                            break;
                        case LetterAccentType.Umlaut:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode: true, forLower: true, forUpper);
                            break;
                        case LetterAccentType.All:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode: true, forLower: true, forUpper);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode: true, forLower: true, forUpper);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode: true, forLower: true, forUpper);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode: true, forLower: true, forUpper);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode: true, forLower: true, forUpper);
                            break;
                        default:
                            throw new SwitchCaseDefaultException(letterAccentType);
                    }
                }

                if (forUpper)
                {
                    // ReSharper disable once SwitchStatementMissingSomeCases
                    switch (letterAccentType)
                    {
                        case LetterAccentType.Grave:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode: true, forLower, forUpper: true);
                            break;
                        case LetterAccentType.Acute:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode: true, forLower, forUpper: true);
                            break;
                        case LetterAccentType.Circumflex:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode: true, forLower, forUpper: true);
                            break;
                        case LetterAccentType.Tilde:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode: true, forLower, forUpper: true);
                            break;
                        case LetterAccentType.Umlaut:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode: true, forLower, forUpper: true);
                            break;
                        case LetterAccentType.All:
                            value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode: true, forLower, forUpper: true);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode: true, forLower, forUpper: true);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode: true, forLower, forUpper: true);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode: true, forLower, forUpper: true);
                            value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode: true, forLower, forUpper: true);
                            break;
                        default:
                            throw new SwitchCaseDefaultException(letterAccentType);
                    }
                }
            }

            if (forLower)
            {
                // ReSharper disable once SwitchStatementMissingSomeCases
                switch (letterAccentType)
                {
                    case LetterAccentType.Grave:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode, forLower: true, forUpper);
                        break;
                    case LetterAccentType.Acute:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode, forLower: true, forUpper);
                        break;
                    case LetterAccentType.Circumflex:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode, forLower: true, forUpper);
                        break;
                    case LetterAccentType.Tilde:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode, forLower: true, forUpper);
                        break;
                    case LetterAccentType.Umlaut:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode, forLower: true, forUpper);
                        break;
                    case LetterAccentType.All:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode, forLower: true, forUpper);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode, forLower: true, forUpper);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode, forLower: true, forUpper);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode, forLower: true, forUpper);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode, forLower: true, forUpper);
                        break;
                    default:
                        throw new SwitchCaseDefaultException(letterAccentType);
                }
            }

            // ReSharper disable once InvertIf
            if (forUpper)
            {
                // ReSharper disable once SwitchStatementMissingSomeCases
                switch (letterAccentType)
                {
                    case LetterAccentType.Grave:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode, forLower, forUpper: true);
                        break;
                    case LetterAccentType.Acute:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode, forLower, forUpper: true);
                        break;
                    case LetterAccentType.Circumflex:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode, forLower, forUpper: true);
                        break;
                    case LetterAccentType.Tilde:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode, forLower, forUpper: true);
                        break;
                    case LetterAccentType.Umlaut:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode, forLower, forUpper: true);
                        break;
                    case LetterAccentType.All:
                        value = NormalizeAccentsHelper(value, LetterAccentType.Grave, decode, forLower, forUpper: true);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Acute, decode, forLower, forUpper: true);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Circumflex, decode, forLower, forUpper: true);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Tilde, decode, forLower, forUpper: true);
                        value = NormalizeAccentsHelper(value, LetterAccentType.Umlaut, decode, forLower, forUpper: true);
                        break;
                    default:
                        throw new SwitchCaseDefaultException(letterAccentType);
                }
            }

            return value;
        }

        /// <summary>
        /// Converts a string from camel case to a string where space is inserted before each capital letter.
        /// </summary>
        /// <returns>The string with space inserted before each capital letter.</returns>
        /// [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "OK.")]
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "OK.")]
        public string NormalizePascalCase()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var sb = new StringBuilder();

            for (var i = 0; i < value.Length; i++)
            {
                if (i > 0 && char.IsUpper(value[i]) && !char.IsUpper(value[i - 1]))
                {
                    sb.Append(' ');

                    if (i == value.Length - 1 || char.IsUpper(value[i + 1]))
                    {
                        sb.Append(value[i]);
                    }
                    else
                    {
                        sb.Append(value[i]
                            .ToString(CultureInfo.InvariantCulture)
                            .ToLowerInvariant());
                    }

                    continue;
                }

                sb.Append(value[i]);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Humanizes (make more human-readable) an identifier-style string
        /// in either camel case or snake case. For example, CamelCase will be converted to
        /// Camel Case and Snake_Case will be converted to Snake Case.
        /// </summary>
        /// <returns>A <see cref="string" /> humanized.</returns>
        public string Humanize()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            if (value.Length <= 1)
            {
                return value;
            }

            if (value.Any(x => x == '_'))
            {
                value = RxUnderscore.Value.Replace(value, " ");
            }

            if (value.Any(char.IsDigit))
            {
                var chars = value.ToCharArray();
                var lengthMinusOne = chars.Length - 1;
                var sb = new StringBuilder();

                for (var i = 0; i < chars.Length; i++)
                {
                    sb.Append(chars[i]);

                    if (i != lengthMinusOne && char.IsDigit(chars[i]) && !char.IsDigit(chars[i + 1]))
                    {
                        sb.Append(' ');
                    }
                }

                value = sb.ToString();
            }

            value = RxCamelCase.Value.Replace(value, SplitCamelCaseString.Value);

            return value;
        }

        /// <summary>
        /// Converts the string to camel case format (first letter lowercase, subsequent words capitalized).
        /// </summary>
        /// <returns>The string in camel case format (e.g., "helloWorld").</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "OK.")]
        public string CamelCase()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

#if NETSTANDARD2_0
            return value.Length <= 1
                ? value
                : value
                    .Substring(0, 1)
                    .ToLowerInvariant() +
                    value.Substring(1);
#else
            if (value.Length == 1)
            {
                return value.ToLowerInvariant();
            }

            Span<char> buffer = stackalloc char[1];
            buffer[0] = char.ToLowerInvariant(value[0]);

            return string.Concat(buffer, value.AsSpan(1));
#endif
        }

        /// <summary>
        /// Converts the string to Pascal case format (each word capitalized) using default separators (space, hyphen, underscore).
        /// </summary>
        /// <param name="removeSeparators">If set to <see langword="true" />, removes all separator characters from the result.</param>
        /// <returns>The string in Pascal case format (e.g., "HelloWorld" or "Hello World").</returns>
        public string PascalCase(bool removeSeparators = false)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            char[] c = { ' ', '-', '_' };
            return PascalCase(value, c, removeSeparators);
        }

        /// <summary>
        /// Converts the string to Pascal case format (each word capitalized) using custom separator characters.
        /// </summary>
        /// <param name="separators">An array of characters to use as word separators.</param>
        /// <param name="removeSeparators">If set to <see langword="true" />, removes all separator characters from the result.</param>
        /// <returns>The string in Pascal case format.</returns>
        [SuppressMessage("StyleCop.CSharp.SpacingRules", "SA1011:Closing square brackets should be spaced correctly", Justification = "OK.")]
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase", Justification = "OK.")]
        [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        public string PascalCase(
            char[]? separators,
            bool removeSeparators = false)
        {
            if (string.IsNullOrEmpty(value) || separators is null)
            {
                return value;
            }

            if (separators.Length <= 0)
            {
                return value
                           .Substring(0, 1)
                           .ToUpperInvariant() +
                       value
                           .Substring(1)
                           .ToLowerInvariant();
            }

            if (separators.Length == 1 && value.IndexOfAny(separators) == -1)
            {
                return value
                           .Substring(0, 1)
                           .ToUpperInvariant() +
                       value
                           .Substring(1)
                           .ToLowerInvariant();
            }

            var strArray = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < strArray.Length; i++)
            {
                var tmp = strArray[i]
                              .Substring(0, 1)
                              .ToUpperInvariant() +
                          strArray[i]
                              .Substring(1)
                              .ToLowerInvariant();

                for (var j = 1; j < strArray[i].Length - 1; j++)
                {
                    var c1 = strArray[i][j - 1];
                    var c2 = strArray[i][j];
                    var c3 = strArray[i][j + 1];
                    if (char.IsLower(c1) && char.IsUpper(c2) && char.IsLower(c3))
                    {
                        tmp = tmp.ReplaceAt(j, c2);
                    }
                }

                strArray[i] = tmp;
            }

            var sb = new StringBuilder();

            for (var i = 0; i < strArray.Length; i++)
            {
                sb.Append(strArray[i]);

                if (removeSeparators)
                {
                    continue;
                }

                if (i != strArray.Length - 1)
                {
                    sb.Append(value.AsSpan(sb.Length, 1));
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Splits an identifier-like text into its words. A word ends at any character that is not a letter or a digit
        /// (which is dropped), where a lower-case letter or a digit is followed by an upper-case letter ("myPet" gives
        /// "my", "Pet"), and before the last upper-case letter of an acronym that is followed by a lower-case letter
        /// ("XMLParser" gives "XML", "Parser").
        /// </summary>
        /// <returns>The words in order, as written; an empty list for <see langword="null"/> or empty text.</returns>
        /// <example>
        /// <code>
        /// "getPetById".SplitIntoWords();   // ["get", "Pet", "By", "Id"]
        /// "XMLParser.v2".SplitIntoWords(); // ["XML", "Parser", "v2"]
        /// </code>
        /// </example>
        public IReadOnlyList<string> SplitIntoWords()
        {
            var words = new List<string>();

            if (string.IsNullOrEmpty(value))
            {
                return words;
            }

            var currentWord = new StringBuilder();

            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (!char.IsLetterOrDigit(c))
                {
                    AddWordIfNotEmpty(words, currentWord);
                    continue;
                }

                if (i > 0 && char.IsUpper(c))
                {
                    var previous = value[i - 1];
                    var isWordBoundary = char.IsLower(previous) ||
                                         char.IsDigit(previous) ||
                                         (char.IsUpper(previous) &&
                                          i + 1 < value.Length &&
                                          char.IsLower(value[i + 1]));
                    if (isWordBoundary)
                    {
                        AddWordIfNotEmpty(words, currentWord);
                    }
                }

                currentWord.Append(c);
            }

            AddWordIfNotEmpty(words, currentWord);
            return words;
        }

        /// <summary>
        /// Converts an identifier-like text to the given casing style. The text is split into words with
        /// <see cref="SplitIntoWords"/>, so any input style works ("myPetStore", "my-pet-store", "MY_PET_STORE", "my.pet store").
        /// </summary>
        /// <remarks>
        /// <para>
        /// Each word is re-cased as a whole, so acronyms lose their capitals: "XMLParser" becomes "XmlParser" in PascalCase.
        /// Casing uses <see cref="InvariantCasingHelper"/>, so the result is the same on every platform.
        /// </para>
        /// <para>
        /// Unlike <see cref="PascalCase(string, bool)"/> and <see cref="CamelCase(string)"/>, which only split at
        /// separators, this method also splits at case changes, digits followed by capitals and any other non-alphanumeric
        /// character.
        /// </para>
        /// </remarks>
        /// <param name="casingStyle">The casing style to produce. <see cref="CasingStyle.None"/> returns the text unchanged.</param>
        /// <returns>The converted text; <see langword="null"/> or empty text is returned as it is.</returns>
        /// <exception cref="SwitchCaseDefaultException">Thrown when <paramref name="casingStyle"/> is not a defined value.</exception>
        /// <example>
        /// <code>
        /// "getPetById".ToCasingStyle(CasingStyle.PascalCase);       // "GetPetById"
        /// "XMLParser".ToCasingStyle(CasingStyle.CamelCase);         // "xmlParser"
        /// "MyPetStore".ToCasingStyle(CasingStyle.KebabCase);        // "my-pet-store"
        /// "my-pet-store".ToCasingStyle(CasingStyle.SnakeCase);      // "my_pet_store"
        /// "myPetStore".ToCasingStyle(CasingStyle.UpperSnakeCase);   // "MY_PET_STORE"
        /// </code>
        /// </example>
        public string ToCasingStyle(CasingStyle casingStyle)
        {
            if (string.IsNullOrEmpty(value) || casingStyle == CasingStyle.None)
            {
                return value;
            }

            var words = value.SplitIntoWords();

            switch (casingStyle)
            {
                case CasingStyle.PascalCase:
                    return string.Concat(words.Select(CapitalizeWord));
                case CasingStyle.CamelCase:
                    return string.Concat(words.Select((word, index) => index == 0
                        ? InvariantCasingHelper.ToLower(word)
                        : CapitalizeWord(word)));
                case CasingStyle.KebabCase:
                    return string.Join("-", words.Select(InvariantCasingHelper.ToLower));
                case CasingStyle.SnakeCase:
                    return string.Join("_", words.Select(InvariantCasingHelper.ToLower));
                case CasingStyle.UpperSnakeCase:
                    return string.Join("_", words.Select(InvariantCasingHelper.ToUpper));
                default:
                    throw new SwitchCaseDefaultException(casingStyle);
            }
        }

        /// <summary>
        /// Ensure the newline characters are the platform dependent System.Environment.Newline.
        /// </summary>
        /// <remarks>
        /// This method transform Windows, Unix, Mac newline characters to
        /// the platform dependent System.Environment.Newline.
        /// "\r\n" (\u000D\u000A) for Windows
        /// "\n" (\u000A) for Unix
        /// "\r" (\u000D) for Mac
        /// </remarks>
        public string EnsureEnvironmentNewLines()
        {
            ArgumentNullException.ThrowIfNull(value);

            switch (Environment.NewLine)
            {
                case "\r\n":
                    // Windows - Streamline to '\n' and then to '\r\n'
                    value = value
                        .Replace("\r\n", "\n", StringComparison.Ordinal)
                        .Replace('\r', '\n');
                    value = value
                        .Replace("\n", "\r\n", StringComparison.Ordinal);
                    break;
                case "\n":
                    // Unix
                    value = value
                        .Replace("\r\n", "\n", StringComparison.Ordinal)
                        .Replace('\r', '\n');
                    break;
                case "\r":
                    // Mac
                    value = value
                        .Replace("\r\n", "\r", StringComparison.Ordinal)
                        .Replace('\n', '\r');
                    break;
            }

            return value;
        }

        /// <summary>
        /// Normalizes all line endings to the current environment's newline format and splits the string into an array of lines.
        /// </summary>
        /// <returns>An array of strings where each element represents a line from the original string, split using <see cref="Environment.NewLine"/>.</returns>
        public string[] EnsureEnvironmentNewLinesAndSplit()
            => value
                .EnsureEnvironmentNewLines()
#if NETSTANDARD2_0
                .Split(new[] { Environment.NewLine }, StringSplitOptions.None);
#else
                .Split(Environment.NewLine);
#endif

        /// <summary>
        /// Ensures the first character to upper.
        /// </summary>
        public string EnsureFirstCharacterToUpper()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.Length switch
            {
                0 => value,
                1 => value.ToUpper(CultureInfo.CurrentCulture),
#if NETSTANDARD2_0
                _ => char
                        .ToUpper(value[0], CultureInfo.CurrentCulture)
                        .ToString() +
                    value.Substring(1),
#else
                _ => string.Concat(
                    new string(char.ToUpper(value[0], CultureInfo.CurrentCulture), 1),
                    value.AsSpan(1)),
#endif
            };
        }

        /// <summary>
        /// Ensures the first character to lower.
        /// </summary>
        public string EnsureFirstCharacterToLower()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.Length switch
            {
                0 => value,
                1 => value.ToLower(CultureInfo.CurrentCulture),
#if NETSTANDARD2_0
                _ => char
                        .ToLower(value[0], CultureInfo.CurrentCulture)
                        .ToString() +
                        value.Substring(1),
#else
                _ => string.Concat(
                    new string(char.ToLower(value[0], CultureInfo.CurrentCulture), 1),
                    value.AsSpan(1)),
#endif
            };
        }

        /// <summary>
        /// Ensures the string-value ends with a '.'.
        /// </summary>
        public string EnsureEndsWithDot()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.EndsWith('.')
                ? value
                : $"{value}.";
        }

        /// <summary>
        /// Ensures the string-value ends with a ':'.
        /// </summary>
        public string EnsureEndsWithColon()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.EndsWith(':')
                ? value
                : $"{value}:";
        }

        /// <summary>
        /// Ensures the singular.
        /// </summary>
        public string EnsureSingular()
        {
            ArgumentNullException.ThrowIfNull(value);

            if (value.Length < 2)
            {
                return value;
            }

            return value.EndsWith('s')
                ? value.Substring(0, value.Length - 1)
                : value;
        }

        /// <summary>
        /// Ensures the plural.
        /// </summary>
        public string EnsurePlural()
        {
            ArgumentNullException.ThrowIfNull(value);

            if (value.Length < 2)
            {
                return value;
            }

            return value.EndsWith('s')
                ? value
                : value + "s";
        }

        /// <summary>
        /// Ensures the first character to upper and singular.
        /// </summary>
        public string EnsureFirstCharacterToUpperAndSingular()
        {
            ArgumentNullException.ThrowIfNull(value);

            return EnsureFirstCharacterToUpper(EnsureSingular(value));
        }

        /// <summary>
        /// Ensures the first character to upper and plural.
        /// </summary>
        public string EnsureFirstCharacterToUpperAndPlural()
        {
            ArgumentNullException.ThrowIfNull(value);

            return EnsureFirstCharacterToUpper(EnsurePlural(value));
        }

        /// <summary>
        /// Determines whether a string contains a specified value.
        /// </summary>
        /// <param name="containsValue">The string to compare with.</param>
        /// <param name="ignoreCaseSensitive">if set to <see langword="true" /> ignore case sensitive.</param>
        /// <returns>
        ///   <see langword="true" /> if input string contains a value from specified value; otherwise, <see langword="false" />.
        /// </returns>
        public bool Contains(
            string containsValue,
            bool ignoreCaseSensitive = true)
        {
            if (string.IsNullOrEmpty(value) ||
                string.IsNullOrEmpty(containsValue))
            {
                return false;
            }

            return value.Contains(containsValue, ignoreCaseSensitive ? StringComparison.CurrentCultureIgnoreCase : StringComparison.CurrentCulture);
        }

        /// <summary>
        /// Determines whether a chars contains all specified values.
        /// </summary>
        /// <param name="containsValues">The chars to compare with.</param>
        /// <param name="ignoreCaseSensitive">if set to <see langword="true" /> ignore case sensitive.</param>
        /// <returns>
        ///   <see langword="true" /> if input string contains a value from specified char-values; otherwise, <see langword="false" />.
        /// </returns>
        public bool Contains(
            char[] containsValues,
            bool ignoreCaseSensitive = true)
        {
            if (string.IsNullOrEmpty(value) ||
                containsValues is null ||
                containsValues.Length == 0)
            {
                return false;
            }

            return containsValues.All(x => Contains(value, x.ToString(), ignoreCaseSensitive));
        }

        /// <summary>
        /// Determines whether a string contains all specified values.
        /// </summary>
        /// <param name="containsValues">The strings to compare with.</param>
        /// <param name="ignoreCaseSensitive">if set to <see langword="true" /> ignore case sensitive.</param>
        /// <returns>
        ///   <see langword="true" /> if input string contains a value from specified string-values; otherwise, <see langword="false" />.
        /// </returns>
        public bool Contains(
            string[] containsValues,
            bool ignoreCaseSensitive = true)
        {
            if (string.IsNullOrEmpty(value) ||
                containsValues is null ||
                containsValues.Length == 0)
            {
                return false;
            }

            return containsValues.All(x => Contains(value, x, ignoreCaseSensitive));
        }

        /// <summary>
        /// Cuts the specified value.
        /// </summary>
        /// <param name="maxLength">Length of the max.</param>
        /// <param name="appendValue">The append value.</param>
        /// <returns>The string that is cutoff by the max-length and appended with the appendValue.</returns>
        public string Cut(
            int maxLength,
            string appendValue = "...")
            => Truncate(value, maxLength, appendValue);

        /// <summary>
        /// Replaces at.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="newChar">The new character.</param>
        public string ReplaceAt(
            int index,
            char newChar)
        {
            ArgumentNullException.ThrowIfNull(value);

            var chars = value.ToCharArray();
            chars[index] = newChar;
            return new string(chars);
        }

        /// <summary>
        /// Returns a new string in which all occurrences of specified strings are replaced by other specified strings.
        /// </summary>
        /// <param name="replacements">The replacements definition.</param>
        /// <returns>The filtered string.</returns>
        public string ReplaceMany(IDictionary<string, string> replacements)
        {
            ArgumentNullException.ThrowIfNull(value);

            ArgumentNullException.ThrowIfNull(replacements);

            return replacements.Aggregate(value, (current, item) => current.Replace(item.Key, item.Value, StringComparison.Ordinal));
        }

        /// <summary>
        /// Returns a new string in which all occurrences of specified characters are replaced by a specified character.
        /// </summary>
        /// <param name="chars">The characters to replace.</param>
        /// <param name="replacement">The replacement character.</param>
        /// <returns>The filtered string.</returns>
        public string ReplaceMany(
            char[] chars,
            char replacement)
        {
            ArgumentNullException.ThrowIfNull(value);

            ArgumentNullException.ThrowIfNull(chars);

            return chars.Aggregate(value, (current, c) => current.Replace(c, replacement));
        }

        /// <summary>
        /// Replace the newline characters with the newValue.
        /// </summary>
        /// <param name="newValue">The new value for NewLine.</param>
        /// <remarks>
        /// This method don't use the platform dependent System.Environment.Newline
        /// but instead works for all platforms as Windows, Unix and Mac.
        /// "\r\n" (\u000D\u000A) for Windows
        /// "\n" (\u000A) for Unix
        /// "\r" (\u000D) for Mac
        /// </remarks>
        public string ReplaceNewLines(string newValue)
        {
            ArgumentNullException.ThrowIfNull(value);

            return value
                .Replace("\r\n", newValue, StringComparison.Ordinal)
                .Replace("\n", newValue, StringComparison.Ordinal)
                .Replace("\r", newValue, StringComparison.Ordinal);
        }

        /// <summary>
        /// Remove the newline characters with the string.Empty.
        /// </summary>
        /// <remarks>
        /// This method don't use the platform dependent System.Environment.Newline
        /// but instead works for all platforms as Windows, Unix and Mac.
        /// "\r\n" (\u000D\u000A) for Windows
        /// "\n" (\u000A) for Unix
        /// "\r" (\u000D) for Mac
        /// </remarks>
        public string RemoveNewLines()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.ReplaceNewLines(string.Empty);
        }

        /// <summary>
        /// Remove a specified string from the string if occurs in the start of the string.
        /// </summary>
        /// <param name="startValue">The string to compare with.</param>
        /// <param name="ignoreCaseSensitive">if set to <see langword="true" /> ignore case sensitive.</param>
        /// <returns>The string that remains after a specified string are removed from the start of the current string.</returns>
        public string RemoveStart(
            string startValue,
            bool ignoreCaseSensitive = true)
        {
            if (string.IsNullOrEmpty(value) ||
                string.IsNullOrEmpty(startValue))
            {
                return string.Empty;
            }

            if (ignoreCaseSensitive && value.StartsWith(startValue, StringComparison.OrdinalIgnoreCase))
            {
                return value.Substring(startValue.Length);
            }

            return value.StartsWith(startValue, StringComparison.Ordinal) ? value.Substring(startValue.Length) : value;
        }

        /// <summary>
        /// Remove a specified string from the string if occure in the end of the string.
        /// </summary>
        /// <param name="endValue">The string to compare with.</param>
        /// <param name="ignoreCaseSensitive">if set to <see langword="true" /> ignore case sensitive.</param>
        /// <returns>The string that remains after a specified string are removed from the end of the current string.</returns>
        public string RemoveEnd(
            string endValue,
            bool ignoreCaseSensitive = true)
        {
            if (string.IsNullOrEmpty(value) ||
                string.IsNullOrEmpty(endValue))
            {
                return string.Empty;
            }

            if (ignoreCaseSensitive && value.EndsWith(endValue, StringComparison.OrdinalIgnoreCase))
            {
                return value.Substring(0, value.Length - endValue.Length);
            }

            return value.EndsWith(endValue, StringComparison.Ordinal) ? value.Substring(0, value.Length - endValue.Length) : value;
        }

        /// <summary>
        /// Removes the ending slash if exist.
        /// </summary>
        /// <exception cref="System.ArgumentNullException">value.</exception>
        public string RemoveEndingSlashIfExist()
        {
            ArgumentNullException.ThrowIfNull(value);

            return value.EndsWith('/')
                ? value.Substring(0, value.Length - 1)
                : value;
        }

        /// <summary>
        /// Removes the data crap.
        /// </summary>
        /// <returns>The string without non-printable character.</returns>
        public string RemoveDataCrap()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            var sb = new StringBuilder(value);
            sb.Replace("\u0000", " ");
            sb.Replace("\u0001", " ");
            sb.Replace("\u0002", " ");
            sb.Replace("\u0003", " ");
            sb.Replace("\u0004", " ");
            sb.Replace("\u0005", " ");
            sb.Replace("\u0006", " ");
            sb.Replace("\u0007", " ");
            sb.Replace("\u0008", " ");
            sb.Replace("\u0009", " "); // tabulation
            sb.Replace("\u000A", " ");
            sb.Replace("\u000B", Environment.NewLine); // a sort of tabulation
            sb.Replace("\u000C", " ");
            sb.Replace("\u000D", " ");
            sb.Replace("\u000E", " ");
            sb.Replace("\u000F", " ");
            sb.Replace("\u0010", " ");
            sb.Replace("\u0011", " ");
            sb.Replace("\u0012", " ");
            sb.Replace("\u0013", " ");
            sb.Replace("\u0014", " ");
            sb.Replace("\u0015", " ");
            sb.Replace("\u0016", " ");
            sb.Replace("\u0017", " ");
            sb.Replace("\u0018", " ");
            sb.Replace("\u0019", " ");
            sb.Replace("\u001A", " ");
            sb.Replace("\u001B", " ");
            sb.Replace("\u001C", " ");
            sb.Replace("\u001D", " ");
            sb.Replace("\u001E", " ");
            sb.Replace("\u001F", " ");
            return sb.ToString();
        }

        /// <summary>
        /// Removes the non-printable character.
        /// </summary>
        /// <returns>The string without non-printable character.</returns>
        public string RemoveNonPrintableCharacter()
        {
            ArgumentNullException.ThrowIfNull(value);

            var ca = value
                .Where(c => !char.IsControl(c))
                .ToArray();

            return new string(ca);
        }

        /// <summary>
        /// Truncates the specified maximum length.
        /// </summary>
        /// <param name="maxLength">The maximum length.</param>
        /// <param name="appendValue">The append value.</param>
        public string Truncate(
            int maxLength,
            string appendValue = "...")
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            if (value.Length > maxLength)
            {
#if NETSTANDARD2_0
                return value.Substring(0, maxLength) + appendValue;
#else
                return string.Concat(value.AsSpan(0, maxLength), appendValue);
#endif
            }

            return value;
        }

        /// <summary>
        /// TrimSpecial removes some doubles chars and none readable chars.
        /// </summary>
        /// <returns>The string without none readable chars etc.</returns>
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        public string TrimSpecial()
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            value = value.Trim();
            while (value.Contains('\t', StringComparison.Ordinal))
            {
                value = value.Replace('\t', ' ');
            }

            var lengthBefore = value.Length;

            while (value.Contains("\n ", StringComparison.Ordinal))
            {
                value = value.Replace("\n ", "\n", StringComparison.Ordinal);
                if (lengthBefore == value.Length)
                {
                    break;
                }

                lengthBefore = value.Length;
            }

            lengthBefore = value.Length;

            while (value.Contains("\n\n", StringComparison.Ordinal))
            {
                value = value.Replace("\n\n", "\n", StringComparison.Ordinal);
                if (lengthBefore == value.Length)
                {
                    break;
                }

                lengthBefore = value.Length;
            }

            lengthBefore = value.Length;

            while (value.Contains("\r\n\r\n", StringComparison.Ordinal))
            {
                value = value.Replace("\r\n\r\n", "\r\n", StringComparison.Ordinal);
                if (lengthBefore == value.Length)
                {
                    break;
                }

                lengthBefore = value.Length;
            }

            while (value.Contains("..", StringComparison.Ordinal))
            {
                value = value.Replace("..", ".", StringComparison.Ordinal);
            }

            value = value.TrimExtended();

            value = RemoveDataCrap(value);
            if (string.Equals(value, "\n", StringComparison.Ordinal))
            {
                value = string.Empty;
            }

            return value;
        }

        /// <summary>
        /// TrimExtended removes all leading and trailing white-space.
        /// and multi-space characters from the current System.String object.
        /// </summary>
        /// <returns>
        /// The string that remains after all white-space characters.
        /// are removed from the start and end and multi-space characters  of the current string.
        /// If no characters can be trimmed from the current instance, the method returns the current instance unchanged.
        /// </returns>
        public string TrimExtended()
        {
            ArgumentNullException.ThrowIfNull(value);

            if (!value.Contains(' ', StringComparison.Ordinal))
            {
                return value;
            }

            var s = value.Trim();
            while (s.Contains("  ", StringComparison.Ordinal))
            {
                s = s.Replace("  ", " ", StringComparison.Ordinal);
            }

            return s;
        }

        /// <summary>
        /// Splits the specified text into r, n or rn separated lines.
        /// </summary>
        /// <returns>
        /// An array whose elements contain the substrings from this instance
        /// that are delimited by one or more characters in separator.
        /// </returns>
        public string[] ToLines()
            => string.IsNullOrEmpty(value)
                ? Array.Empty<string>()
                : RxSplitLines.Value
                    .Split(value)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .ToArray();

        /// <summary>
        /// Converts to stream.
        /// </summary>
        public Stream ToStream()
            => new MemoryStream(Encoding.UTF8.GetBytes(value));

        public bool TryParseToHttpStatusCode(out HttpStatusCode httpStatusCode)
            => Enum<HttpStatusCode>.TryParse(value, false, out httpStatusCode) &&
               !NumberHelper.IsInt(httpStatusCode.ToString());

        /// <summary>
        /// Computes the SHA-256 hash of the text as hex, for example as a cache key or to detect a changed value.
        /// </summary>
        /// <remarks>Not for passwords: use a slow, salted password hash for those.</remarks>
        /// <param name="encoding">How to turn the text into bytes; UTF-8 by default.</param>
        /// <param name="lowerCase">if set to <see langword="true" />, the hex is lower case (the default); otherwise upper case.</param>
        /// <returns>The 64-character hex hash.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
        public string ToSha256Hex(
            Encoding? encoding = null,
            bool lowerCase = true)
        {
            ArgumentNullException.ThrowIfNull(value);

            var hex = (encoding ?? Encoding.UTF8).GetBytes(value).ToSha256().ToHex();
            return lowerCase
                ? hex.ToLowerInvariant()
                : hex;
        }

        /// <summary>
        /// Gets the text between the first <paramref name="startMarker"/> and the first <paramref name="endMarker"/>
        /// after it, for example a value in the output of a command or a log line.
        /// </summary>
        /// <param name="startMarker">The text just before the wanted text.</param>
        /// <param name="endMarker">The text just after the wanted text.</param>
        /// <param name="result">The text between the markers, which may be empty; <see langword="null"/> when a marker is missing.</param>
        /// <param name="comparison">How to match the markers; ordinal by default.</param>
        /// <returns><see langword="true"/> if both markers were found; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/>, <paramref name="startMarker"/> or <paramref name="endMarker"/> is <see langword="null"/>.</exception>
        public bool TryGetBetween(
            string startMarker,
            string endMarker,
            [NotNullWhen(true)] out string? result,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(startMarker);
            ArgumentNullException.ThrowIfNull(endMarker);

            var start = value.IndexOf(startMarker, comparison);
            if (start >= 0)
            {
                start += startMarker.Length;
                var end = value.IndexOf(endMarker, start, comparison);
                if (end >= 0)
                {
                    result = value.Substring(start, end - start);
                    return true;
                }
            }

            result = null;
            return false;
        }

        /// <summary>
        /// Gets the text before the first <paramref name="marker"/>.
        /// </summary>
        /// <param name="marker">The text to look for.</param>
        /// <param name="comparison">How to match the marker; ordinal by default.</param>
        /// <returns>The text before the marker, which may be empty; or <see langword="null"/> when the marker is missing.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="marker"/> is <see langword="null"/>.</exception>
        public string? GetBefore(
            string marker,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(marker);

            var index = value.IndexOf(marker, comparison);
            return index < 0
                ? null
                : value.Substring(0, index);
        }

        /// <summary>
        /// Gets the text after the first <paramref name="marker"/>.
        /// </summary>
        /// <param name="marker">The text to look for.</param>
        /// <param name="comparison">How to match the marker; ordinal by default.</param>
        /// <returns>The text after the marker, which may be empty; or <see langword="null"/> when the marker is missing.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="marker"/> is <see langword="null"/>.</exception>
        public string? GetAfter(
            string marker,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(value);
            ArgumentNullException.ThrowIfNull(marker);

            var index = value.IndexOf(marker, comparison);
            return index < 0
                ? null
                : value.Substring(index + marker.Length);
        }

        /// <summary>
        /// Cuts the string off at the first <paramref name="marker"/>, for example to drop a signature or a footer;
        /// the string is returned whole when the marker is missing.
        /// </summary>
        /// <param name="marker">The text to cut at; it is not part of the result.</param>
        /// <param name="comparison">How to match the marker; ordinal by default.</param>
        /// <returns>The text before the marker, or <paramref name="value"/> when the marker is missing.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> or <paramref name="marker"/> is <see langword="null"/>.</exception>
        public string TruncateAt(
            string marker,
            StringComparison comparison = StringComparison.Ordinal)
            => value.GetBefore(marker, comparison) ?? value;

        /// <summary>
        /// Removes ANSI escape sequences, such as colour codes, from text captured from a terminal, a process or an SSH session.
        /// </summary>
        /// <remarks>
        /// Removes control sequences (<c>ESC [</c> … such as <c>ESC [32m</c>), operating-system commands
        /// (<c>ESC ]</c> … ended by <c>BEL</c> or <c>ESC \</c>, such as a window title) and other escapes such as
        /// <c>ESC ( B</c> (character set) and <c>ESC 7</c> / <c>ESC 8</c> (save and restore the cursor).
        /// </remarks>
        /// <returns>The text without escape sequences.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
        public string RemoveAnsiEscapeSequences()
        {
            ArgumentNullException.ThrowIfNull(value);

            return !value.Contains('\x1B', StringComparison.Ordinal)
                ? value
                : RxAnsiEscapeSequence.Value.Replace(value, string.Empty);
        }
    }

#if NET9_0_OR_GREATER
    /// <param name="value">The span to search within.</param>
    extension(ReadOnlySpan<char> value)
    {
        /// <summary>
        /// Finds all indexes of a pattern within the span without allocating a new string.
        /// </summary>
        /// <param name="pattern">The pattern to search for.</param>
        /// <param name="comparison">The string comparison type to use.</param>
        /// <returns>An array of integers representing all start indexes where the pattern was found.</returns>
        public int[] IndexersOf(
            ReadOnlySpan<char> pattern,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (value.IsEmpty || pattern.IsEmpty)
            {
                return [];
            }

            var indexes = new List<int>();
            var remaining = value;
            var offset = 0;
            int index;
            while ((index = remaining.IndexOf(pattern, comparison)) != -1)
            {
                indexes.Add(offset + index);
                offset += index + 1;
                remaining = value[offset..];
            }

            return indexes.ToArray();
        }
    }
#endif

#if NET9_0_OR_GREATER
    /// <param name="value">The span to extract from.</param>
    extension(ReadOnlySpan<char> value)
    {
        /// <summary>
        /// Gets the content between the first less-than and greater-than characters in a span.
        /// </summary>
        /// <returns>The content between &lt; and &gt; characters, or the original span.</returns>
        public ReadOnlySpan<char> GetValueBetweenLessAndGreaterThanCharsIfExist()
        {
            if (value.IsEmpty)
            {
                return value;
            }

            var indexStart = value.IndexOf('<');
            if (indexStart == -1)
            {
                return value;
            }

            indexStart++;
            var indexEnd = value.IndexOf('>');
            return indexEnd > indexStart
                ? value.Slice(indexStart, indexEnd - indexStart)
                : value;
        }
    }
#endif

    /// <param name="source">The source string to perform replacements on.</param>
    extension(string source)
    {
        /// <summary>
        /// Replaces multiple old string values with a single new value using the specified string comparison type.
        /// </summary>
        /// <param name="oldValues">An enumerable collection of strings to be replaced. Null or empty values in the collection are ignored.</param>
        /// <param name="newValue">The string to replace all occurrences of the old values with.</param>
        /// <param name="comparison">The string comparison type to use when finding matches. Defaults to <see cref="StringComparison.Ordinal"/>.</param>
        /// <returns>A string with all occurrences of the old values replaced with the new value, or the original source if it is null/empty or oldValues is null.</returns>
        public string Replace(
            IEnumerable<string> oldValues,
            string newValue,
            StringComparison comparison = StringComparison.Ordinal)
        {
            if (string.IsNullOrEmpty(source) || oldValues is null)
            {
                return source;
            }

            var result = source;

            foreach (var oldValue in oldValues)
            {
                if (!string.IsNullOrEmpty(oldValue))
                {
                    result = result.Replace(oldValue, newValue, comparison);
                }
            }

            return result;
        }
    }

    /// <param name="base64EncodedData">The Base64 encoded data.</param>
    extension(string base64EncodedData)
    {
        /// <summary>
        /// Decodes the <paramref name="base64EncodedData"/> <see langword="string"/> using UTF8.
        /// </summary>
        public string Base64Decode()
            => base64EncodedData.Base64Decode(Encoding.UTF8);

        /// <summary>
        /// Decodes the <paramref name="base64EncodedData"/> using the specified <paramref name="encoding"/>
        /// </summary>
        /// <param name="encoding">The encoding.</param>
        public string Base64Decode(Encoding encoding)
        {
            ArgumentNullException.ThrowIfNull(encoding);

            return encoding.GetString(Convert.FromBase64String(base64EncodedData));
        }
    }

    /// <param name="javaScript">The JavaScript string to encode.</param>
    extension(string javaScript)
    {
        /// <summary>
        /// Encodes a JavaScript string by escaping special characters.
        /// </summary>
        /// <param name="htmlEncode">If set to <see langword="true" />, also performs HTML encoding on the result.</param>
        /// <returns>The encoded JavaScript string.</returns>
        public string JavaScriptEncode(bool htmlEncode)
        {
            if (string.IsNullOrEmpty(javaScript))
            {
                return javaScript;
            }

            javaScript = javaScript
                .Replace("'", "\x27", StringComparison.Ordinal)
                .Replace("\"", "\x22", StringComparison.Ordinal);
            return htmlEncode
                ? HttpUtility.HtmlEncode(javaScript)
                : javaScript;
        }

        /// <summary>
        /// Decodes a JavaScript string by unescaping special characters.
        /// </summary>
        /// <param name="htmlDecode">If set to <see langword="true" />, also performs HTML decoding before unescaping JavaScript characters.</param>
        /// <returns>The decoded JavaScript string.</returns>
        public string JavaScriptDecode(bool htmlDecode)
        {
            if (string.IsNullOrEmpty(javaScript))
            {
                return javaScript;
            }

            if (htmlDecode)
            {
                javaScript = HttpUtility.HtmlDecode(javaScript);
            }

            return javaScript
                .Replace("\x27", "'", StringComparison.Ordinal)
                .Replace("\x22", "\"", StringComparison.Ordinal);
        }
    }

    /// <param name="xml">The XML string to encode.</param>
    extension(string xml)
    {
        /// <summary>
        /// Encodes an XML string by escaping special characters (&amp;, ', &lt;, &gt;, ").
        /// </summary>
        /// <returns>The encoded XML string with special characters escaped.</returns>
        public string XmlEncode()
        {
            if (string.IsNullOrEmpty(xml))
            {
                return xml;
            }

            return xml
                .Replace("&", "&amp;", StringComparison.Ordinal)
                .Replace("'", "&#39;", StringComparison.Ordinal)
                .Replace("<", "&lt;", StringComparison.Ordinal)
                .Replace(">", "&gt;", StringComparison.Ordinal)
                .Replace("\"", "&quot;", StringComparison.Ordinal);
        }

        /// <summary>
        /// Decodes an XML string by unescaping special character entities (&amp;amp;, &amp;#39;, &amp;lt;, &amp;gt;, &amp;quot;).
        /// </summary>
        /// <returns>The decoded XML string with special character entities replaced.</returns>
        /// <remarks>
        /// The ampersand entity (<c>&amp;amp;</c>) is decoded last so that already-decoded content
        /// is not re-interpreted, keeping <see cref="XmlEncode"/>/<see cref="XmlDecode"/> a faithful round-trip.
        /// </remarks>
        public string XmlDecode()
            => string.IsNullOrEmpty(xml)
                ? xml
                : xml
                    .Replace("&#39;", "'", StringComparison.Ordinal)
                    .Replace("&lt;", "<", StringComparison.Ordinal)
                    .Replace("&gt;", ">", StringComparison.Ordinal)
                    .Replace("&quot;", "\"", StringComparison.Ordinal)
                    .Replace("&amp;", "&", StringComparison.Ordinal);
    }

#if NET9_0_OR_GREATER
    /// <param name="value">The span to truncate.</param>
    extension(ReadOnlySpan<char> value)
    {
        /// <summary>
        /// Truncates the span to the specified maximum length.
        /// </summary>
        /// <param name="maxLength">The maximum length.</param>
        /// <returns>The truncated span, or the original if shorter than <paramref name="maxLength"/>.</returns>
        public ReadOnlySpan<char> Truncate(int maxLength)
            => value.Length > maxLength
                ? value[..maxLength]
                : value;
    }
#endif

    /// <param name="value">The string to convert, e.g. a value from configuration or an external API.</param>
    extension(string? value)
    {
        /// <summary>
        /// Converts the string to the enum value with that name, or returns <paramref name="defaultValue"/> when the
        /// string is <see langword="null"/>, blank, or not a defined value of <typeparamref name="TEnum"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Unlike <see cref="Enum.TryParse{TEnum}(string, bool, out TEnum)"/>, a number that is not a defined value
        /// (e.g. "42") gives <paramref name="defaultValue"/> rather than an undefined enum value. A number that is a
        /// defined value (e.g. "1") gives that value. Named combinations of a <see cref="FlagsAttribute"/> enum, such as
        /// "Read, Write", are accepted; a comma-separated list for any other enum gives <paramref name="defaultValue"/>.
        /// Leading and trailing white space is ignored.
        /// </para>
        /// <para>
        /// To accept names only, for example when mapping a string from an API onto your own enum, use
        /// <see cref="ToEnumByNameOrDefault{TEnum}(string, TEnum, bool)"/>.
        /// </para>
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="defaultValue">The value to return when <paramref name="value"/> cannot be converted.</param>
        /// <param name="ignoreCase">if set to <see langword="true" />, the name is matched case-insensitively.</param>
        /// <returns>The matching enum value, or <paramref name="defaultValue"/>.</returns>
        public TEnum ToEnumOrDefault<TEnum>(
            TEnum defaultValue = default,
            bool ignoreCase = true)
            where TEnum : struct, Enum
        {
            var text = value.TrimToNull();
            var isFlags = typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);
            if (text is null ||
                (!isFlags && text.Contains(',', StringComparison.Ordinal)) ||
                !Enum.TryParse<TEnum>(text, ignoreCase, out var parsed))
            {
                return defaultValue;
            }

            if (Enum.IsDefined(typeof(TEnum), parsed))
            {
                return parsed;
            }

            var isNumeric = char.IsDigit(text[0]) || text[0] == '-' || text[0] == '+';
            return !isNumeric && isFlags
                ? parsed
                : defaultValue;
        }

        /// <summary>
        /// Converts the string to the enum value with that name, accepting names only, or returns
        /// <paramref name="defaultValue"/> when the string is <see langword="null"/>, blank, a number, or not a name
        /// of <typeparamref name="TEnum"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Use it to map a name from another system, such as a string value from an API, onto your own enum.
        /// Unlike <see cref="ToEnumOrDefault{TEnum}(string, TEnum, bool)"/>, a number such as "3" gives
        /// <paramref name="defaultValue"/> even when it is a defined value, so the result never depends on the order or
        /// the numeric values of the enum members.
        /// </para>
        /// <para>
        /// The trimmed string must equal one of the names of <typeparamref name="TEnum"/>, compared with
        /// <see cref="StringComparison.Ordinal"/>, or <see cref="StringComparison.OrdinalIgnoreCase"/> when
        /// <paramref name="ignoreCase"/> is set, as it is by default: an API often writes <c>online</c> for a member
        /// named <c>Online</c>. Pass <see langword="false"/> to require an exact match. For a
        /// <see cref="FlagsAttribute"/> enum, a comma-separated combination such as "Read, Write" is accepted when every
        /// part is a name; for any other enum, a comma-separated list gives <paramref name="defaultValue"/>.
        /// </para>
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="defaultValue">The value to return when <paramref name="value"/> is not a name of <typeparamref name="TEnum"/>.</param>
        /// <param name="ignoreCase">if set to <see langword="true" /> (the default), the name is matched case-insensitively; set it to <see langword="false" /> to require an exact match.</param>
        /// <returns>The enum value with that name, or <paramref name="defaultValue"/>.</returns>
        public TEnum ToEnumByNameOrDefault<TEnum>(
            TEnum defaultValue = default,
            bool ignoreCase = true)
            where TEnum : struct, Enum
            => TryParseEnumByNameCore(value, ignoreCase, out TEnum result)
                ? result
                : defaultValue;

        /// <summary>
        /// Tries to convert the string to the enum value with that name, accepting names only.
        /// </summary>
        /// <remarks>
        /// <para>
        /// It follows the rules of <see cref="ToEnumByNameOrDefault{TEnum}(string, TEnum, bool)"/>, ignoring case, but
        /// tells a string that is not a name apart from one that names the default member. Use it to validate input
        /// where every member is a valid choice, or for an enum with no <c>Unknown</c> member to fall back to.
        /// </para>
        /// <para>
        /// A number such as "3", a <see langword="null"/> or blank string, and a comma-separated list for an enum
        /// without <see cref="FlagsAttribute"/> give <see langword="false"/>. Use
        /// <see cref="TryParseEnumByName{TEnum}(string, bool, out TEnum)"/> with <c>ignoreCase: false</c> to require an
        /// exact match.
        /// </para>
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="result">When this method returns <see langword="true"/>, the enum value with that name; otherwise, the default value of <typeparamref name="TEnum"/>.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> is a name of <typeparamref name="TEnum"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryParseEnumByName<TEnum>(out TEnum result)
            where TEnum : struct, Enum
            => TryParseEnumByNameCore(value, ignoreCase: true, out result);

        /// <summary>
        /// Tries to convert the string to the enum value with that name, accepting names only and comparing case as
        /// <paramref name="ignoreCase"/> says.
        /// </summary>
        /// <remarks>
        /// It follows the rules of <see cref="ToEnumByNameOrDefault{TEnum}(string, TEnum, bool)"/>, but tells a string
        /// that is not a name apart from one that names the default member. A number such as "3", a
        /// <see langword="null"/> or blank string, and a comma-separated list for an enum without
        /// <see cref="FlagsAttribute"/> give <see langword="false"/>.
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="ignoreCase">if set to <see langword="true" />, the name is matched case-insensitively; set it to <see langword="false" /> to require an exact match.</param>
        /// <param name="result">When this method returns <see langword="true"/>, the enum value with that name; otherwise, the default value of <typeparamref name="TEnum"/>.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> is a name of <typeparamref name="TEnum"/>; otherwise, <see langword="false"/>.</returns>
        public bool TryParseEnumByName<TEnum>(
            bool ignoreCase,
            out TEnum result)
            where TEnum : struct, Enum
            => TryParseEnumByNameCore(value, ignoreCase, out result);

        /// <summary>
        /// Converts the string to the enum value with that value on the wire, as set by
        /// <see cref="JsonStringEnumMemberNameAttribute"/> or <see cref="EnumMemberAttribute"/>, or returns
        /// <paramref name="defaultValue"/> when the string is <see langword="null"/>, blank or no such value.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Use it to map a value from an API, such as "in-maintenance", onto a member that carries it, such as
        /// <c>[EnumMember(Value = "in-maintenance")] InMaintenance</c>. It accepts the names Atc's
        /// <see cref="StringEnumMemberJsonConverter{TEnum}"/> reads: the <see cref="JsonStringEnumMemberNameAttribute"/>
        /// name, else the <see cref="EnumMemberAttribute"/> value, and also the member name, so it suits a member
        /// without an attribute too.
        /// </para>
        /// <para>
        /// The string is trimmed and matched case-insensitively unless <paramref name="ignoreCase"/> is
        /// <see langword="false"/>; an exact match wins over one that differs in case. A number gives
        /// <paramref name="defaultValue"/> unless it is a member's value on the wire, such as
        /// <c>[EnumMember(Value = "3")]</c>. Unlike <see cref="ToEnumByNameOrDefault{TEnum}(string, TEnum, bool)"/>,
        /// a comma-separated list is never split, also not for a <see cref="FlagsAttribute"/> enum, because a value on
        /// the wire may contain a comma.
        /// </para>
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="defaultValue">The value to return when <paramref name="value"/> is not a value of <typeparamref name="TEnum"/> on the wire.</param>
        /// <param name="ignoreCase">if set to <see langword="true" /> (the default), the value is matched case-insensitively; set it to <see langword="false" /> to require an exact match.</param>
        /// <returns>The enum value with that value on the wire, or <paramref name="defaultValue"/>.</returns>
        public TEnum ToEnumByWireValueOrDefault<TEnum>(
            TEnum defaultValue = default,
            bool ignoreCase = true)
            where TEnum : struct, Enum
            => TryParseEnumByWireValueCore(value, ignoreCase, out TEnum result)
                ? result
                : defaultValue;

        /// <summary>
        /// Tries to convert the string to the enum value with that value on the wire, as set by
        /// <see cref="JsonStringEnumMemberNameAttribute"/> or <see cref="EnumMemberAttribute"/>.
        /// </summary>
        /// <remarks>
        /// It follows the rules of <see cref="ToEnumByWireValueOrDefault{TEnum}(string, TEnum, bool)"/>, ignoring case,
        /// but tells a string that is no value on the wire apart from one that is the default member's. Use
        /// <see cref="TryParseEnumByWireValue{TEnum}(string, bool, out TEnum)"/> with <c>ignoreCase: false</c> to
        /// require an exact match.
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="result">When this method returns <see langword="true"/>, the enum value with that value on the wire; otherwise, the default value of <typeparamref name="TEnum"/>.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> is a value of <typeparamref name="TEnum"/> on the wire; otherwise, <see langword="false"/>.</returns>
        public bool TryParseEnumByWireValue<TEnum>(out TEnum result)
            where TEnum : struct, Enum
            => TryParseEnumByWireValueCore(value, ignoreCase: true, out result);

        /// <summary>
        /// Tries to convert the string to the enum value with that value on the wire, as set by
        /// <see cref="JsonStringEnumMemberNameAttribute"/> or <see cref="EnumMemberAttribute"/>, comparing case as
        /// <paramref name="ignoreCase"/> says.
        /// </summary>
        /// <remarks>
        /// It follows the rules of <see cref="ToEnumByWireValueOrDefault{TEnum}(string, TEnum, bool)"/>, but tells a
        /// string that is no value on the wire apart from one that is the default member's.
        /// </remarks>
        /// <typeparam name="TEnum">The enum type.</typeparam>
        /// <param name="ignoreCase">if set to <see langword="true" />, the value is matched case-insensitively; set it to <see langword="false" /> to require an exact match.</param>
        /// <param name="result">When this method returns <see langword="true"/>, the enum value with that value on the wire; otherwise, the default value of <typeparamref name="TEnum"/>.</param>
        /// <returns><see langword="true"/> if <paramref name="value"/> is a value of <typeparamref name="TEnum"/> on the wire; otherwise, <see langword="false"/>.</returns>
        public bool TryParseEnumByWireValue<TEnum>(
            bool ignoreCase,
            out TEnum result)
            where TEnum : struct, Enum
            => TryParseEnumByWireValueCore(value, ignoreCase, out result);

        /// <summary>
        /// Removes all leading and trailing white-space characters, and returns <see langword="null"/>
        /// when nothing is left. Use it for user input such as a search or a filter, so a value of only
        /// spaces is treated as not set rather than sent on.
        /// </summary>
        /// <returns>
        /// The trimmed value, or <see langword="null"/> when <paramref name="value"/> is
        /// <see langword="null"/>, empty or consists only of white-space characters.
        /// </returns>
        public string? TrimToNull()
            => string.IsNullOrWhiteSpace(value)
                ? null
                : value!.Trim();

        /// <summary>
        /// Splits <c>key:value</c> style text on the first <paramref name="separator"/> only, so the value may contain
        /// the separator too, as in <c>updated:2025-01-01T10:00</c>.
        /// </summary>
        /// <param name="separator">The character between the key and the value.</param>
        /// <param name="key">The text before the separator; <see langword="null"/> when parsing fails.</param>
        /// <param name="itemValue">The text after the separator; <see langword="null"/> when parsing fails.</param>
        /// <param name="allowEmptyValue">if set to <see langword="true" />, text that ends with the separator gives an empty value instead of failing.</param>
        /// <returns>
        /// <see langword="true"/> if the text has a separator with a non-empty key before it (and a non-empty value after it,
        /// unless <paramref name="allowEmptyValue"/> is set); otherwise, <see langword="false"/>, also for <see langword="null"/>.
        /// </returns>
        public bool TryParseKeyValue(
            char separator,
            [NotNullWhen(true)] out string? key,
            [NotNullWhen(true)] out string? itemValue,
            bool allowEmptyValue = false)
        {
            key = null;
            itemValue = null;
            var index = value?.IndexOf(separator, StringComparison.Ordinal) ?? -1;
            if (index <= 0 ||
                (!allowEmptyValue && index == value!.Length - 1))
            {
                return false;
            }

            key = value!.Substring(0, index);
            itemValue = value.Substring(index + 1);
            return true;
        }

        /// <summary>
        /// Determines whether the string contains at least one of <paramref name="values"/>, for example to filter a
        /// list by the words typed in a search box.
        /// </summary>
        /// <param name="values">The texts to look for; <see langword="null"/> entries are ignored.</param>
        /// <param name="comparison">How to compare; ordinal by default.</param>
        /// <returns>
        /// <see langword="true"/> if the string contains any of the values; otherwise, <see langword="false"/>,
        /// also when the string is <see langword="null"/> or there are no values.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
        public bool ContainsAny(
            IEnumerable<string> values,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(values);

            if (value is null)
            {
                return false;
            }

            foreach (var item in values)
            {
                if (item is not null && value.Contains(item, comparison))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Determines whether the string contains every one of <paramref name="values"/>, for example to match a list
        /// item against all the words typed in a search box.
        /// </summary>
        /// <param name="values">The texts to look for; <see langword="null"/> entries are ignored.</param>
        /// <param name="comparison">How to compare; ordinal by default.</param>
        /// <returns>
        /// <see langword="true"/> if the string contains all of the values, or there are no values; otherwise,
        /// <see langword="false"/>, always when the string is <see langword="null"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
        public bool ContainsAll(
            IEnumerable<string> values,
            StringComparison comparison = StringComparison.Ordinal)
        {
            ArgumentNullException.ThrowIfNull(values);

            if (value is null)
            {
                return false;
            }

            foreach (var item in values)
            {
                if (item is not null && !value.Contains(item, comparison))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <param name="base64Data">The base64 data.</param>
    extension(string base64Data)
    {
        /// <summary>
        /// Converts to stream from base64.
        /// </summary>
        public Stream? ToStreamFromBase64()
        {
            if (string.IsNullOrEmpty(base64Data))
            {
                return null;
            }

            var bytes = Convert.FromBase64String(base64Data);
            var stream = new MemoryStream();
            stream.Write(bytes, 0, bytes.Length);
            stream.Seek(0, SeekOrigin.Begin);
            return stream;
        }
    }

#if NET9_0_OR_GREATER
    /// <param name="template">The format string containing placeholders.</param>
    extension(string template)
    {
        /// <summary>
        /// Formats a string template by replacing placeholders with corresponding argument values.
        /// </summary>
        /// <param name="arg0">The first required argument to replace a placeholder.</param>
        /// <param name="arg1">Optional argument for placeholder replacement.</param>
        /// <param name="arg2">Optional argument for placeholder replacement.</param>
        /// <param name="arg3">Optional argument for placeholder replacement.</param>
        /// <param name="arg4">Optional argument for placeholder replacement.</param>
        /// <param name="arg5">Optional argument for placeholder replacement.</param>
        /// <param name="arg6">Optional argument for placeholder replacement.</param>
        /// <param name="arg7">Optional argument for placeholder replacement.</param>
        /// <param name="arg8">Optional argument for placeholder replacement.</param>
        /// <param name="arg9">Optional argument for placeholder replacement.</param>
        /// <param name="comparison">Use comparison with default <see langword="StringComparison.OrdinalIgnoreCase" /> for key matching.</param>
        /// <param name="arg0Name">The name of <paramref name="arg0"/>, provided via <see cref="CallerArgumentExpressionAttribute"/>.</param>
        /// <param name="arg1Name">The name of <paramref name="arg1"/> (if provided), automatically inferred.</param>
        /// <param name="arg2Name">The name of <paramref name="arg2"/> (if provided), automatically inferred.</param>
        /// <param name="arg3Name">The name of <paramref name="arg3"/> (if provided), automatically inferred.</param>
        /// <param name="arg4Name">The name of <paramref name="arg4"/> (if provided), automatically inferred.</param>
        /// <param name="arg5Name">The name of <paramref name="arg5"/> (if provided), automatically inferred.</param>
        /// <param name="arg6Name">The name of <paramref name="arg6"/> (if provided), automatically inferred.</param>
        /// <param name="arg7Name">The name of <paramref name="arg7"/> (if provided), automatically inferred.</param>
        /// <param name="arg8Name">The name of <paramref name="arg8"/> (if provided), automatically inferred.</param>
        /// <param name="arg9Name">The name of <paramref name="arg9"/> (if provided), automatically inferred.</param>
        /// <returns>
        /// A formatted string where placeholders in <paramref name="template"/> are replaced with corresponding argument values.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="template"/> or <paramref name="arg0"/> is null.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the number of provided arguments does not match the number of placeholders in the template, 
        /// or if a placeholder does not match any argument.
        /// </exception>
        /// <remarks>
        /// - The method extracts placeholders from the template and ensures that the provided arguments match the placeholders.<br/>
        /// - Named placeholders (e.g., '{argName}') and indexed placeholders (e.g., '{0}') are supported.<br/>
        /// - Argument names are inferred using the <see cref="CallerArgumentExpressionAttribute"/> for better debugging.
        /// </remarks>
        [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        public string FormatWith(
            string arg0,
            string? arg1 = null,
            string? arg2 = null,
            string? arg3 = null,
            string? arg4 = null,
            string? arg5 = null,
            string? arg6 = null,
            string? arg7 = null,
            string? arg8 = null,
            string? arg9 = null,
            StringComparison comparison = StringComparison.OrdinalIgnoreCase,
            [CallerArgumentExpression("arg0")] string arg0Name = null!,
            [CallerArgumentExpression("arg1")] string? arg1Name = null,
            [CallerArgumentExpression("arg2")] string? arg2Name = null,
            [CallerArgumentExpression("arg3")] string? arg3Name = null,
            [CallerArgumentExpression("arg4")] string? arg4Name = null,
            [CallerArgumentExpression("arg5")] string? arg5Name = null,
            [CallerArgumentExpression("arg6")] string? arg6Name = null,
            [CallerArgumentExpression("arg7")] string? arg7Name = null,
            [CallerArgumentExpression("arg8")] string? arg8Name = null,
            [CallerArgumentExpression("arg9")] string? arg9Name = null)
        {
            ArgumentNullException.ThrowIfNull(template);
            ArgumentNullException.ThrowIfNull(arg0);

            var usedArgsCount = 1 + new[] { arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9 }
                .TakeWhile(x => x is not null)
                .Count();

            var placeholders = template.GetStringFormatParameterTemplatePlaceholders(useDoubleBracket: false);
            if (usedArgsCount != placeholders.Count)
            {
                throw new InvalidOperationException($"The template contains {placeholders.Count} placeholders, and the provided values are {usedArgsCount}");
            }

            var argValues = new[] { arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9 };
            var argNames = new[] { arg0Name, arg1Name, arg2Name, arg3Name, arg4Name, arg5Name, arg6Name, arg7Name, arg8Name, arg9Name };

            var dictionary = new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var placeholder in placeholders)
            {
                var key = placeholder.Trim('{', '}');

                var index = Array.IndexOf(argNames, key);
                if (index == -1)
                {
                    for (var i = 0; i < argNames.Length; i++)
                    {
                        if (argNames[i] == null)
                        {
                            break;
                        }

                        if (argNames[i]!.Contains('.', StringComparison.Ordinal) &&
                            argNames[i]!.EndsWith(key, comparison))
                        {
                            index = i;
                        }
                    }
                }

                if (index != -1 && index < usedArgsCount)
                {
                    dictionary.Add(key, argValues[index]!);
                }
                else if (int.TryParse(key, out var pos))
                {
                    if (pos < 0 || pos >= usedArgsCount)
                    {
                        throw new InvalidOperationException($"Placeholder index {pos} is out of range.");
                    }

                    dictionary.Add(placeholder, argValues[pos]!);
                }
                else
                {
                    throw new InvalidOperationException($"No argument matching placeholder '{key}'.");
                }
            }

            return template.SetStringFormatParameterTemplatePlaceholders(
                dictionary,
                useDoubleBracket: false,
                comparison: StringComparison.OrdinalIgnoreCase);
        }
    }
#endif

    /// <summary>
    /// The name-only parsing shared by <c>ToEnumByNameOrDefault</c> and <c>TryParseEnumByName</c>.
    /// </summary>
    private static bool TryParseEnumByNameCore<TEnum>(
        string? value,
        bool ignoreCase,
        out TEnum result)
        where TEnum : struct, Enum
    {
        result = default;

        var text = value.TrimToNull();
        if (text is null)
        {
            return false;
        }

        var parts = text.Split(',');
        if (parts.Length > 1 &&
            !typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return false;
        }

        var names = Enum.GetNames(typeof(TEnum));

        for (var i = 0; i < parts.Length; i++)
        {
            var name = FindEnumName(names, parts[i].Trim(), ignoreCase);
            if (name is null)
            {
                return false;
            }

            parts[i] = name;
        }

        return Enum.TryParse(string.Join(",", parts), ignoreCase: false, out result);
    }

    /// <summary>
    /// The lookup by value on the wire shared by <c>ToEnumByWireValueOrDefault</c> and <c>TryParseEnumByWireValue</c>;
    /// it uses the names the string-enum JSON converters read.
    /// </summary>
    private static bool TryParseEnumByWireValueCore<TEnum>(
        string? value,
        bool ignoreCase,
        out TEnum result)
        where TEnum : struct, Enum
    {
        var text = value.TrimToNull();
        if (text is not null &&
            EnumMemberNames<TEnum>.TryGetValue(text, ignoreCase, out result))
        {
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Finds the enum name that <paramref name="candidate"/> equals. An exact match wins over a case-insensitive one,
    /// so names that differ only in case resolve to the one written.
    /// </summary>
    private static string? FindEnumName(
        string[] names,
        string candidate,
        bool ignoreCase)
        => Array.Find(names, name => string.Equals(name, candidate, StringComparison.Ordinal))
           ?? (ignoreCase
               ? Array.Find(names, name => string.Equals(name, candidate, StringComparison.OrdinalIgnoreCase))
               : null);

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
    private static string NormalizeAccentsHelper(
        string value,
        LetterAccentType letterAccentType,
        bool decode,
        bool forLower,
        bool forUpper)
    {
        //// http://symbolcodes.tlt.psu.edu/web/codehtml.html
        ////-------------------------------------------------------------
        if (decode)
        {
            if (forLower)
            {
                // ReSharper disable once SwitchStatementMissingSomeCases
                // ReSharper disable StringLiteralTypo
                // ReSharper disable once ConvertSwitchStatementToSwitchExpression
                switch (letterAccentType)
                {
                    case LetterAccentType.Grave:
                        value = value
                            .Replace("&agrave;", "a", StringComparison.Ordinal)
                            .Replace("&egrave;", "e", StringComparison.Ordinal)
                            .Replace("&igrave;", "i", StringComparison.Ordinal)
                            .Replace("&ograve;", "o", StringComparison.Ordinal)
                            .Replace("&ugrave;", "u", StringComparison.Ordinal)
                            .Replace("&#224;", "a", StringComparison.Ordinal)
                            .Replace("&#232;", "e", StringComparison.Ordinal)
                            .Replace("&#236;", "i", StringComparison.Ordinal)
                            .Replace("&#242;", "o", StringComparison.Ordinal)
                            .Replace("&#249;", "u", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Acute:
                        value = value
                            .Replace("&aacute;", "a", StringComparison.Ordinal)
                            .Replace("&eacute;", "e", StringComparison.Ordinal)
                            .Replace("&iacute;", "i", StringComparison.Ordinal)
                            .Replace("&oacute;", "o", StringComparison.Ordinal)
                            .Replace("&uacute;", "u", StringComparison.Ordinal)
                            .Replace("&yacute;", "y", StringComparison.Ordinal)
                            .Replace("&#225;", "a", StringComparison.Ordinal)
                            .Replace("&#233;", "e", StringComparison.Ordinal)
                            .Replace("&#237;", "i", StringComparison.Ordinal)
                            .Replace("&#243;", "o", StringComparison.Ordinal)
                            .Replace("&#250;", "u", StringComparison.Ordinal)
                            .Replace("&#253;", "y", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Circumflex:
                        value = value
                            .Replace("&acirc;", "a", StringComparison.Ordinal)
                            .Replace("&ecirc;", "e", StringComparison.Ordinal)
                            .Replace("&icirc;", "i", StringComparison.Ordinal)
                            .Replace("&ocirc;", "o", StringComparison.Ordinal)
                            .Replace("&ucirc;", "u", StringComparison.Ordinal)
                            .Replace("&#226;", "a", StringComparison.Ordinal)
                            .Replace("&#234;", "e", StringComparison.Ordinal)
                            .Replace("&#238;", "i", StringComparison.Ordinal)
                            .Replace("&#244;", "o", StringComparison.Ordinal)
                            .Replace("&#251;", "u", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Tilde:
                        value = value
                            .Replace("&atilde;", "a", StringComparison.Ordinal)
                            .Replace("&ntilde;", "n", StringComparison.Ordinal)
                            .Replace("&otilde;", "o", StringComparison.Ordinal)
                            .Replace("&#227;", "a", StringComparison.Ordinal)
                            .Replace("&#241;", "n", StringComparison.Ordinal)
                            .Replace("&#245;", "o", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Umlaut:
                        value = value
                            .Replace("&auml;", "a", StringComparison.Ordinal)
                            .Replace("&euml;", "e", StringComparison.Ordinal)
                            .Replace("&iuml;", "i", StringComparison.Ordinal)
                            .Replace("&ouml;", "o", StringComparison.Ordinal)
                            .Replace("&uuml;", "u", StringComparison.Ordinal)
                            .Replace("&yuml;", "y", StringComparison.Ordinal)
                            .Replace("&#228;", "a", StringComparison.Ordinal)
                            .Replace("&#235;", "e", StringComparison.Ordinal)
                            .Replace("&#239;", "i", StringComparison.Ordinal)
                            .Replace("&#246;", "o", StringComparison.Ordinal)
                            .Replace("&#252;", "u", StringComparison.Ordinal)
                            .Replace("&#255;", "y", StringComparison.Ordinal);
                        break;
                    default:
                        throw new SwitchCaseDefaultException(letterAccentType);
                } // ReSharper restore StringLiteralTypo
            }

            if (forUpper)
            {
                // ReSharper disable once SwitchStatementMissingSomeCases
                // ReSharper disable StringLiteralTypo
                // ReSharper disable once ConvertSwitchStatementToSwitchExpression
                switch (letterAccentType)
                {
                    case LetterAccentType.Grave:
                        value = value
                            .Replace("&Agrave;", "A", StringComparison.Ordinal)
                            .Replace("&Egrave;", "E", StringComparison.Ordinal)
                            .Replace("&Igrave;", "I", StringComparison.Ordinal)
                            .Replace("&Ograve;", "O", StringComparison.Ordinal)
                            .Replace("&Ugrave;", "U", StringComparison.Ordinal)
                            .Replace("&#192;", "A", StringComparison.Ordinal)
                            .Replace("&#200;", "E", StringComparison.Ordinal)
                            .Replace("&#204;", "I", StringComparison.Ordinal)
                            .Replace("&#210;", "O", StringComparison.Ordinal)
                            .Replace("&#217;", "U", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Acute:
                        value = value
                            .Replace("&Aacute;", "A", StringComparison.Ordinal)
                            .Replace("&Eacute;", "E", StringComparison.Ordinal)
                            .Replace("&Iacute;", "I", StringComparison.Ordinal)
                            .Replace("&Oacute;", "O", StringComparison.Ordinal)
                            .Replace("&Uacute;", "U", StringComparison.Ordinal)
                            .Replace("&Yacute;", "Y", StringComparison.Ordinal)
                            .Replace("&#193;", "A", StringComparison.Ordinal)
                            .Replace("&#201;", "E", StringComparison.Ordinal)
                            .Replace("&#205;", "I", StringComparison.Ordinal)
                            .Replace("&#211;", "O", StringComparison.Ordinal)
                            .Replace("&#218;", "U", StringComparison.Ordinal)
                            .Replace("&#221;", "Y", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Circumflex:
                        value = value
                            .Replace("&Acirc;", "A", StringComparison.Ordinal)
                            .Replace("&Ecirc;", "E", StringComparison.Ordinal)
                            .Replace("&Icirc;", "I", StringComparison.Ordinal)
                            .Replace("&Ocirc;", "O", StringComparison.Ordinal)
                            .Replace("&Ucirc;", "U", StringComparison.Ordinal)
                            .Replace("&#194;", "A", StringComparison.Ordinal)
                            .Replace("&#202;", "E", StringComparison.Ordinal)
                            .Replace("&#206;", "I", StringComparison.Ordinal)
                            .Replace("&#212;", "O", StringComparison.Ordinal)
                            .Replace("&#219;", "U", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Tilde:
                        value = value
                            .Replace("&#195;", "A", StringComparison.Ordinal)
                            .Replace("&#209;", "N", StringComparison.Ordinal)
                            .Replace("&#213;", "O", StringComparison.Ordinal);
                        break;
                    case LetterAccentType.Umlaut:
                        value = value
                            .Replace("&#196;", "A", StringComparison.Ordinal)
                            .Replace("&#203;", "E", StringComparison.Ordinal)
                            .Replace("&#207;", "I", StringComparison.Ordinal)
                            .Replace("&#214;", "O", StringComparison.Ordinal)
                            .Replace("&#220;", "U", StringComparison.Ordinal)
                            .Replace("&#159;", "Y", StringComparison.Ordinal);
                        break;
                    default:
                        throw new SwitchCaseDefaultException(letterAccentType);
                } // ReSharper restore StringLiteralTypo
            }
        }

        if (forLower)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases
            // ReSharper disable once ConvertSwitchStatementToSwitchExpression
            switch (letterAccentType)
            {
                case LetterAccentType.Grave:
                    value = value
                        .Replace("à", "a", StringComparison.Ordinal)
                        .Replace("è", "e", StringComparison.Ordinal)
                        .Replace("ì", "i", StringComparison.Ordinal)
                        .Replace("ò", "o", StringComparison.Ordinal)
                        .Replace("ù", "u", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Acute:
                    value = value
                        .Replace("á", "a", StringComparison.Ordinal)
                        .Replace("é", "e", StringComparison.Ordinal)
                        .Replace("í", "i", StringComparison.Ordinal)
                        .Replace("ó", "o", StringComparison.Ordinal)
                        .Replace("ú", "u", StringComparison.Ordinal)
                        .Replace("ý", "y", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Circumflex:
                    value = value
                        .Replace("â", "a", StringComparison.Ordinal)
                        .Replace("ê", "e", StringComparison.Ordinal)
                        .Replace("î", "i", StringComparison.Ordinal)
                        .Replace("ô", "o", StringComparison.Ordinal)
                        .Replace("û", "u", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Tilde:
                    value = value
                        .Replace("ã", "a", StringComparison.Ordinal)
                        .Replace("ñ", "n", StringComparison.Ordinal)
                        .Replace("õ", "o", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Umlaut:
                    value = value
                        .Replace("ä", "a", StringComparison.Ordinal)
                        .Replace("ë", "e", StringComparison.Ordinal)
                        .Replace("ï", "i", StringComparison.Ordinal)
                        .Replace("ö", "o", StringComparison.Ordinal)
                        .Replace("ü", "u", StringComparison.Ordinal)
                        .Replace("ÿ", "y", StringComparison.Ordinal);
                    break;
                default:
                    throw new SwitchCaseDefaultException(letterAccentType);
            }
        }

        // ReSharper disable once InvertIf
        if (forUpper)
        {
            // ReSharper disable once SwitchStatementMissingSomeCases
            // ReSharper disable once ConvertSwitchStatementToSwitchExpression
            switch (letterAccentType)
            {
                case LetterAccentType.Grave:
                    value = value
                        .Replace("À", "A", StringComparison.Ordinal)
                        .Replace("È", "E", StringComparison.Ordinal)
                        .Replace("Ì", "I", StringComparison.Ordinal)
                        .Replace("Ò", "O", StringComparison.Ordinal)
                        .Replace("Ù", "U", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Acute:
                    value = value
                        .Replace("Á", "A", StringComparison.Ordinal)
                        .Replace("É", "E", StringComparison.Ordinal)
                        .Replace("Í", "I", StringComparison.Ordinal)
                        .Replace("Ó", "O", StringComparison.Ordinal)
                        .Replace("Ú", "U", StringComparison.Ordinal)
                        .Replace("Ý", "Y", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Circumflex:
                    value = value
                        .Replace("Â", "A", StringComparison.Ordinal)
                        .Replace("Ê", "E", StringComparison.Ordinal)
                        .Replace("Î", "I", StringComparison.Ordinal)
                        .Replace("Ô", "O", StringComparison.Ordinal)
                        .Replace("Û", "U", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Tilde:
                    value = value
                        .Replace("Ã", "A", StringComparison.Ordinal)
                        .Replace("Ñ", "N", StringComparison.Ordinal)
                        .Replace("Õ", "O", StringComparison.Ordinal);
                    break;
                case LetterAccentType.Umlaut:
                    value = value
                        .Replace("Ä", "A", StringComparison.Ordinal)
                        .Replace("Ë", "E", StringComparison.Ordinal)
                        .Replace("Ï", "I", StringComparison.Ordinal)
                        .Replace("Ö", "O", StringComparison.Ordinal)
                        .Replace("Ü", "U", StringComparison.Ordinal)
                        .Replace("Ÿ", "Y", StringComparison.Ordinal);
                    break;
                default:
                    throw new SwitchCaseDefaultException(letterAccentType);
            }
        }

        return value;
    }
}