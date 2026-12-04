// ReSharper disable SwitchStatementHandlesSomeKnownEnumValuesWithDefault
// ReSharper disable once CheckNamespace
namespace System;

/// <summary>
/// StringHasIsExtensions.
/// </summary>
[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
public static class StringHasIsExtensions
{
#if NET9_0_OR_GREATER
    private static readonly Buffers.SearchValues<char> AlphaChars = Buffers.SearchValues.Create("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ");
    private static readonly Buffers.SearchValues<char> AlphaNumericChars = Buffers.SearchValues.Create("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789");
    private static readonly Buffers.SearchValues<char> NumericChars = Buffers.SearchValues.Create("0123456789");
#else
    private static readonly Lazy<Regex> RxAlpha = new(() => new Regex("[^a-zA-Z]", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxAlphaNumeric = new(() => new Regex("[^a-zA-Z0-9]", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxNumeric = new(() => new Regex("[^0-9]", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

    private static readonly Lazy<Regex> RxEmailAddress = new(() => new Regex(@"^(([A-Za-z0-9]+_+)|([A-Za-z0-9]+\-+)|([A-Za-z0-9]+\.+)|([A-Za-z0-9]+\++))*[A-Za-z0-9]+@((\w+\-+)|(\w+\.))*\w{1,63}\.[a-zA-Z]{2,63}$", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxMacAddress = new(() => new Regex(@"^(?:(?:[0-9A-Fa-f]{2}[:\-]){5}[0-9A-Fa-f]{2}|[0-9A-Fa-f]{12}|[0-9A-Fa-f]{4}\.[0-9A-Fa-f]{4}\.[0-9A-Fa-f]{4})$", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxGuid = new(() => new Regex(@"^(\{){0,1}[0-9a-fA-F]{8}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{4}\-[0-9a-fA-F]{12}(\}){0,1}$", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxKey = new(() => new Regex(@"^([a-zA-Z]+[a-zA-Z0-9_]+$)", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxHtmlTags = new(() => new Regex(@"<[^>]+>", RegexOptions.Multiline | RegexOptions.Compiled, TimeSpan.FromSeconds(5)));
    private static readonly Lazy<Regex> RxSingleWord = new(() => new Regex(@"^((?!-)+)([a-zA-Z_-]+$).*((?<!-)+)", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
    private static readonly Lazy<Regex> RxHostName = new(() => new Regex(@"^(?=.{1,253}\.?$)(?!-)[A-Za-z0-9-]{1,63}(?<!-)(\.(?!-)[A-Za-z0-9-]{1,63}(?<!-))*\.?$", RegexOptions.Singleline | RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

    /// <param name="value">The value.</param>
    extension(string value)
    {
        /// <summary>
        /// Determines whether [has HTML tags] [the specified value].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [has HTML tags] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool HasHtmlTags()
            => !string.IsNullOrEmpty(value) &&
               RxHtmlTags.Value.IsMatch(value);

        /// <summary>
        /// Determines whether the specified value is true.
        /// </summary>
        public bool IsTrue()
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            value = value.Trim();
            return value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("yes", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified value is false.
        /// </summary>
        public bool IsFalse()
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            value = value.Trim();
            return value.Equals("false", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("0", StringComparison.OrdinalIgnoreCase) ||
                   value.Equals("no", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified value is alpha [a-zA-Z].
        /// </summary>
        /// <returns>
        ///    <see langword="true" /> if the specified value is alpha [a-zA-Z]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsAlphaOnly()
#if NET9_0_OR_GREATER
            => !string.IsNullOrEmpty(value) && !value.AsSpan().ContainsAnyExcept(AlphaChars);
#else
            => !string.IsNullOrEmpty(value) && !RxAlpha.Value.IsMatch(value);
#endif

        /// <summary>
        /// Determines whether the specified value is alpha-numeric [a- z, A-Z, 0-9].
        /// </summary>
        /// <returns>
        ///    <see langword="true" /> if the specified value is alpha-numeric [a- z, A-Z, 0-9]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsAlphaNumericOnly()
#if NET9_0_OR_GREATER
            => !string.IsNullOrEmpty(value) && !value.AsSpan().ContainsAnyExcept(AlphaNumericChars);
#else
            => !string.IsNullOrEmpty(value) && !RxAlphaNumeric.Value.IsMatch(value);
#endif

        /// <summary>
        /// Determines whether the specified value is a date.
        /// </summary>
        /// <returns><see langword="true" /> if the specified value is a date; otherwise, <see langword="false" />.</returns>
        public bool IsDate()
            => !string.IsNullOrEmpty(value) &&
               value.IsDate(CultureInfo.InvariantCulture);

        /// <summary>
        /// Determines whether the specified culture information is date.
        /// </summary>
        /// <param name="cultureInfo">The culture information.</param>
        /// <returns>
        ///   <see langword="true" /> if the specified culture information is date; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsDate(CultureInfo cultureInfo)
            => !string.IsNullOrEmpty(value) &&
               DateTime.TryParse(value, cultureInfo, DateTimeStyles.None, out _);

        /// <summary>
        /// Determines whether the specified value is digit [0-9].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified value is digit [0-9]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsDigitOnly()
            => IsNumericOnly(value);

        /// <summary>
        /// Determines whether [is format json].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [is format json] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsFormatJson()
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            value = value.Trim();
            return (value.StartsWith('{') && value.EndsWith('}')) ||
                   (value.StartsWith('[') && value.EndsWith(']'));
        }

        /// <summary>
        /// Determines whether [is format XML].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [is format XML] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsFormatXml()
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            value = value.Trim();
            return value.StartsWith('<') && value.EndsWith('>');
        }

        /// <summary>
        /// Determines whether the specified string is a System.Guid.
        /// </summary>
        /// <returns><see langword="true" /> if the specified string is a System.Guid; otherwise, <see langword="false" />.</returns>
        public bool IsGuid()
            => RxGuid.Value.IsMatch(value);

        /// <summary>
        /// Determines whether the specified string is a System.Guid.
        /// </summary>
        /// <param name="output">If value is valid, output will be System.Guid passed from value; otherwise output will be System.Guid.Empty.</param>
        /// <returns><see langword="true" /> if the specified string is a System.Guid; otherwise, <see langword="false" />.</returns>
        public bool IsGuid(out Guid output)
        {
            output = Guid.Empty;

            if (!RxGuid.Value.IsMatch(value))
            {
                return false;
            }

            output = new Guid(value);
            return true;
        }

        /// <summary>
        /// Determines whether the specified value is key.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified value is key; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsKey()
            => !string.IsNullOrEmpty(value) &&
               RxKey.Value.IsMatch(value);

        /// <summary>
        /// Determines whether the specified string length is even.
        /// </summary>
        /// <returns><see langword="true" /> if the specified string length is even; otherwise, <see langword="false" />.</returns>
        public bool IsLengthEven()
            => !string.IsNullOrEmpty(value) &&
               value.Length.IsEven();

        /// <summary>
        /// Determines whether the specified value is numeric [0-9].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified value is numeric [0-9]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsNumericOnly()
#if NET9_0_OR_GREATER
            => !string.IsNullOrEmpty(value) && !value.AsSpan().ContainsAnyExcept(NumericChars);
#else
            => !string.IsNullOrEmpty(value) && !RxNumeric.Value.IsMatch(value);
#endif

        /// <summary>
        /// Determines whether the specified value is sentence.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified value is sentence; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsSentence()
            => !string.IsNullOrEmpty(value) &&
               value
                   .TrimExtended()
                   .Split(' ').Length > 1;

        /// <summary>
        /// Determines whether [is string format parameters balanced] [the specified value].
        /// </summary>
        /// <param name="isNumeric">if set to <see langword="true" /> [is numeric].</param>
        /// <returns>
        ///   <see langword="true" /> if [is string format parameters balanced] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsStringFormatParametersBalanced(bool isNumeric = true)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            var countLeft = 0;
            var countRight = 0;

            foreach (var c in value)
            {
                if (c == '{')
                {
                    countLeft++;
                }
                else if (c == '}')
                {
                    countRight++;
                }
            }

            if (countLeft != countRight)
            {
                return false;
            }

            var sa = value.Split('{');

            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var s in sa)
            {
                if (!s.Contains('}', StringComparison.Ordinal))
                {
                    continue;
                }

                if (s.Count(x => x == '}') != 1)
                {
                    return false;
                }

                if (!isNumeric)
                {
                    continue;
                }

                var sas = s.Split('}');
                if (sas.Length == 0 || !int.TryParse(sas[0], NumberStyles.Any, GlobalizationConstants.EnglishCultureInfo, out _))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Determines whether the specified value is word.
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if the specified value is word; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsWord()
            => !string.IsNullOrEmpty(value) &&
               RxSingleWord.Value.IsMatch(value);

        /// <summary>
        /// Determines whether [is first character lower case].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [is first character lower case] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsFirstCharacterLowerCase()
            => !string.IsNullOrEmpty(value) &&
               char.IsLower(value[0]);

        /// <summary>
        /// Determines whether [is first character upper case].
        /// </summary>
        /// <returns>
        ///   <see langword="true" /> if [is first character upper case] [the specified value]; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsFirstCharacterUpperCase()
            => !string.IsNullOrEmpty(value) &&
               char.IsUpper(value[0]);

        /// <summary>
        /// Determines whether [is casing style valid] [the specified casing style].
        /// </summary>
        /// <param name="casingStyle">The casing style.</param>
        /// <returns>
        ///   <see langword="true" /> if [is casing style valid] [the specified casing style]; otherwise, <see langword="false" />.
        /// </returns>
        [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
        [SuppressMessage("Critical Code Smell", "S3776:Cognitive Complexity of methods should not be too high", Justification = "OK.")]
        public bool IsCasingStyleValid(CasingStyle casingStyle)
        {
            if (string.IsNullOrEmpty(value))
            {
                return true;
            }

            switch (casingStyle)
            {
                case CasingStyle.CamelCase:
                    if (value.IsFirstCharacterUpperCase() ||
                        value.IndexOfAny(new[] { ' ', '-', '_' }) != -1)
                    {
                        return false;
                    }

                    if (value.Length > 1)
                    {
                        for (var i = 0; i < value.Length - 1; i++)
                        {
                            if (char.IsUpper(value[i]) && char.IsUpper(value[i + 1]))
                            {
                                return false;
                            }
                        }
                    }

                    break;
                case CasingStyle.KebabCase:
                    if (value.Any(char.IsUpper) ||
                        value.IndexOfAny(new[] { ' ', '_' }) != -1)
                    {
                        return false;
                    }

                    break;
                case CasingStyle.PascalCase:
                    if (value.IsFirstCharacterLowerCase() ||
                        value.IndexOfAny(new[] { ' ', '-', '_' }) != -1)
                    {
                        return false;
                    }

                    if (value.Length > 1 && char.IsUpper(value[1]))
                    {
                        return false;
                    }

                    break;
                case CasingStyle.SnakeCase:
                    if (value.Any(char.IsUpper) ||
                        value.IndexOfAny(new[] { ' ', '-' }) != -1)
                    {
                        return false;
                    }

                    break;
                case CasingStyle.UpperSnakeCase:
                    if (value.Any(char.IsLower) ||
                        value.IndexOfAny(new[] { ' ', '-' }) != -1)
                    {
                        return false;
                    }

                    break;
                default:
                    throw new SwitchCaseDefaultException(casingStyle);
            }

            return true;
        }

        /// <summary>
        /// Determines whether the specified value is a valid email address.
        /// </summary>
        /// <returns><see langword="true" /> if the specified value is a valid email address; otherwise, <see langword="false" />.</returns>
        public bool IsEmailAddress()
            => !string.IsNullOrEmpty(value) &&
               RxEmailAddress.Value.IsMatch(value);

        /// <summary>
        /// Determines whether the specified value is a valid URI with any supported scheme.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid URI; otherwise, <see langword="false" />.</returns>
        public bool IsUri()
            => UriAttribute.Default.IsValid(value);

        /// <summary>
        /// Determines whether the specified value is a valid HTTP or HTTPS URI.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid http:// or https:// URI; otherwise, <see langword="false" />.</returns>
        public bool IsUriHttpOrHttps()
            => UriAttribute.IsValidHttpOrHttps(value);

        /// <summary>
        /// Determines whether the specified value is a valid OPC TCP URI.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid opc.tcp:// URI; otherwise, <see langword="false" />.</returns>
        public bool IsUriOpcTcp()
            => UriAttribute.IsValidOpcTcp(value);

        /// <summary>
        /// Determines whether the specified value is a syntactically valid DNS host name (RFC 1123).
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid host name; otherwise, <see langword="false" />.</returns>
        /// <remarks>
        /// Accepts single-label names (e.g. <c>localhost</c>) and an optional trailing dot (e.g. <c>example.com.</c>).
        /// Each label is 1-63 ASCII alphanumeric/hyphen characters and may not start or end with a hyphen;
        /// the total length is limited to 253 characters. Underscores and raw Unicode (non-punycode IDN) are not allowed.
        /// Per RFC 1123 §2.1 the top-level (right-most) label must not be all-numeric, which also disambiguates
        /// host names from IPv4 addresses (e.g. <c>192.168.0.27</c> is rejected).
        /// This is a purely syntactic check and does not perform any DNS resolution.
        /// </remarks>
        public bool IsHostName()
        {
            if (string.IsNullOrEmpty(value) ||
                !RxHostName.Value.IsMatch(value))
            {
                return false;
            }

            var host = value.EndsWith('.')
                ? value[..^1]
                : value;

            var topLevelLabel = host[(host.LastIndexOf('.') + 1)..];

            return !topLevelLabel.All(char.IsDigit);
        }

        /// <summary>
        /// Determines whether the specified value is a valid IPv4 address.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid IPv4 address; otherwise, <see langword="false" />.</returns>
        /// <remarks>
        /// Only the strict dotted-decimal notation with four octets in the range 0-255 is accepted (e.g. <c>192.168.0.27</c>).
        /// Octets with leading zeros or a hexadecimal prefix (e.g. <c>192.168.0.027</c>, <c>0xC0.168.0.27</c>) are rejected,
        /// since they are interpreted as octal/hexadecimal by <see cref="IPAddress.TryParse(string, out IPAddress)" />
        /// and thereby silently resolve to a different address than the one written.
        /// </remarks>
        public bool IsIPv4Address()
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            var octets = value.Split('.');

            return octets.Length == 4 &&
                   Array.TrueForAll(octets, IsIPv4Octet);
        }

        /// <summary>
        /// Determines whether the specified value is a valid IPv6 address.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid IPv6 address; otherwise, <see langword="false" />.</returns>
        /// <remarks>
        /// Accepts an optional zone identifier (e.g. <c>fe80::1%eth0</c>) and an embedded IPv4 address (e.g. <c>::ffff:192.168.0.27</c>).
        /// The URI notations with brackets and port (e.g. <c>[::1]</c>, <c>[::1]:80</c>), an empty zone identifier (e.g. <c>fe80::1%</c>)
        /// and an embedded IPv4 address that is not valid according to <see cref="IsIPv4Address" /> are rejected,
        /// although they are accepted by <see cref="IPAddress.TryParse(string, out IPAddress)" />.
        /// </remarks>
        public bool IsIPv6Address()
        {
            if (string.IsNullOrEmpty(value) ||
                value[0] == '[' ||
                value[value.Length - 1] == '%')
            {
                return false;
            }

            var zoneIndex = value.IndexOf("%", StringComparison.Ordinal);
            var addressPart = zoneIndex < 0
                ? value
                : value.Substring(0, zoneIndex);

            var lastGroup = addressPart.Substring(addressPart.LastIndexOf(':') + 1);
            if (lastGroup.Contains('.', StringComparison.Ordinal) &&
                !lastGroup.IsIPv4Address())
            {
                return false;
            }

            return IPAddress.TryParse(value, out var address) &&
                   address.AddressFamily == AddressFamily.InterNetworkV6;
        }

        /// <summary>
        /// Determines whether the specified value is a valid IPv4 or IPv6 address.
        /// </summary>
        /// <returns><see langword="true" /> if the value is a valid IP address; otherwise, <see langword="false" />.</returns>
        public bool IsIPAddress()
            => value.IsIPv4Address() ||
               value.IsIPv6Address();

        /// <summary>
        /// Determines whether the value names another machine: an IP address that is remote (see
        /// <see cref="System.Net.IPAddressExtensions"/>), or a host name other than <c>localhost</c>.
        /// </summary>
        /// <remarks>
        /// No DNS lookup is made, so any valid host name other than <c>localhost</c> (or a name under
        /// <c>.localhost</c>) counts as remote. IPv6 addresses may be written in square brackets.
        /// </remarks>
        /// <returns>
        /// <see langword="true"/> if the value is a remote IP address or a host name other than <c>localhost</c>;
        /// otherwise, <see langword="false"/>, also when it is empty or not a valid address or host name.
        /// </returns>
        public bool IsRemoteHost()
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var host = value.Trim();
            if (host.Length > 2 && host[0] == '[' && host[host.Length - 1] == ']')
            {
                host = host.Substring(1, host.Length - 2);
            }

            if (host.IsIPAddress() &&
                IPAddress.TryParse(host, out var address))
            {
                return address.IsRemoteAddress();
            }

            if (!host.IsHostName())
            {
                return false;
            }

            var name = host.TrimEnd('.');
            return !name.Equals("localhost", StringComparison.OrdinalIgnoreCase) &&
                   !name.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Determines whether the specified value is a valid TCP/UDP port number.
        /// </summary>
        /// <returns>
        /// <see langword="true" /> if the value parses to an integer in the range 1–65535; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsPort()
            => !string.IsNullOrEmpty(value) &&
               int.TryParse(value, NumberStyles.None, GlobalizationConstants.EnglishCultureInfo, out var port) &&
               port is >= 1 and <= 65535;

        /// <summary>
        /// Determines whether the specified value is a valid MAC address.
        /// </summary>
        /// <returns>
        /// <see langword="true" /> if the value is a valid 48-bit MAC address; otherwise, <see langword="false" />.
        /// </returns>
        /// <remarks>
        /// Accepts the three most common notations: colon-separated (<c>AA:BB:CC:DD:EE:FF</c>),
        /// hyphen-separated (<c>AA-BB-CC-DD-EE-FF</c>), and dot-separated Cisco style (<c>AABB.CCDD.EEFF</c>),
        /// as well as the compact twelve-hex-digit form (<c>AABBCCDDEEFF</c>).
        /// The check is case-insensitive.
        /// </remarks>
        public bool IsMacAddress()
            => !string.IsNullOrEmpty(value) &&
               RxMacAddress.Value.IsMatch(value);
    }

    /// <param name="a">a.</param>
    extension(string a)
    {
        /// <summary>
        /// Determines whether the specified b is equal.
        /// </summary>
        /// <param name="b">The b.</param>
        /// <param name="comparison">The string comparison - default is 'Ordinal'.</param>
        /// <param name="treatNullAsEmpty">if set to <see langword="true" /> [treat null as empty].</param>
        /// <param name="useNormalizeAccents">if set to <see langword="true" /> [use normalize accents].</param>
        /// <returns>
        ///   <see langword="true" /> if the specified b is equal; otherwise, <see langword="false" />.
        /// </returns>
        [SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "OK.")]
        [SuppressMessage("Major Bug", "S2259:Null pointers should not be dereferenced", Justification = "OK.")]
        [SuppressMessage("Style", "MA0003:Add parameter name to improve readability", Justification = "OK.")]
        public bool IsEqual(
            string b,
            StringComparison comparison = StringComparison.Ordinal,
            bool treatNullAsEmpty = true,
            bool useNormalizeAccents = false)
        {
            if (string.Equals(a, null, StringComparison.Ordinal) && string.Equals(b, null, StringComparison.Ordinal))
            {
                return true;
            }

            if (treatNullAsEmpty && string.IsNullOrEmpty(a) && string.IsNullOrEmpty(b))
            {
                return true;
            }

            if (string.Equals(a, null, StringComparison.Ordinal))
            {
                return false;
            }

            return useNormalizeAccents
                ? a
                    .NormalizeAccents()
                    .Equals(b.NormalizeAccents(), comparison)
                : a.Equals(b, comparison);
        }
    }

    /// <param name="cvrNumber">The CVR number.</param>
    extension(string cvrNumber)
    {
        /// <summary>
        /// Determines whether the specified company CVR number is a valid number.
        /// </summary>
        /// <remarks>This works only for Danish companies.</remarks>
        /// <returns>
        ///   <see langword="true" /> if the specified company CVR number is a valid number; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsCompanyCvrNumber()
        {
            if (string.IsNullOrEmpty(cvrNumber) ||
                !IsDigitOnly(cvrNumber))
            {
                return false;
            }

            cvrNumber = cvrNumber.Trim();
            if (cvrNumber.Length != 8)
            {
                return false;
            }

            var validate = new[] { 2, 7, 6, 5, 4, 3, 2 };
            var sum = 0;

            for (var i = 0; i < 7; i++)
            {
                sum += (cvrNumber[i] - '0') * validate[i];
            }

            var lastDigit = cvrNumber[7] - '0';
            if (sum % 11 == 0 && lastDigit == 0)
            {
                return true;
            }

            return (11 - (sum % 11)) == lastDigit;
        }
    }

    /// <param name="pNumber">The p number.</param>
    extension(string pNumber)
    {
        /// <summary>
        /// Determines whether the specified company P number is a valid number.
        /// </summary>
        /// <returns>
        /// <see langword="true" /> if the specified company P number is a valid number; otherwise, <see langword="false" />.
        /// </returns>
        public bool IsCompanyPNumber()
        {
            if (string.IsNullOrEmpty(pNumber) ||
                !IsDigitOnly(pNumber))
            {
                return false;
            }

            pNumber = pNumber.Trim();
            return pNumber.Length == 10;
        }
    }

    /// <param name="cprNumber">The CPR number.</param>
    extension(string cprNumber)
    {
        /// <summary>
        /// Determines whether the specified person CPR number is a valid number.
        /// </summary>
        /// <returns><see langword="true" /> if the specified person CPR number is a valid number; otherwise, <see langword="false" />.</returns>
        public bool IsPersonCprNumber()
        {
            if (string.IsNullOrEmpty(cprNumber))
            {
                return false;
            }

            cprNumber = string.Concat(cprNumber.Where(static c => c is not (' ' or '-' or '/' or '.' or ':')));
            if (!IsDigitOnly(cprNumber))
            {
                return false;
            }

            if (cprNumber.Length != 9 && cprNumber.Length != 10)
            {
                return false;
            }

            if (cprNumber.Length == 9)
            {
                cprNumber = "0" + cprNumber;
            }

            int[] c = { 4, 3, 2, 7, 6, 5, 4, 3, 2, 1 };
            var temp = 0;

            for (var i = 0; i < 10; i++)
            {
                temp += c[i] * (cprNumber[i] - '0');
            }

            return temp % 11 == 0;
        }
    }

    private static bool IsIPv4Octet(string octet)
        => octet.Length is >= 1 and <= 3 &&
           (octet.Length == 1 || octet[0] != '0') &&
           int.TryParse(octet, NumberStyles.None, GlobalizationConstants.EnglishCultureInfo, out var number) &&
           number <= 255;
}