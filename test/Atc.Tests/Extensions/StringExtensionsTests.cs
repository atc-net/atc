// ReSharper disable StringLiteralTypo
namespace Atc.Tests.Extensions;

[SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments", Justification = "OK.")]
public class StringExtensionsTests
{
    [Theory]
    [InlineData(new[] { 4, 7 }, "Hallo world", "o")]
    public void IndexersOf(
        int[] expected,
        string input,
        string pattern)
        => Assert.Equal(expected, input.IndexersOf(pattern));

    [Theory]
    [InlineData(new[] { 4, 7, 24 }, "Hallo world. Over the  top.", "o", false)]
    [InlineData(new[] { 4, 7, 13, 24 }, "Hallo world. Over the  top.", "o", true)]
    public void IndexersOf_IgnoreCaseSensitive(
        int[] expected,
        string input,
        string pattern,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, input.IndexersOf(pattern, ignoreCaseSensitive));

    [Theory]
    [InlineData(new[] { 4, 7, 24 }, "Hallo world. Over the  top.", "o", false, false)]
    [InlineData(new[] { 4, 7, 13, 24 }, "Hallo world. Over the  top.", "o", true, false)]
    [InlineData(new[] { 5, 8, 25 }, "Hallo world. Over the  top.", "o", false, true)]
    [InlineData(new[] { 5, 8, 14, 25 }, "Hallo world. Over the  top.", "o", true, true)]
    public void IndexersOf_IgnoreCaseSensitive_UseEndOfPatternToMatch(
        int[] expected,
        string input,
        string pattern,
        bool ignoreCaseSensitive,
        bool useEndOfPatternToMatch)
        => Assert.Equal(expected, input.IndexersOf(pattern, ignoreCaseSensitive, useEndOfPatternToMatch));

    [Theory]
    [InlineData(new[] { 4, 7 }, "Hallo world", "o")]
    [InlineData(new[] { 4, 7, 13, 24 }, "Hallo world. Over the  top.", "o")]
    public void IndexersOf_Span(
        int[] expected,
        string input,
        string pattern)
        => Assert.Equal(expected, input.AsSpan().IndexersOf(pattern.AsSpan()));

    [Theory]
    [InlineData(1, "Hallo-world")]
    [InlineData(2, "Hallo world")]
    [InlineData(2, "Hallo world .")]
    public void WordCount(
        int expected,
        string input)
        => Assert.Equal(expected, input.WordCount());

    [Theory]
    [InlineData("MyData", "MyData")]
    [InlineData("MyData", "List<MyData>")]
    [InlineData("MyData", "Hallo world List<MyData> HalloFoo")]
    [InlineData("MyData Foo", "MyData Foo")]
    [InlineData("MyDataListFoo", "MyDataListFoo")]
    public void GetValueBetweenLessAndGreaterThanCharsIfExist(
        string expected,
        string input)
        => Assert.Equal(expected, input.GetValueBetweenLessAndGreaterThanCharsIfExist());

    [Theory]
    [InlineData("MyData", "List<MyData>")]
    [InlineData("MyData", "MyData")]
    public void GetValueBetweenLessAndGreaterThanCharsIfExist_Span(
        string expected,
        string input)
        => Assert.Equal(expected, input.AsSpan().GetValueBetweenLessAndGreaterThanCharsIfExist().ToString());

    [Theory]
    [InlineData(0, "Hallo world")]
    [InlineData(2, "Hest {0}, {1}")]
    [InlineData(-1, "Hest {0, {1}")]
    [InlineData(-1, "Hest {a}, {1}")]
    [InlineData(1, "Hest {0}, {0}")]
    [InlineData(-1, "Hest {{0}, {0}")]
    [InlineData(-1, "Hest {0{0}}, {0}")]
    [InlineData(-1, "Hest {{0}0}, {0}")]
    public void GetStringFormatParameterNumericCount(
        int expected,
        string input)
        => Assert.Equal(expected, input.GetStringFormatParameterNumericCount());

    [Theory]
    [InlineData(0, "Hallo world")]
    [InlineData(1, "Hest {a}")]
    [InlineData(1, "Hest {a} {a}")]
    [InlineData(2, "Hest {a} {A}")]
    [InlineData(2, "Hest {a} {b}")]
    [InlineData(-1, "Hest {a, {1}")]
    [InlineData(-1, "Hest {a}, {1}")]
    [InlineData(-1, "Hest {0}, {0}")]
    [InlineData(-1, "Hest {{a}, {0}")]
    [InlineData(-1, "Hest {a{a}}, {a}")]
    [InlineData(-1, "Hest {{a}a}, {a}")]
    public void GetStringFormatParameterLiteralCount(
        int expected,
        string input)
        => Assert.Equal(expected, input.GetStringFormatParameterLiteralCount());

    [Theory]
    [InlineData(new string[] { }, "Hallo World")]
    [InlineData(new string[] { }, "Hallo World {0}-{1}")]
    [InlineData(new[] { "{{0}}", "{{1}}", "{{A1}}" }, "Hallo World {{0}}-{{1}}-{{A1}}")]
    public void GetStringFormatParameterTemplatePlaceholders(
        string[] expected,
        string input)
        => Assert.Equal(expected, input.GetStringFormatParameterTemplatePlaceholders(), StringComparer.Ordinal);

    [Theory]
    [InlineData(new string[] { }, "Hallo World", true)]
    [InlineData(new string[] { }, "Hallo World {0}-{1}", true)]
    [InlineData(new[] { "{{0}}", "{{1}}", "{{A1}}" }, "Hallo World {{0}}-{{1}}-{{A1}}", true)]
    [InlineData(new string[] { }, "Hallo World", false)]
    [InlineData(new[] { "{0}", "{1}" }, "Hallo World {0}-{1}", false)]
    [InlineData(new[] { "{0}", "{1}", "{A1}" }, "Hallo World {0}-{1}-{A1}", false)]
    public void GetStringFormatParameterTemplatePlaceholders_UseDoubleBracket(
        string[] expected,
        string input,
        bool useDoubleBracket)
        => Assert.Equal(expected, input.GetStringFormatParameterTemplatePlaceholders(useDoubleBracket), StringComparer.Ordinal);

    [Theory]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "0", "John", "1", "Doe", "A1", "42" })]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "{{0}}", "John", "{{1}}", "Doe", "{{A1}}", "42" })]
    public void SetStringFormatParameterTemplatePlaceholders(
        string expected,
        string input,
        string[] data)
    {
        // Arrange
        var replacements = new Dictionary<string, string>(StringComparer.Ordinal);

        for (var i = 0; i < data.Length; i += 2)
        {
            replacements.Add(data[i], data[i + 1]);
        }

        // Act
        var actual = input.SetStringFormatParameterTemplatePlaceholders(replacements);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "0", "John", "1", "Doe", "A1", "42" }, true)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "{{0}}", "John", "{{1}}", "Doe", "{{A1}}", "42" }, true)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {0}-{1}-{A1}", new[] { "0", "John", "1", "Doe", "A1", "42" }, false)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {0}-{1}-{A1}", new[] { "{0}", "John", "{1}", "Doe", "{A1}", "42" }, false)]
    public void SetStringFormatParameterTemplatePlaceholders_UseDoubleBracket(
        string expected,
        string input,
        string[] data,
        bool useDoubleBracket)
    {
        // Arrange
        var replacements = new Dictionary<string, string>(StringComparer.Ordinal);

        for (var i = 0; i < data.Length; i += 2)
        {
            replacements.Add(data[i], data[i + 1]);
        }

        // Act
        var actual = input.SetStringFormatParameterTemplatePlaceholders(replacements, useDoubleBracket);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "0", "John", "1", "Doe", "A1", "42" }, true, StringComparison.Ordinal)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "{{0}}", "John", "{{1}}", "Doe", "{{A1}}", "42" }, true, StringComparison.Ordinal)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {0}-{1}-{A1}", new[] { "0", "John", "1", "Doe", "A1", "42" }, false, StringComparison.Ordinal)]
    [InlineData("Hallo World John-Doe-42", "Hallo World {0}-{1}-{A1}", new[] { "{0}", "John", "{1}", "Doe", "{A1}", "42" }, false, StringComparison.Ordinal)]
    public void SetStringFormatParameterTemplatePlaceholders_UseDoubleBracket_Comparison(
        string expected,
        string input,
        string[] data,
        bool useDoubleBracket,
        StringComparison comparison)
    {
        // Arrange
        var replacements = new Dictionary<string, string>(StringComparer.Ordinal);

        for (var i = 0; i < data.Length; i += 2)
        {
            replacements.Add(data[i], data[i + 1]);
        }

        // Act
        var actual = input.SetStringFormatParameterTemplatePlaceholders(replacements, useDoubleBracket, comparison);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(false, "Hello, World!", TemplatePatternType.None)]
    [InlineData(true, "Hello [World]!", TemplatePatternType.SingleHardBrackets)]
    [InlineData(false, "Hello [World]!", TemplatePatternType.SingleCurlyBraces)]
    [InlineData(false, "Hello [World]!", TemplatePatternType.DoubleHardBrackets)]
    [InlineData(false, "Hello [World]!", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData(true, "Hello [[World]]!", TemplatePatternType.DoubleHardBrackets)]
    [InlineData(false, "Hello {World}!", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData(false, "Hello {World}!", TemplatePatternType.SingleHardBrackets)]
    [InlineData(true, "Hello {World}!", TemplatePatternType.SingleCurlyBraces)]
    [InlineData(false, "Hello {World}!", TemplatePatternType.DoubleHardBrackets)]
    [InlineData(false, "Hello {{World}}!", TemplatePatternType.DoubleHardBrackets)]
    [InlineData(true, "Hello {{World}}!", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData(false, "Hello World!", TemplatePatternType.All)]
    [InlineData(true, "Hello [World]!", TemplatePatternType.All)]
    [InlineData(true, "Hello {World}!", TemplatePatternType.All)]
    [InlineData(true, "Hello [[World]]!", TemplatePatternType.All)]
    [InlineData(true, "Hello {{World}}!", TemplatePatternType.All)]
    public void ContainsTemplatePattern(
        bool expected,
        string input,
        TemplatePatternType patternType)
        => Assert.Equal(expected, input.ContainsTemplatePattern(patternType));

    [Theory]
    [InlineData(new[] { "[World]" }, "Hello [World]!", TemplatePatternType.SingleHardBrackets, true)]
    [InlineData(new[] { "World" }, "Hello [World]!", TemplatePatternType.SingleHardBrackets, false)]
    [InlineData(new[] { "[[World]]" }, "Hello [[World]]!", TemplatePatternType.DoubleHardBrackets, true)]
    [InlineData(new[] { "World" }, "Hello [[World]]!", TemplatePatternType.DoubleHardBrackets, false)]
    [InlineData(new[] { "[World]" }, "Hello [World]!", TemplatePatternType.HardBrackets, true)]
    [InlineData(new[] { "World" }, "Hello [World]!", TemplatePatternType.HardBrackets, false)]
    [InlineData(new[] { "[[World]]" }, "Hello [[World]]!", TemplatePatternType.HardBrackets, true)]
    [InlineData(new[] { "World" }, "Hello [[World]]!", TemplatePatternType.HardBrackets, false)]
    [InlineData(new[] { "[Hello]", "[World]" }, "[Hello] [World]!", TemplatePatternType.HardBrackets, true)]
    [InlineData(new[] { "Hello", "World" }, "[Hello] [World]!", TemplatePatternType.HardBrackets, false)]
    [InlineData(new[] { "{World}" }, "Hello {World}!", TemplatePatternType.SingleCurlyBraces, true)]
    [InlineData(new[] { "World" }, "Hello {World}!", TemplatePatternType.SingleCurlyBraces, false)]
    [InlineData(new[] { "{{World}}" }, "Hello {{World}}!", TemplatePatternType.DoubleCurlyBraces, true)]
    [InlineData(new[] { "World" }, "Hello {{World}}!", TemplatePatternType.DoubleCurlyBraces, false)]
    [InlineData(new[] { "{World}" }, "Hello {World}!", TemplatePatternType.CurlyBraces, true)]
    [InlineData(new[] { "World" }, "Hello {World}!", TemplatePatternType.CurlyBraces, false)]
    [InlineData(new[] { "{{World}}" }, "Hello {{World}}!", TemplatePatternType.CurlyBraces, true)]
    [InlineData(new[] { "World" }, "Hello {{World}}!", TemplatePatternType.CurlyBraces, false)]
    [InlineData(new[] { "{Hello}", "{World}" }, "{Hello} {World}!", TemplatePatternType.CurlyBraces, true)]
    [InlineData(new[] { "Hello", "World" }, "{Hello} {World}!", TemplatePatternType.CurlyBraces, false)]
    [InlineData(new[] { "[Hello]", "{World}" }, "[Hello] {World}!", TemplatePatternType.All, true)]
    [InlineData(new[] { "Hello", "World" }, "[Hello] {World}!", TemplatePatternType.All, false)]
    [InlineData(new[] { "[Hello]", "[[Hello2]]", "{World}", "{{World2}}" }, "[Hello] {World}! [[Hello2]] {{World2}}", TemplatePatternType.All, true)]
    [InlineData(new[] { "Hello", "Hello2", "World", "World2" }, "[Hello] {World}! [[Hello2]] {{World2}}", TemplatePatternType.All, false)]
    public void GetTemplateKeys(
        string[] expected,
        string input,
        TemplatePatternType patternType,
        bool includePattern)
        => Assert.Equal(expected, input.GetTemplateKeys(patternType, includePattern));

    [Theory]
    [InlineData("World", 2, "Hello [World] and [World] again.", TemplatePatternType.SingleHardBrackets, false)]
    [InlineData("[World]", 2, "Hello [World] and [World] again.", TemplatePatternType.SingleHardBrackets, true)]
    [InlineData("World", 2, "Hello {World} and {World} again.", TemplatePatternType.SingleCurlyBraces, false)]
    [InlineData("{World}", 2, "Hello {World} and {World} again.", TemplatePatternType.SingleCurlyBraces, true)]
    public void GetUniqueTemplateKeysWithOccurrence(
        string expectedString,
        int expectedCount,
        string input,
        TemplatePatternType
            patternType,
        bool includePattern)
    {
        // Act
        var result = input.GetUniqueTemplateKeysWithOccurrence(patternType, includePattern);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(expectedString, result.Keys.First());
        Assert.Equal(expectedCount, result.Values.First());
    }

    [Fact]
    public void Replace_MultipleOldValues()
    {
        // Arrange
        var input = "Hello World, Hallo there!";
        var oldValues = new[] { "Hello", "Hallo" };
        var newValue = "Hi";

        // Act
        var actual = input.Replace(oldValues, newValue);

        // Assert
        Assert.Equal("Hi World, Hi there!", actual);
    }

    [Fact]
    public void Replace_WithStringComparison()
    {
        // Arrange
        var input = "Hello World, HELLO there!";
        var oldValues = new[] { "hello" };
        var newValue = "Hi";

        // Act
        var actual = input.Replace(oldValues, newValue, StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.Equal("Hi World, Hi there!", actual);
    }

    [Fact]
    public void Replace_NullSource()
    {
        // Arrange
        string? input = null;
        var oldValues = new[] { "Hello" };
        var newValue = "Hi";

        // Act
        var actual = input!.Replace(oldValues, newValue);

        // Assert
        Assert.Null(actual);
    }

    [Fact]
    public void Replace_NullOldValues()
    {
        // Arrange
        var input = "Hello World";
        IEnumerable<string>? oldValues = null;
        var newValue = "Hi";

        // Act
        var actual = input.Replace(oldValues!, newValue);

        // Assert
        Assert.Equal("Hello World", actual);
    }

    [Fact]
    public void Replace_EmptyOldValueInCollection()
    {
        // Arrange
        var input = "Hello World";
        var oldValues = new[] { "Hello", "", "World" };
        var newValue = "X";

        // Act
        var actual = input.Replace(oldValues, newValue);

        // Assert
        Assert.Equal("X X", actual);
    }

    [Theory]
    [InlineData("Hello John!", "Hello [Name]!", "Name", "John", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello [John]!", "Hello [[Name]]!", "Name", "John", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello John!", "Hello [[Name]]!", "Name", "John", TemplatePatternType.DoubleHardBrackets)]
    [InlineData("Hello John!", "Hello [[Name]]!", "Name", "John", TemplatePatternType.HardBrackets)]
    [InlineData("Hello John!", "Hello {Name}!", "Name", "John", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello {John}!", "Hello {{Name}}!", "Name", "John", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello John!", "Hello {{Name}}!", "Name", "John", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData("Hello John!", "Hello {{Name}}!", "Name", "John", TemplatePatternType.CurlyBraces)]
    [InlineData("Hello John John!", "Hello [[Name]] {{Name}}!", "Name", "John", TemplatePatternType.All)]
    public void ReplaceTemplateKeyWithValue(
        string expected,
        string input,
        string templateKey,
        string templateValue,
        TemplatePatternType patternType)
        => Assert.Equal(expected, input.ReplaceTemplateKeyWithValue(templateKey, templateValue, patternType));

    [Theory]
    [InlineData("Hello John", "Hello [FirstName]", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello John Doe", "Hello [FirstName] [LastName]", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello John Doe and 30!", "Hello [FirstName] [LastName] and [Age]!", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello John", "Hello [[FirstName]]", TemplatePatternType.DoubleHardBrackets)]
    [InlineData("Hello John Doe", "Hello [[FirstName]] [[LastName]]", TemplatePatternType.DoubleHardBrackets)]
    [InlineData("Hello John Doe and 30!", "Hello [[FirstName]] [[LastName]] and [[Age]]!", TemplatePatternType.DoubleHardBrackets)]
    [InlineData("Hello [Name]", "Hello [Name]", TemplatePatternType.SingleHardBrackets)]
    [InlineData("Hello [[Name]]", "Hello [[Name]]", TemplatePatternType.DoubleHardBrackets)]
    [InlineData("Hello John", "Hello {FirstName}", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello John Doe", "Hello {FirstName} {LastName}", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello John Doe and 30!", "Hello {FirstName} {LastName} and {Age}!", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello John", "Hello {{FirstName}}", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData("Hello John Doe", "Hello {{FirstName}} {{LastName}}", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData("Hello John Doe and 30!", "Hello {{FirstName}} {{LastName}} and {{Age}}!", TemplatePatternType.DoubleCurlyBraces)]
    [InlineData("Hello {Name}", "Hello {Name}", TemplatePatternType.SingleCurlyBraces)]
    [InlineData("Hello {{Name}}", "Hello {{Name}}", TemplatePatternType.DoubleCurlyBraces)]
    public void ReplaceTemplateKeysWithValues(
        string expected,
        string input,
        TemplatePatternType patternType)
    {
        // Arrange
        var templateKeyValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "FirstName", "John" },
            { "LastName", "Doe" },
            { "Age", "30" },
        };

        // Act
        var result = input.ReplaceTemplateKeysWithValues(templateKeyValues, patternType);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2000-12-01T23:47:37", "2000-12-01T23:47:37")]
    public void ParseDateFromIso8601(
        string expected,
        string input)
    {
        // Act
        var actual = input.ParseDateFromIso8601();

        // Assert
        Assert.Equal(expected, actual.ToIso8601Date());
    }

    [Theory]
    [InlineData(true, "2000-12-01T23:47:37")]
    [InlineData(false, "2000-12-01")]
    public void TryParseDateFromIso8601(
        bool expected,
        string input)
        => Assert.Equal(expected, input.TryParseDateFromIso8601(out _));

    [Theory]
    [InlineData(true, "03-24-2000")]
    [InlineData(false, "24-03-2000")]
    public void TryParseDate(
        bool expected,
        string input)
        => Assert.Equal(expected, input.TryParseDate(out _));

    [Theory]
    [InlineData(false, "03-24-2000")]
    [InlineData(true, "24-03-2000")]
    public void TryParseDate_DanishCultureCulture(
        bool expected,
        string input)
        => Assert.Equal(expected, input.TryParseDate(out _, GlobalizationConstants.DanishCultureInfo));

    [Theory]
    [InlineData(false, "03-24-2000", DateTimeStyles.None)]
    [InlineData(true, "24-03-2000", DateTimeStyles.None)]
    public void TryParseDate_DanishCultureCulture_DateTimeStyles(
        bool expected,
        string input,
        DateTimeStyles dateTimeStyles)
        => Assert.Equal(expected, input.TryParseDate(out _, GlobalizationConstants.DanishCultureInfo, dateTimeStyles));

    [Theory]
    [InlineData(true, "1.2.3.4", "1.2.3.4")]
    [InlineData(true, "1.2.3.4", "[1.2.3.4]")]
    [InlineData(true, "1.2.3.4", "(1.2.3.4)")]
    [InlineData(true, "1.2.3.0", "1.2.3")]
    [InlineData(true, "1.2.3.0", "[1.2.3]")]
    [InlineData(true, "1.2.3.0", "(1.2.3)")]
    [InlineData(true, "1.2.0.0", "1.2")]
    [InlineData(true, "1.2.0.0", "[1.2]")]
    [InlineData(true, "1.2.0.0", "(1.2)")]
    [InlineData(true, "1.0.0.0", "1")]
    [InlineData(true, "1.0.0.0", "[1]")]
    [InlineData(true, "1.0.0.0", "(1)")]
    public void TryParseVersion(
        bool expectedReturn,
        string expectedValue,
        string input)
    {
        var actualReturn = input.TryParseVersion(out var version);

        Assert.Equal(expectedReturn, actualReturn);
        Assert.Equal(expectedValue, version.ToString());
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Zg==", "f")]
    [InlineData("Zm8=", "fo")]
    [InlineData("Zm9v", "foo")]
    [InlineData("Zm9vYg==", "foob")]
    [InlineData("Zm9vYmE=", "fooba")]
    [InlineData("Zm9vYmFy", "foobar")]
    public void Base64Encode(
        string expected,
        string input)
    {
        // Act
        var actual = input.Base64Encode();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("Zg==", "f")]
    [InlineData("Zm8=", "fo")]
    [InlineData("Zm9v", "foo")]
    [InlineData("Zm9vYg==", "foob")]
    [InlineData("Zm9vYmE=", "fooba")]
    [InlineData("Zm9vYmFy", "foobar")]
    public void Base64Encode_EncodingOverload(
        string expected,
        string input)
    {
        // Act
        var actual = input.Base64Encode(Encoding.ASCII);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("f", "Zg==")]
    [InlineData("fo", "Zm8=")]
    [InlineData("foo", "Zm9v")]
    [InlineData("foob", "Zm9vYg==")]
    [InlineData("fooba", "Zm9vYmE=")]
    [InlineData("foobar", "Zm9vYmFy")]
    public void Base64Decode(
        string expected,
        string input)
    {
        // Act
        var actual = input.Base64Decode();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("f", "Zg==")]
    [InlineData("fo", "Zm8=")]
    [InlineData("foo", "Zm9v")]
    [InlineData("foob", "Zm9vYg==")]
    [InlineData("fooba", "Zm9vYmE=")]
    [InlineData("foobar", "Zm9vYmFy")]
    public void Base64Decode_EncodingOverload(
        string expected,
        string input)
    {
        // Act
        var actual = input.Base64Decode(Encoding.ASCII);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("<script>window.alert('Hallo')</script>", "<script>window.alert('Hallo')</script>", false)]
    [InlineData("&lt;script&gt;window.alert(&#39;Hallo&#39;)&lt;/script&gt;", "<script>window.alert('Hallo')</script>", true)]
    public void JavaScriptEncode(
        string expected,
        string input,
        bool htmlEncode)
        => Assert.Equal(expected, input.JavaScriptEncode(htmlEncode));

    [Theory]
    [InlineData("<script>window.alert('Hallo')</script>", "<script>window.alert('Hallo')</script>", false)]
    [InlineData("<script>window.alert('Hallo')</script>", "&lt;script&gt;window.alert(&#39;Hallo&#39;)&lt;/script&gt;", true)]
    public void JavaScriptDecode(
        string expected,
        string input,
        bool htmlDecode)
        => Assert.Equal(expected, input.JavaScriptDecode(htmlDecode));

    [Theory]
    [InlineData("&lt;root&gt;&lt;node name=&#39;TheName&#39;&gt;Hallo&lt;/node&gt;&lt;/root&gt;", "<root><node name='TheName'>Hallo</node></root>")]
    [InlineData("&lt;a x=&quot;b &amp; c&quot;&gt;", "<a x=\"b & c\">")]
    public void XmlEncode(
        string expected,
        string input)
        => Assert.Equal(expected, input.XmlEncode());

    [Theory]
    [InlineData("<root><node name='TheName'>Hallo</node></root>", "&lt;root&gt;&lt;node name=&#39;TheName&#39;&gt;Hallo&lt;/node&gt;&lt;/root&gt;")]
    [InlineData("<a x=\"b & c\">", "&lt;a x=&quot;b &amp; c&quot;&gt;")]
    public void XmlDecode(
        string expected,
        string input)
        => Assert.Equal(expected, input.XmlDecode());

    [Theory]
    [InlineData("<a x=\"b & c\">")]
    [InlineData("plain & simple \"quoted\" <tag> 'apos'")]
    public void XmlEncode_Then_XmlDecode_RoundTrips(string input)
        => Assert.Equal(input, input.XmlEncode().XmlDecode());

    [Theory]
    [InlineData("abc", "abc")]
    [InlineData("abc", "bac")]
    [InlineData("Bac", "aBc")]
    [InlineData("Bac", "Bac")]
    public void Alphabetize(
        string expected,
        string input)
        => Assert.Equal(expected, input.Alphabetize());

    [Theory]
    [InlineData("abc", "&agrave;bc")]
    [InlineData("abc", "&aacute;bc")]
    [InlineData("abc", "&acirc;bc")]
    [InlineData("abc", "&atilde;bc")]
    [InlineData("abc", "&auml;bc")]
    [InlineData("ebc", "&egrave;bc")]
    [InlineData("ibc", "&igrave;bc")]
    [InlineData("ebc", "&#232;bc")]
    [InlineData("ibc", "&#236;bc")]
    [InlineData("Obc", "&#214;bc")]
    public void NormalizeAccents(
        string expected,
        string input)
        => Assert.Equal(expected, input.NormalizeAccents());

    [Theory]
    [InlineData("abc", "&agrave;bc", LetterAccentType.Grave, true, true, true)]
    [InlineData("abc", "&aacute;bc", LetterAccentType.Acute, true, true, true)]
    [InlineData("abc", "&acirc;bc", LetterAccentType.Circumflex, true, true, true)]
    [InlineData("abc", "&atilde;bc", LetterAccentType.Tilde, true, true, true)]
    [InlineData("abc", "&auml;bc", LetterAccentType.Umlaut, true, true, true)]
    public void NormalizeAccents_LetterAccentType_LetterAccentType_Decode_ForLower_ForUpper(
        string expected,
        string input,
        LetterAccentType letterAccentType,
        bool decode,
        bool forLower,
        bool forUpper)
        => Assert.Equal(expected, input.NormalizeAccents(letterAccentType, decode, forLower, forUpper));

    [Theory]
    [InlineData("Hallo world", "HalloWorld")]
    [InlineData("Hallo_ world", "Hallo_World")]
    public void NormalizePascalCase(
        string expected,
        string input)
        => Assert.Equal(expected, input.NormalizePascalCase());

    [Theory]
    [InlineData("Hallo World", "HalloWorld")]
    [InlineData("Hallo World", "Hallo_World")]
    public void Humanize(
        string expected,
        string input)
        => Assert.Equal(expected, input.Humanize());

    [Theory]
    [InlineData("halloWorld", "HalloWorld")]
    [InlineData("hallo world", "Hallo world")]
    [InlineData("hallo World", "Hallo World")]
    public void CamelCase(
        string expected,
        string input)
        => Assert.Equal(expected, input.CamelCase());

    [Theory]
    [InlineData("HalloWorld", "halloWorld")]
    [InlineData("Hallo World", "hallo World")]
    [InlineData("Hallo World", "hallo world")]
    [InlineData("Hallo World-Yea", "HALLO WORLD-YeA")]
    public void PascalCase(
        string expected,
        string input)
        => Assert.Equal(expected, input.PascalCase());

    [Theory]
    [InlineData("HalloWorld", "halloWorld", false)]
    [InlineData("Hallo World", "hallo World", false)]
    [InlineData("Hallo World", "hallo world", false)]
    [InlineData("Hallo World-Yea", "HALLO WORLD-YeA", false)]
    [InlineData("HalloWorld", "halloWorld", true)]
    [InlineData("HalloWorld", "hallo World", true)]
    [InlineData("HalloWorld", "hallo world", true)]
    [InlineData("HalloWorldYea", "HALLO WORLD-YeA", true)]
    public void PascalCase_RemoveSeparators(
        string expected,
        string input,
        bool removeSeparators)
        => Assert.Equal(expected, input.PascalCase(removeSeparators));

    [Theory]
    [InlineData(new string[0], "")]
    [InlineData(new[] { "my", "Pet", "Store" }, "myPetStore")]
    [InlineData(new[] { "My", "Pet", "Store" }, "MyPetStore")]
    [InlineData(new[] { "my", "pet", "store" }, "my-pet_store")]
    [InlineData(new[] { "my", "pet", "store" }, "my.pet store")]
    [InlineData(new[] { "MY", "PET", "STORE" }, "MY_PET_STORE")]
    [InlineData(new[] { "XML", "Parser" }, "XMLParser")]
    [InlineData(new[] { "get", "Pet", "By", "Id" }, "getPetById")]
    [InlineData(new[] { "Api31", "Features" }, "Api31Features")]
    [InlineData(new[] { "a", "b" }, "a/b")]
    [InlineData(new[] { "a", "b" }, "--a--b--")]
    public void SplitIntoWords(
        string[] expected,
        string input)
        => Assert.Equal(expected, input.SplitIntoWords());

    [Fact]
    public void SplitIntoWords_Null_ReturnsEmpty()
        => Assert.Empty(((string)null!).SplitIntoWords());

    [Theory]
    [InlineData("MyPetStore", "myPetStore", CasingStyle.PascalCase)]
    [InlineData("MyPetStore", "my-pet-store", CasingStyle.PascalCase)]
    [InlineData("MyPetStore", "my.pet.store", CasingStyle.PascalCase)]
    [InlineData("MyPetStore", "my_pet_store", CasingStyle.PascalCase)]
    [InlineData("MyPetStore", "my-PET.store", CasingStyle.PascalCase)]
    [InlineData("XmlParser", "XMLParser", CasingStyle.PascalCase)]
    [InlineData("XContinuation", "x-continuation", CasingStyle.PascalCase)]
    [InlineData("XCorrelationId", "x-correlation-id", CasingStyle.PascalCase)]
    [InlineData("PageSize", "pageSize", CasingStyle.PascalCase)]
    [InlineData("AB", "a/b", CasingStyle.PascalCase)]
    [InlineData("myPetStore", "MyPetStore", CasingStyle.CamelCase)]
    [InlineData("myPetStore", "MY_PET_STORE", CasingStyle.CamelCase)]
    [InlineData("xmlParser", "XMLParser", CasingStyle.CamelCase)]
    [InlineData("getPetById", "get-pet-by-id", CasingStyle.CamelCase)]
    [InlineData("my-pet-store", "MyPetStore", CasingStyle.KebabCase)]
    [InlineData("xml-parser", "XMLParser", CasingStyle.KebabCase)]
    [InlineData("api31-features", "Api31Features", CasingStyle.KebabCase)]
    [InlineData("my_pet_store", "my-pet-store", CasingStyle.SnakeCase)]
    [InlineData("my_pet_store", "MyPetStore", CasingStyle.SnakeCase)]
    [InlineData("MY_PET_STORE", "myPetStore", CasingStyle.UpperSnakeCase)]
    [InlineData("MY_PET_STORE", "my pet store", CasingStyle.UpperSnakeCase)]
    [InlineData("my-PET.store", "my-PET.store", CasingStyle.None)]
    [InlineData("", "", CasingStyle.PascalCase)]
    public void ToCasingStyle(
        string expected,
        string input,
        CasingStyle casingStyle)
        => Assert.Equal(expected, input.ToCasingStyle(casingStyle));

    [Theory]
    [InlineData(CasingStyle.CamelCase)]
    [InlineData(CasingStyle.KebabCase)]
    [InlineData(CasingStyle.PascalCase)]
    [InlineData(CasingStyle.SnakeCase)]
    [InlineData(CasingStyle.UpperSnakeCase)]
    public void ToCasingStyle_ResultIsValidForThatStyle(CasingStyle casingStyle)
        => Assert.True("my-PET.store_v2".ToCasingStyle(casingStyle).IsCasingStyleValid(casingStyle));

    [Fact]
    public void ToCasingStyle_UndefinedStyle_Throws()
        => Assert.Throws<SwitchCaseDefaultException>(() => "abc".ToCasingStyle((CasingStyle)99));

    [Theory]
    [InlineData("HalloWorld", "halloWorld", new[] { ' ', '-' })]
    [InlineData("Hallo World", "hallo World", new[] { ' ', '-' })]
    [InlineData("Hallo World", "hallo world", new[] { ' ', '-' })]
    [InlineData("Hallo-World", "hallo-World", new[] { ' ', '-' })]
    [InlineData("Hallo-World", "hallo-world", new[] { ' ', '-' })]
    public void PascalCase_Separators(
        string expected,
        string input,
        char[] separators)
        => Assert.Equal(expected, input.PascalCase(separators));

    [Theory]
    [InlineData("HalloWorld", "halloWorld", new[] { ' ', '-' }, false)]
    [InlineData("Hallo World", "hallo World", new[] { ' ', '-' }, false)]
    [InlineData("Hallo World", "hallo world", new[] { ' ', '-' }, false)]
    [InlineData("Hallo-World", "hallo-World", new[] { ' ', '-' }, false)]
    [InlineData("Hallo-World", "hallo-world", new[] { ' ', '-' }, false)]
    [InlineData("HalloWorld", "halloWorld", new[] { ' ', '-' }, true)]
    [InlineData("HalloWorld", "hallo World", new[] { ' ', '-' }, true)]
    [InlineData("HalloWorld", "hallo world", new[] { ' ', '-' }, true)]
    [InlineData("HalloWorld", "hallo-World", new[] { ' ', '-' }, true)]
    [InlineData("HalloWorld", "hallo-world", new[] { ' ', '-' }, true)]
    public void PascalCase_Separators_RemoveSeparators(
        string expected,
        string input,
        char[] separators,
        bool removeSeparators)
        => Assert.Equal(expected, input.PascalCase(separators, removeSeparators));

    [Theory]
    [InlineData("Hallo{{NEWLINE}}World", "Hallo\r\nWorld")]
    [InlineData("Hallo{{NEWLINE}}World", "Hallo\nWorld")]
    [InlineData("Hallo{{NEWLINE}}World", "Hallo\rWorld")]
    [InlineData("Hallo{{NEWLINE}}World{{NEWLINE}}John{{NEWLINE}}Doe", "Hallo\r\nWorld\nJohn\rDoe")]
    public void EnsureEnvironmentNewLines(
        string expected,
        string input)
        => Assert.Equal(expected.Replace("{{NEWLINE}}", Environment.NewLine, StringComparison.Ordinal), input.EnsureEnvironmentNewLines());

    [Fact]
    public void EnsureEnvironmentNewLinesAndSplit()
    {
        // Arrange
        var input = "Hallo\nWorld\r\nJohn\rDoe";

        // Act
        var actual = input.EnsureEnvironmentNewLinesAndSplit();

        // Assert
        Assert.Equal(4, actual.Length);
        Assert.Equal("Hallo", actual[0]);
        Assert.Equal("World", actual[1]);
        Assert.Equal("John", actual[2]);
        Assert.Equal("Doe", actual[3]);
    }

    [Fact]
    public void EnsureEnvironmentNewLinesAndSplit_SingleLine()
    {
        // Arrange
        var input = "Hallo World";

        // Act
        var actual = input.EnsureEnvironmentNewLinesAndSplit();

        // Assert
        Assert.Single(actual);
        Assert.Equal("Hallo World", actual[0]);
    }

    [Theory]
    [InlineData("Hallo", "hallo")]
    public void EnsureFirstCharacterToUpper(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureFirstCharacterToUpper());

    [Theory]
    [InlineData("hallo", "Hallo")]
    public void EnsureFirstCharacterToLower(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureFirstCharacterToLower());

    [Theory]
    [InlineData("hallo.", "hallo")]
    [InlineData("hallo:.", "hallo:")]
    [InlineData("hallo.", "hallo.")]
    public void EnsureEndsWithDot(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureEndsWithDot());

    [Theory]
    [InlineData("hallo:", "hallo")]
    [InlineData("hallo.:", "hallo.")]
    [InlineData("hallo:", "hallo:")]
    public void EnsureEndsWithColon(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureEndsWithColon());

    [Theory]
    [InlineData("Hallo", "Hallo")]
    [InlineData("Hallo", "Hallos")]
    public void EnsureSingular(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureSingular());

    [Theory]
    [InlineData("Hallos", "Hallo")]
    [InlineData("Hallos", "Hallos")]
    public void EnsurePlural(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsurePlural());

    [Theory]
    [InlineData("Hallo", "hallo")]
    [InlineData("Hallo", "hallos")]
    public void EnsureFirstCharacterToUpperAndSingular(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureFirstCharacterToUpperAndSingular());

    [Theory]
    [InlineData("Hallos", "hallo")]
    [InlineData("Hallos", "hallos")]
    public void EnsureFirstCharacterToUpperAndPlural(
        string expected,
        string input)
        => Assert.Equal(expected, input.EnsureFirstCharacterToUpperAndPlural());

    [Theory]
    [InlineData(false, "Hallo World", "world")]
    [InlineData(true, "Hallo World", "World")]
    public void Contains(
        bool expected,
        string inputA,
        string inputB)
        => Assert.Equal(expected, inputA.Contains(inputB, StringComparison.Ordinal));

    [Theory]
    [InlineData(false, "Hallo World", "world", false)]
    [InlineData(true, "Hallo World", "world", true)]
    public void Contains_IgnoreCaseSensitive(
        bool expected,
        string inputA,
        string inputB,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, inputA.Contains(inputB, ignoreCaseSensitive));

    [Theory]
    [InlineData(false, "Hallo World", new[] { 'w' }, false)]
    [InlineData(true, "Hallo World", new[] { 'W' }, true)]
    [InlineData(false, "Hallo World", new[] { 'h', 'w' }, false)]
    [InlineData(true, "Hallo World", new[] { 'h', 'w' }, true)]
    [InlineData(false, "Hallo World", new[] { 'h', 'w', 'b' }, false)]
    [InlineData(false, "Hallo World", new[] { 'h', 'W', 'b' }, true)]
    public void Contains_IgnoreCaseSensitive_MultipleChars(
        bool expected,
        string inputA,
        char[] inputB,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, inputA.Contains(inputB, ignoreCaseSensitive));

    [Theory]
    [InlineData(false, "Hallo World", new[] { "world" }, false)]
    [InlineData(true, "Hallo World", new[] { "World" }, true)]
    [InlineData(false, "Hallo World", new[] { "hallo", "world" }, false)]
    [InlineData(true, "Hallo World", new[] { "hallo", "World" }, true)]
    [InlineData(false, "Hallo World", new[] { "hallo", "world", "bob" }, false)]
    [InlineData(false, "Hallo World", new[] { "hallo", "World", "bob" }, true)]
    public void Contains_IgnoreCaseSensitive_MultipleStrings(
        bool expected,
        string inputA,
        string[] inputB,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, inputA.Contains(inputB, ignoreCaseSensitive));

    [Theory]
    [InlineData("Hallo Wo...", "Hallo World", 8)]
    [InlineData("Hallo World", "Hallo World", 20)]
    public void Cut(
        string expected,
        string input,
        int maxLength)
        => Assert.Equal(expected, input.Cut(maxLength));

    [Theory]
    [InlineData("Hallo Wo#", "Hallo World", 8, "#")]
    [InlineData("Hallo World", "Hallo World", 20, "#")]
    public void Cut_AppendValue(
        string expected,
        string input,
        int maxLength,
        string appendValue)
        => Assert.Equal(expected, input.Cut(maxLength, appendValue));

    [Theory]
    [InlineData("Hallo foo world", "Hallo {0} world", "foo", null, null, null, null, null, null, null, null, null, StringComparison.Ordinal)]
    [InlineData("Hallo foo world fooX1-fooX2-fooX3-fooX4-fooX5-fooX6-fooX7-fooX8-fooX9", "Hallo {0} world {1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}-{9}", "foo", "fooX1", "fooX2", "fooX3", "fooX4", "fooX5", "fooX6", "fooX7", "fooX8", "fooX9", StringComparison.Ordinal)]
    [InlineData("Hallo foo world fooX1-fooX2-fooX3-fooX4-fooX5-fooX6-fooX7-fooX8-fooX9", "Hallo {arg0} world {arg1}-{arg2}-{arg3}-{arg4}-{arg5}-{arg6}-{arg7}-{arg8}-{arg9}", "foo", "fooX1", "fooX2", "fooX3", "fooX4", "fooX5", "fooX6", "fooX7", "fooX8", "fooX9", StringComparison.Ordinal)]
    public void FormatWith_Name(
        string expected,
        string template,
        string arg0,
        string? arg1,
        string? arg2,
        string? arg3,
        string? arg4,
        string? arg5,
        string? arg6,
        string? arg7,
        string? arg8,
        string? arg9,
        StringComparison comparison)
    {
        // Act
        var actual = template.FormatWith(arg0, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, comparison);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo foo world bar", "Hallo {foo} world {bar}", "foo", "bar")]
    [InlineData("Hallo foo world bar", "Hallo {0} world {1}", "foo", "bar")]
    [InlineData("Hallo foo world bar", "Hallo {foo} world {1}", "foo", "bar")]
    [InlineData("Hallo foo world bar", "Hallo {0} world {bar}", "foo", "bar")]
    public void FormatWith_Name2(
        string expected,
        string template,
        string foo,
        string bar)
    {
        // Act
        var actual = template.FormatWith(foo, bar);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {firstName} {lastName} and my {email}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {1} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {firstName} {1} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {lastName} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {1} and my {email}", "John", "Doe", "john@doe.com")]
    public void FormatWith_Name3(
        string expected,
        string template,
        string firstName,
        string lastName,
        string email)
    {
        // Act
        var actual = template.FormatWith(firstName, lastName, email);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo foo world bar", "Hallo {foo} world {bar}", "foo", "bar")]
    public void FormatWith_Name2Swap(
        string expected,
        string template,
        string foo,
        string bar)
    {
        // Act
        var actual = template.FormatWith(bar, foo);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {firstName} {lastName} and my {email}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {1} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {firstName} {1} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {lastName} and my {2}", "John", "Doe", "john@doe.com")]
    [InlineData("Hallo, my name is John Doe and my john@doe.com", "Hallo, my name is {0} {1} and my {email}", "John", "Doe", "john@doe.com")]
    public void FormatWith_Model_TestPerson(
        string expected,
        string template,
        string firstName,
        string lastName,
        string email)
    {
        // Arrange
        var person = new TestPerson
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
        };

        // Act
        var actual = template.FormatWith(person.FirstName, person.LastName, person.Email);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hallo Wo#ld", "Hallo World", 8, '#')]
    public void ReplaceAt(
        string expected,
        string input,
        int index,
        char newChar)
        => Assert.Equal(expected, input.ReplaceAt(index, newChar));

    [Theory]
    [InlineData("Hallo World John-Doe-42", "Hallo World 0-1-2", new[] { "0", "John", "1", "Doe", "2", "42" })]
    [InlineData("Hallo World John-Doe-42", "Hallo World {{0}}-{{1}}-{{A1}}", new[] { "{{0}}", "John", "{{1}}", "Doe", "{{A1}}", "42" })]
    public void ReplaceMany_ReplacementsKeyValue(
        string expected,
        string input,
        string[] data)
    {
        // Arrange
        var replacements = new Dictionary<string, string>(StringComparer.Ordinal);

        for (var i = 0; i < data.Length; i += 2)
        {
            replacements.Add(data[i], data[i + 1]);
        }

        // Act
        var actual = input.ReplaceMany(replacements);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("H#ll# W#rld", "Hallo World", new[] { 'a', 'o' }, '#')]
    public void ReplaceMany_Chars(
        string expected,
        string input,
        char[] chars,
        char replacement)
        => Assert.Equal(expected, input.ReplaceMany(chars, replacement));

    [Theory]
    [InlineData("Hallo World", "Hallo\r\nWorld", " ")]
    [InlineData("Hallo World", "Hallo\nWorld", " ")]
    [InlineData("Hallo World", "Hallo\rWorld", " ")]
    [InlineData("Hallo World John Doe", "Hallo\r\nWorld\nJohn\rDoe", " ")]
    [InlineData("Hallo-World-John-Doe", "Hallo\r\nWorld\nJohn\rDoe", "-")]
    public void ReplaceNewLines(
        string expected,
        string input,
        string newValue)
        => Assert.Equal(expected, input.ReplaceNewLines(newValue));

    [Theory]
    [InlineData("HalloWorld", "Hallo\r\nWorld")]
    [InlineData("HalloWorld", "Hallo\nWorld")]
    [InlineData("HalloWorld", "Hallo\rWorld")]
    [InlineData("HalloWorldJohnDoe", "Hallo\r\nWorld\nJohn\rDoe")]
    public void RemoveNewLines(
        string expected,
        string input)
        => Assert.Equal(expected, input.RemoveNewLines());

    [Theory]
    [InlineData("llo World", "Hallo World", "Ha")]
    public void RemoveStart(
        string expected,
        string input,
        string startValue)
        => Assert.Equal(expected, input.RemoveStart(startValue));

    [Theory]
    [InlineData("Hallo World", "Hallo World", "HA", false)]
    [InlineData("llo World", "Hallo World", "HA", true)]
    public void RemoveStart_IgnoreCaseSensitive(
        string expected,
        string input,
        string startValue,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, input.RemoveStart(startValue, ignoreCaseSensitive));

    [Theory]
    [InlineData("Hallo Wor", "Hallo World", "ld")]
    public void RemoveEnd(
        string expected,
        string input,
        string endValue)
        => Assert.Equal(expected, input.RemoveEnd(endValue));

    [Theory]
    [InlineData("Hallo World", "Hallo World", "LD", false)]
    [InlineData("Hallo Wor", "Hallo World", "LD", true)]
    public void RemoveEnd_IgnoreCaseSensitive(
        string expected,
        string input,
        string endValue,
        bool ignoreCaseSensitive)
        => Assert.Equal(expected, input.RemoveEnd(endValue, ignoreCaseSensitive));

    [Theory]
    [InlineData("Hallo World", "Hallo World/")]
    public void RemoveEndingSlashIfExist(
        string expected,
        string input)
        => Assert.Equal(expected, input.RemoveEndingSlashIfExist());

    [Theory]
    [InlineData("Hallo World", "Hallo\u0006World")]
    public void RemoveDataCrap(
        string expected,
        string input)
        => Assert.Equal(expected, input.RemoveDataCrap());

    [Theory]
    [InlineData("HalloWorld", "Hallo\u0006World")]
    public void RemoveNonPrintableCharacter(
        string expected,
        string input)
        => Assert.Equal(expected, input.RemoveNonPrintableCharacter());

    [Theory]
    [InlineData("Hallo Wo...", "Hallo World", 8)]
    [InlineData("Hallo World", "Hallo World", 20)]
    public void Truncate(
        string expected,
        string input,
        int maxLength)
        => Assert.Equal(expected, input.Truncate(maxLength));

    [Theory]
    [InlineData("Hallo Wo#", "Hallo World", 8, "#")]
    [InlineData("Hallo World", "Hallo World", 20, "#")]
    public void Truncate_AppendValue(
        string expected,
        string input,
        int maxLength,
        string appendValue)
        => Assert.Equal(expected, input.Truncate(maxLength, appendValue));

    [Theory]
    [InlineData("Hallo Wo", "Hallo World", 8)]
    [InlineData("Hallo World", "Hallo World", 20)]
    public void Truncate_Span(
        string expected,
        string input,
        int maxLength)
        => Assert.Equal(expected, input.AsSpan().Truncate(maxLength).ToString());

    [Theory]
    [InlineData("Hallo World.", "   Hallo\tWorld..   ")]
    public void TrimSpecial(
        string expected,
        string input)
        => Assert.Equal(expected, input.TrimSpecial());

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, " monday ")]
    [InlineData(DayOfWeek.Monday, "1")]
    [InlineData(DayOfWeek.Sunday, null)]
    [InlineData(DayOfWeek.Sunday, "")]
    [InlineData(DayOfWeek.Sunday, "Funday")]
    [InlineData(DayOfWeek.Sunday, "42")]
    [InlineData(DayOfWeek.Sunday, "-1")]
    [InlineData(DayOfWeek.Sunday, "Monday, Tuesday")]
    public void ToEnumOrDefault(
        DayOfWeek expected,
        string? input)
        => Assert.Equal(expected, input.ToEnumOrDefault(DayOfWeek.Sunday));

    [Fact]
    public void ToEnumOrDefault_RespectsCase_WhenAsked()
        => Assert.Equal(DayOfWeek.Sunday, "monday".ToEnumOrDefault(DayOfWeek.Sunday, ignoreCase: false));

    [Fact]
    public void ToEnumOrDefault_AcceptsNamedFlagsCombinations()
        => Assert.Equal(
            FileAttributes.ReadOnly | FileAttributes.Hidden,
            "ReadOnly, Hidden".ToEnumOrDefault(FileAttributes.Normal));

    [Fact]
    public void ToEnumOrDefault_RejectsUndefinedFlagsNumbers()
        => Assert.Equal(FileAttributes.Normal, "999999999".ToEnumOrDefault(FileAttributes.Normal));

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, " Monday ")]
    [InlineData(DayOfWeek.Monday, "monday")]
    [InlineData(DayOfWeek.Monday, "MONDAY")]
    [InlineData(DayOfWeek.Sunday, "3")]
    [InlineData(DayOfWeek.Sunday, " 3 ")]
    [InlineData(DayOfWeek.Sunday, "+3")]
    [InlineData(DayOfWeek.Sunday, "-1")]
    [InlineData(DayOfWeek.Sunday, "42")]
    [InlineData(DayOfWeek.Sunday, "0x3")]
    [InlineData(DayOfWeek.Sunday, "Funday")]
    [InlineData(DayOfWeek.Sunday, "Monday, Tuesday")]
    [InlineData(DayOfWeek.Sunday, null)]
    [InlineData(DayOfWeek.Sunday, "")]
    [InlineData(DayOfWeek.Sunday, " ")]
    public void ToEnumByNameOrDefault(
        DayOfWeek expected,
        string? input)
        => Assert.Equal(expected, input.ToEnumByNameOrDefault(DayOfWeek.Sunday));

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, " Monday ")]
    [InlineData(DayOfWeek.Sunday, "monday")]
    [InlineData(DayOfWeek.Sunday, " MONDAY ")]
    [InlineData(DayOfWeek.Sunday, "3")]
    public void ToEnumByNameOrDefault_RespectsCase_WhenAsked(
        DayOfWeek expected,
        string input)
        => Assert.Equal(expected, input.ToEnumByNameOrDefault(DayOfWeek.Sunday, ignoreCase: false));

    [Theory]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Hidden, "ReadOnly, Hidden")]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Hidden, " ReadOnly ,Hidden ")]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Hidden, "readonly, hidden")]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Hidden, "ReadOnly, HIDDEN")]
    [InlineData(FileAttributes.Normal, "ReadOnly, 2")]
    [InlineData(FileAttributes.Normal, "ReadOnly,")]
    [InlineData(FileAttributes.Normal, "ReadOnly,,Hidden")]
    [InlineData(FileAttributes.Normal, "ReadOnly, Bogus")]
    [InlineData(FileAttributes.Normal, "3")]
    public void ToEnumByNameOrDefault_Flags(
        FileAttributes expected,
        string input)
        => Assert.Equal(expected, input.ToEnumByNameOrDefault(FileAttributes.Normal));

    [Fact]
    public void ToEnumByNameOrDefault_Flags_RespectsCase_WhenAsked()
        => Assert.Equal(
            FileAttributes.Normal,
            "ReadOnly, HIDDEN".ToEnumByNameOrDefault(FileAttributes.Normal, ignoreCase: false));

    [Theory]
    [InlineData(true, DayOfWeek.Monday, "Monday")]
    [InlineData(true, DayOfWeek.Monday, " monday ")]
    [InlineData(true, DayOfWeek.Sunday, "Sunday")]
    [InlineData(false, DayOfWeek.Sunday, "3")]
    [InlineData(false, DayOfWeek.Sunday, "+3")]
    [InlineData(false, DayOfWeek.Sunday, "-1")]
    [InlineData(false, DayOfWeek.Sunday, "0x3")]
    [InlineData(false, DayOfWeek.Sunday, "Funday")]
    [InlineData(false, DayOfWeek.Sunday, "Monday, Tuesday")]
    [InlineData(false, DayOfWeek.Sunday, null)]
    [InlineData(false, DayOfWeek.Sunday, "")]
    [InlineData(false, DayOfWeek.Sunday, " ")]
    public void TryParseEnumByName(
        bool expected,
        DayOfWeek expectedResult,
        string? input)
    {
        var actual = input.TryParseEnumByName<DayOfWeek>(out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(true, DayOfWeek.Monday, "Monday", false)]
    [InlineData(false, DayOfWeek.Sunday, "monday", false)]
    [InlineData(true, DayOfWeek.Monday, "monday", true)]
    [InlineData(false, DayOfWeek.Sunday, "3", true)]
    public void TryParseEnumByName_IgnoreCase(
        bool expected,
        DayOfWeek expectedResult,
        string input,
        bool ignoreCase)
    {
        var actual = input.TryParseEnumByName<DayOfWeek>(ignoreCase, out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(true, FileAttributes.ReadOnly | FileAttributes.Hidden, "ReadOnly, hidden")]
    [InlineData(false, (FileAttributes)0, "ReadOnly, 2")]
    [InlineData(false, (FileAttributes)0, "ReadOnly,")]
    public void TryParseEnumByName_Flags(
        bool expected,
        FileAttributes expectedResult,
        string input)
    {
        var actual = input.TryParseEnumByName<FileAttributes>(out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(TestWireDeviceStatus.InMaintenance, "in-maintenance")]
    [InlineData(TestWireDeviceStatus.InMaintenance, " in-maintenance ")]
    [InlineData(TestWireDeviceStatus.InMaintenance, "IN-MAINTENANCE")]
    [InlineData(TestWireDeviceStatus.InMaintenance, "InMaintenance")]
    [InlineData(TestWireDeviceStatus.OutOfOrder, "out-of-order")]
    [InlineData(TestWireDeviceStatus.Retired, "retired")]
    [InlineData(TestWireDeviceStatus.Retired, "Retired")]
    [InlineData(TestWireDeviceStatus.Unknown, "decommissioned")]
    [InlineData(TestWireDeviceStatus.Online, "Online")]
    [InlineData(TestWireDeviceStatus.Online, "online")]
    [InlineData(TestWireDeviceStatus.Three, "3")]
    [InlineData(TestWireDeviceStatus.Unknown, "1")]
    [InlineData(TestWireDeviceStatus.Unknown, "in maintenance")]
    [InlineData(TestWireDeviceStatus.Unknown, "Online, in-maintenance")]
    [InlineData(TestWireDeviceStatus.Unknown, null)]
    [InlineData(TestWireDeviceStatus.Unknown, "")]
    [InlineData(TestWireDeviceStatus.Unknown, " ")]
    public void ToEnumByWireValueOrDefault(
        TestWireDeviceStatus expected,
        string? input)
        => Assert.Equal(expected, input.ToEnumByWireValueOrDefault(TestWireDeviceStatus.Unknown));

    [Theory]
    [InlineData(TestWireDeviceStatus.InMaintenance, "in-maintenance")]
    [InlineData(TestWireDeviceStatus.InMaintenance, "InMaintenance")]
    [InlineData(TestWireDeviceStatus.Online, "Online")]
    [InlineData(TestWireDeviceStatus.Unknown, "IN-MAINTENANCE")]
    [InlineData(TestWireDeviceStatus.Unknown, "online")]
    public void ToEnumByWireValueOrDefault_RespectsCase_WhenAsked(
        TestWireDeviceStatus expected,
        string input)
        => Assert.Equal(expected, input.ToEnumByWireValueOrDefault(TestWireDeviceStatus.Unknown, ignoreCase: false));

    [Fact]
    public void ToEnumByWireValueOrDefault_Flags_DoesNotSplitACommaList()
        => Assert.Equal(
            FileAttributes.Normal,
            "ReadOnly, Hidden".ToEnumByWireValueOrDefault(FileAttributes.Normal));

    [Theory]
    [InlineData(true, TestWireDeviceStatus.InMaintenance, "in-maintenance")]
    [InlineData(true, TestWireDeviceStatus.Unknown, "Unknown")]
    [InlineData(true, TestWireDeviceStatus.Three, "3")]
    [InlineData(false, TestWireDeviceStatus.Unknown, "bogus")]
    [InlineData(false, TestWireDeviceStatus.Unknown, "2")]
    [InlineData(false, TestWireDeviceStatus.Unknown, null)]
    public void TryParseEnumByWireValue(
        bool expected,
        TestWireDeviceStatus expectedResult,
        string? input)
    {
        var actual = input.TryParseEnumByWireValue<TestWireDeviceStatus>(out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(true, TestWireDeviceStatus.OutOfOrder, "out-of-order", false)]
    [InlineData(false, TestWireDeviceStatus.Unknown, "Out-Of-Order", false)]
    [InlineData(true, TestWireDeviceStatus.OutOfOrder, "Out-Of-Order", true)]
    public void TryParseEnumByWireValue_IgnoreCase(
        bool expected,
        TestWireDeviceStatus expectedResult,
        string input,
        bool ignoreCase)
    {
        var actual = input.TryParseEnumByWireValue<TestWireDeviceStatus>(ignoreCase, out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData("\"in-maintenance\"")]
    [InlineData("\"InMaintenance\"")]
    [InlineData("\"retired\"")]
    [InlineData("\"3\"")]
    public void ToEnumByWireValueOrDefault_MatchesTheJsonConverter(string json)
    {
        // The helper accepts exactly the names Atc's string-enum JSON converter reads
        var options = new JsonSerializerOptions { Converters = { new StringEnumMemberJsonConverter<TestWireDeviceStatus>() } };
        var fromJson = JsonSerializer.Deserialize<TestWireDeviceStatus>(json, options);

        Assert.Equal(fromJson, json.Trim('"').ToEnumByWireValueOrDefault(TestWireDeviceStatus.Unknown));
    }

    [Theory]
    [InlineData(TestCaseCollidingType.Ok, "Ok", true)]
    [InlineData(TestCaseCollidingType.OK, "OK", true)]
    [InlineData(TestCaseCollidingType.None, "ok", true)]
    [InlineData(TestCaseCollidingType.None, "oK", true)]
    [InlineData(TestCaseCollidingType.OK, " OK ", false)]
    [InlineData(TestCaseCollidingType.None, "ok", false)]
    public void ToEnumByNameOrDefault_NamesThatDifferOnlyInCase(
        TestCaseCollidingType expected,
        string input,
        bool ignoreCase)
        => Assert.Equal(expected, input.ToEnumByNameOrDefault(TestCaseCollidingType.None, ignoreCase));

    [Theory]
    [InlineData(true, TestCaseCollidingType.OK, "OK")]
    [InlineData(false, TestCaseCollidingType.None, "ok")]
    public void TryParseEnumByName_NamesThatDifferOnlyInCase(
        bool expected,
        TestCaseCollidingType expectedResult,
        string input)
    {
        var actual = input.TryParseEnumByName<TestCaseCollidingType>(out var result);

        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData("ok")]
    [InlineData("OK")]
    [InlineData("Ok")]
    public void ToEnumByNameOrDefault_AliasesThatDifferOnlyInCase_AreNoAmbiguity(
        string input)
        => Assert.Equal(TestCaseAliasType.Ok, input.ToEnumByNameOrDefault(TestCaseAliasType.None));

    [Theory]
    [InlineData(TestCaseCollidingWireType.Active1, "active")]
    [InlineData(TestCaseCollidingWireType.Active2, "Active")]
    [InlineData(TestCaseCollidingWireType.None, "ACTIVE")]
    [InlineData(TestCaseCollidingWireType.Active1, "active1")]
    [InlineData(TestCaseCollidingWireType.None, "paused")]
    [InlineData(TestCaseCollidingWireType.Gone, "Retired")]
    [InlineData(TestCaseCollidingWireType.Retired, "retired-member")]
    [InlineData(TestCaseCollidingWireType.None, "RETIRED")]
    public void ToEnumByWireValueOrDefault_ValuesThatCollide(
        TestCaseCollidingWireType expected,
        string input)
        => Assert.Equal(expected, input.ToEnumByWireValueOrDefault(TestCaseCollidingWireType.None));

    [Theory]
    [InlineData("\"active\"")]
    [InlineData("\"Active\"")]
    [InlineData("\"Retired\"")]
    public void ToEnumByWireValueOrDefault_ValuesThatCollide_MatchTheJsonConverter(
        string json)
    {
        var options = new JsonSerializerOptions { Converters = { new StringEnumMemberJsonConverter<TestCaseCollidingWireType>() } };
        var fromJson = JsonSerializer.Deserialize<TestCaseCollidingWireType>(json, options);

        Assert.Equal(fromJson, json.Trim('"').ToEnumByWireValueOrDefault(TestCaseCollidingWireType.None));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(null, "")]
    [InlineData(null, "   ")]
    [InlineData(null, "\t\r\n")]
    [InlineData("Hallo World", "Hallo World")]
    [InlineData("Hallo World", "  Hallo World  ")]
    [InlineData("Hallo  World", "\tHallo  World\r\n")]
    public void TrimToNull(
        string? expected,
        string? input)
        => Assert.Equal(expected, input.TrimToNull());

    [Theory]
    [InlineData("Hallo World", "Hallo World")]
    [InlineData("Hallo World", "  Hallo      World  ")]
    public void TrimExtended(
        string expected,
        string input)
        => Assert.Equal(expected, input.TrimExtended());

    [Theory]
    [InlineData(new string[0], null)]
    [InlineData(new[] { "Hallo", "World" }, "Hallo\r\nWorld")]
    public void ToLines(
        string[] expected,
        string input)
        => Assert.Equal(expected, input.ToLines());

    [Fact]
    public void ToStream()
    {
        // Arrange
        const string input = "Hallo word";

        // Atc
        var actual = input.ToStream();

        // Assert
        Assert.NotNull(actual);
    }

    [Fact]
    public void ToStreamFromBase64()
    {
        // Arrange
        var input = "Hallo word".Base64Encode();

        // Atc
        var actual = input!.ToStreamFromBase64();

        // Assert
        Assert.NotNull(actual);
    }

    [Theory]
    [InlineData("OK", true, (int)HttpStatusCode.OK)]
    [InlineData("NotFound", true, (int)HttpStatusCode.NotFound)]
    [InlineData("BadRequest", true, (int)HttpStatusCode.BadRequest)]
    [InlineData("InternalServerError", true, (int)HttpStatusCode.InternalServerError)]
    [InlineData("InvalidStatusCode", false, 0)]
    [InlineData("", false, 0)]
    public void TryParseToHttpStatusCode(
        string input,
        bool expectedResult,
        int expectedStatusCodeAsInt)
    {
        // Arrange
        var expectedStatusCode = (HttpStatusCode)expectedStatusCodeAsInt;

        // Act
        var result = input.TryParseToHttpStatusCode(out var httpStatusCode);

        // Assert
        Assert.Equal(expectedResult, result);
        Assert.Equal(expectedStatusCode, httpStatusCode);
    }

    [Theory]
    [InlineData(true, "ok", "Status: [ok] done", "[", "]")]
    [InlineData(true, "", "Status: [] done", "[", "]")]
    [InlineData(true, "first", "<first> <second>", "<", ">")]
    [InlineData(false, null, "Status: [ok done", "[", "]")]
    [InlineData(false, null, "Status: ok] done", "[", "]")]
    [InlineData(false, null, "Status: ok done", "BEGIN", "END")]
    public void TryGetBetween(
        bool expected,
        string? expectedResult,
        string input,
        string startMarker,
        string endMarker)
    {
        // Act
        var actual = input.TryGetBetween(startMarker, endMarker, out var result);

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void TryGetBetween_WithComparison()
    {
        // Act
        var actual = "value BEGIN x end".TryGetBetween("begin", "END", out var result, StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.True(actual);
        Assert.Equal(" x ", result);
    }

    [Theory]
    [InlineData("key", "key=value=more", "=")]
    [InlineData("", "=value", "=")]
    [InlineData(null, "no marker", "=")]
    public void GetBefore(
        string? expected,
        string input,
        string marker)
    {
        // Act
        var actual = input.GetBefore(marker);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("value=more", "key=value=more", "=")]
    [InlineData("", "key=", "=")]
    [InlineData(null, "no marker", "=")]
    public void GetAfter(
        string? expected,
        string input,
        string marker)
    {
        // Act
        var actual = input.GetAfter(marker);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("Hello", "Hello\n-- \nSignature", "\n-- ")]
    [InlineData("No marker here", "No marker here", "\n-- ")]
    public void TruncateAt(
        string expected,
        string input,
        string marker)
    {
        // Act
        var actual = input.TruncateAt(marker);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("plain text", "plain text")]
    [InlineData("green and plain", "\u001b[32mgreen\u001b[0m and plain")]
    [InlineData("bold red", "\u001b[1;31mbold red\u001b[m")]
    [InlineData("cursor moved", "\u001b[2Kcursor\u001b[10;20H moved")]
    [InlineData("after title", "\u001b]0;Window title\u0007after title")]
    [InlineData("after title", "\u001b]0;Window title\u001b\\after title")]
    [InlineData("reset", "\u001bcreset")]
    [InlineData("text", "\u001b(B\u001b[mtext")]
    [InlineData("x", "\u001b7x\u001b8")]
    public void RemoveAnsiEscapeSequences(
        string expected,
        string input)
    {
        // Act
        var actual = input.RemoveAnsiEscapeSequences();

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, "status", "online", "status:online", false)]
    [InlineData(true, "updated", "2025-01-01T10:00", "updated:2025-01-01T10:00", false)]
    [InlineData(false, null, null, "status:", false)]
    [InlineData(true, "status", "", "status:", true)]
    [InlineData(false, null, null, ":online", false)]
    [InlineData(false, null, null, "no separator", false)]
    [InlineData(false, null, null, null, false)]
    public void TryParseKeyValue(
        bool expected,
        string? expectedKey,
        string? expectedValue,
        string? input,
        bool allowEmptyValue)
    {
        // Act
        var actual = input.TryParseKeyValue(':', out var key, out var value, allowEmptyValue);

        // Assert
        Assert.Equal(expected, actual);
        Assert.Equal(expectedKey, key);
        Assert.Equal(expectedValue, value);
    }

    [Theory]
    [InlineData(true, "Main Street 8", new[] { "street", "road" }, StringComparison.OrdinalIgnoreCase)]
    [InlineData(false, "Main Street 8", new[] { "street", "road" }, StringComparison.Ordinal)]
    [InlineData(false, "Main Street 8", new string[0], StringComparison.Ordinal)]
    [InlineData(false, null, new[] { "street" }, StringComparison.OrdinalIgnoreCase)]
    public void ContainsAny(
        bool expected,
        string? input,
        string[] values,
        StringComparison comparison)
    {
        // Act
        var actual = input.ContainsAny(values, comparison);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(true, "Main Street 8", new[] { "main", "8" }, StringComparison.OrdinalIgnoreCase)]
    [InlineData(false, "Main Street 8", new[] { "main", "9" }, StringComparison.OrdinalIgnoreCase)]
    [InlineData(true, "Main Street 8", new string[0], StringComparison.Ordinal)]
    [InlineData(false, null, new string[0], StringComparison.Ordinal)]
    public void ContainsAll(
        bool expected,
        string? input,
        string[] values,
        StringComparison comparison)
    {
        // Act
        var actual = input.ContainsAll(values, comparison);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", "abc", true)]
    [InlineData("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", "abc", false)]
    [InlineData("e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", "", true)]
    public void ToSha256Hex(
        string expected,
        string input,
        bool lowerCase)
    {
        // Act
        var actual = input.ToSha256Hex(lowerCase: lowerCase);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ToSha256Hex_WithEncoding_HashesThoseBytes()
    {
        // Act
        var utf8 = "æ".ToSha256Hex();
        var latin1 = "æ".ToSha256Hex(Encoding.Latin1);

        // Assert
        Assert.NotEqual(utf8, latin1, StringComparer.Ordinal);
        Assert.Equal(new byte[] { 0xE6 }.ToSha256().ToHex().ToLowerInvariant(), latin1);
    }
}