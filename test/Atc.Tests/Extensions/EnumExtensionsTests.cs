namespace Atc.Tests.Extensions;

public class EnumExtensionsTests
{
    [SuppressMessage("Naming", "S2344:Enumeration type names should not have 'Flags' or 'Enum' suffixes", Justification = "Test fixture name.")]
    [Flags]
    private enum LongBackedEnum : long
    {
        None = 0,
        A = 1L,
        B = 2L,
        HighBit = 1L << 33, // beyond uint range — previously caused OverflowException
    }

    [Theory]
    [InlineData(true, DayOfWeek.Monday, DayOfWeek.Monday)]
    [InlineData(false, DayOfWeek.Monday, DayOfWeek.Tuesday)]
    public void AreFlagsSet(
        bool expected,
        DayOfWeek value1,
        DayOfWeek value2)
        => Assert.Equal(expected, value1.AreFlagsSet(value2));

    [Theory]
    [InlineData(true, DayOfWeek.Monday, DayOfWeek.Monday)]
    [InlineData(false, DayOfWeek.Monday, DayOfWeek.Tuesday)]
    public void IsSet(
        bool expected,
        DayOfWeek value1,
        DayOfWeek value2)
        => Assert.Equal(expected, ((Enum)value1).IsSet(value2));

    [Fact]
    public void IsSet_LongBackedEnum_DoesNotOverflow()
    {
        Assert.True(((Enum)(LongBackedEnum.A | LongBackedEnum.HighBit)).IsSet(LongBackedEnum.HighBit));
        Assert.False(((Enum)LongBackedEnum.A).IsSet(LongBackedEnum.HighBit));
    }

    [Fact]
    public void IsSet_RequiresAllFlagsSet_ConsistentWithHasFlag()
    {
        Assert.False(((Enum)LongBackedEnum.A).IsSet(LongBackedEnum.A | LongBackedEnum.B));
        Assert.True(((Enum)(LongBackedEnum.A | LongBackedEnum.B)).IsSet(LongBackedEnum.A));
    }

    [Theory]
    [InlineData(true, DayOfWeek.Monday, DayOfWeek.Monday)]
    [InlineData(false, DayOfWeek.Monday, DayOfWeek.Tuesday)]
    public void IsSet_Generic(
        bool expected,
        DayOfWeek value1,
        DayOfWeek value2)
        => Assert.Equal(expected, value1.IsSet(value2));

    [Theory]
    [InlineData("Monday", DayOfWeek.Monday)]
    public void GetName(
        string expected,
        DayOfWeek value)
        => Assert.Equal(expected, value.GetName());

    [Theory]
    [InlineData("Monday", DayOfWeek.Monday)]
    public void GetDescription(
        string expected,
        DayOfWeek value)
        => Assert.Equal(expected, value.GetDescription());

    [Theory]
    [InlineData("Monday", DayOfWeek.Monday, false)]
    [InlineData("Monday", DayOfWeek.Monday, true)]
    public void GetDescription_UseLocalizedIfPossible(
        string expected,
        DayOfWeek value,
        bool useLocalizedIfPossible)
        => Assert.Equal(expected, value.GetDescription(useLocalizedIfPossible));

    [Theory]
    [InlineData("MONDAY", DayOfWeek.Monday)]
    public void ToStringUpperCase(
        string expected,
        DayOfWeek value)
        => Assert.Equal(expected, value.ToStringUpperCase());

    [Theory]
    [InlineData("monday", DayOfWeek.Monday)]
    public void ToStringLowerCase(
        string expected,
        DayOfWeek value)
        => Assert.Equal(expected, value.ToStringLowerCase());

    [Theory]
    [InlineData(TestPetTypeA.Dog, TestPetTypeB.Dog, TestPetTypeA.None)]
    [InlineData(TestPetTypeA.Cat, TestPetTypeB.Cat, TestPetTypeA.None)]
    [InlineData(TestPetTypeA.None, TestPetTypeB.Unknown, TestPetTypeA.None)]
    [InlineData(TestPetTypeA.None, (TestPetTypeB)24, TestPetTypeA.None)]
    public void MapTo_WithDefault(
        TestPetTypeA expected,
        TestPetTypeB source,
        TestPetTypeA defaultValue)
        => Assert.Equal(expected, source.MapTo<TestPetTypeA>(defaultValue));

    [Theory]
    [InlineData(TestPetTypeA.Dog, TestPetTypeB.Dog)]
    [InlineData(TestPetTypeA.Cat, TestPetTypeB.Cat)]
    public void MapTo_WithoutDefault(
        TestPetTypeA expected,
        TestPetTypeB source)
        => Assert.Equal(expected, source.MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_WithoutDefault_Throws()
        => Assert.Throws<InvalidOperationException>(() => TestPetTypeB.Unknown.MapTo<TestPetTypeA>());

    [Theory]
    [InlineData(true, TestPetTypeA.Dog, TestPetTypeB.Dog)]
    [InlineData(true, TestPetTypeA.Cat, TestPetTypeB.Cat)]
    public void TryMapTo_MatchingName_ReturnsTrue(
        bool expectedSuccess,
        TestPetTypeA expectedResult,
        TestPetTypeB source)
    {
        var success = source.TryMapTo<TestPetTypeA>(out var result);
        Assert.Equal(expectedSuccess, success);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void TryMapTo_NoMatch_ReturnsFalse()
    {
        var success = TestPetTypeB.Unknown.TryMapTo<TestPetTypeA>(out var result);
        Assert.False(success);
        Assert.Equal(default(TestPetTypeA), result);
    }

    [Fact]
    public void MapTo_InfersTheTargetFromTheDefault()
        => Assert.Equal(TestPetTypeA.Dog, TestPetTypeB.Dog.MapTo(TestPetTypeA.None));

    [Fact]
    public void MapTo_InfersTheTargetFromTheDefault_NoMatch_ReturnsDefault()
        => Assert.Equal(TestPetTypeA.None, TestPetTypeB.Unknown.MapTo(TestPetTypeA.None));

    [Fact]
    public void MapTo_InfersTheTargetFromTheDefault_UndefinedSourceValue_ReturnsDefault()
        => Assert.Equal(DayOfWeek.Saturday, ((TestPetTypeB)5).MapTo(DayOfWeek.Saturday));

    [Fact]
    public void MapTo_DefaultLiteral_ReturnsTheDefaultOfTheTarget()
        => Assert.Equal(TestPetTypeA.None, TestPetTypeB.Unknown.MapTo<TestPetTypeA>(default));

    [Fact]
    public void MapTo_UndefinedSourceValue_IsNotMatchedByNumber()
        => Assert.Equal(DayOfWeek.Sunday, ((TestPetTypeB)5).MapTo<DayOfWeek>(DayOfWeek.Sunday));

    [Fact]
    public void MapTo_UndefinedSourceValue_WithoutDefault_Throws()
        => Assert.Throws<InvalidOperationException>(() => ((TestPetTypeB)5).MapTo<DayOfWeek>());

    [Fact]
    public void TryMapTo_UndefinedSourceValue_ReturnsFalse()
    {
        var success = ((TestPetTypeB)5).TryMapTo<DayOfWeek>(out var result);
        Assert.False(success);
        Assert.Equal(default(DayOfWeek), result);
    }

    [Fact]
    public void MapTo_Collection_UndefinedSourceValue_Throws()
        => Assert.Throws<InvalidOperationException>(
            () => new[] { (TestPetTypeB)5 }.MapTo<DayOfWeek>());

    [Fact]
    public void MapToOrSkip_UndefinedSourceValue_IsSkipped()
        => Assert.Empty(new[] { (TestPetTypeB)5 }.MapToOrSkip<DayOfWeek>());

    [Fact]
    public void MapTo_Collection_MapsEachValueByName_InSourceOrder()
        => Assert.Equal(
            [TestPetTypeA.Cat, TestPetTypeA.Dog],
            new[] { TestPetTypeB.Cat, TestPetTypeB.Dog }.MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_KeepsDuplicates()
        => Assert.Equal(
            [TestPetTypeA.Dog, TestPetTypeA.Dog],
            new[] { TestPetTypeB.Dog, TestPetTypeB.Dog }.MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_Empty_ReturnsEmptyList()
        => Assert.Empty(Array.Empty<TestPetTypeB>().MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_NoMatch_Throws()
        => Assert.Throws<InvalidOperationException>(
            () => new[] { TestPetTypeB.Dog, TestPetTypeB.Unknown }.MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => ((IEnumerable<TestPetTypeB>)null!).MapTo<TestPetTypeA>());

    [Fact]
    public void MapToOrSkip_Collection_DropsUnmatched_InSourceOrder()
        => Assert.Equal(
            [TestPetTypeA.Cat, TestPetTypeA.Dog],
            new[] { TestPetTypeB.Unknown, TestPetTypeB.Cat, (TestPetTypeB)24, TestPetTypeB.Dog }.MapToOrSkip<TestPetTypeA>());

    [Fact]
    public void MapToOrSkip_Collection_Empty_ReturnsEmptyList()
        => Assert.Empty(Array.Empty<TestPetTypeB>().MapToOrSkip<TestPetTypeA>());

    [Fact]
    public void MapToOrSkip_Collection_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => ((IEnumerable<TestPetTypeB>)null!).MapToOrSkip<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_Excluded_LeavesOutExcludedTargets()
        => Assert.Equal(
            [TestPetTypeA.Cat, TestPetTypeA.Dog],
            new[] { TestPetTypeA.None, TestPetTypeA.Cat, TestPetTypeA.Dog }.MapTo<TestPetTypeA>([TestPetTypeA.None]));

    [Fact]
    public void MapTo_Collection_Excluded_StillThrowsOnNoMatch()
        => Assert.Throws<InvalidOperationException>(
            () => new[] { TestPetTypeB.Unknown }.MapTo<TestPetTypeA>([TestPetTypeA.None]));

    [Fact]
    public void MapToOrSkip_Collection_Excluded_LeavesOutUnmatchedAndExcluded()
        => Assert.Equal(
            [TestPetTypeA.Cat],
            new[] { TestPetTypeB.Unknown, TestPetTypeB.Cat, TestPetTypeB.Dog }.MapToOrSkip<TestPetTypeA>([TestPetTypeA.Dog]));

    [Fact]
    public void MapTo_Collection_NonEnumItem_Throws()
        => Assert.Throws<ArgumentException>(
            () => new object[] { TestPetTypeB.Dog, "Dog" }.MapTo<TestPetTypeA>());

    [Fact]
    public void MapToOrSkip_Collection_NonEnumItem_Throws()
        => Assert.Throws<ArgumentException>(
            () => new object?[] { TestPetTypeB.Dog, null }.MapToOrSkip<TestPetTypeA>());

    [Fact]
    public void MapTo_IgnoresCaseByDefault()
    {
        Assert.Equal(TestPetTypeA.Cat, TestPetTypeUpperCase.CAT.MapTo<TestPetTypeA>());
        Assert.Equal(TestPetTypeA.Cat, TestPetTypeUpperCase.CAT.MapTo(TestPetTypeA.None));
    }

    [Theory]
    [InlineData(TestPetTypeA.Cat, true)]
    [InlineData(TestPetTypeA.None, false)]
    public void MapTo_IgnoreCase(
        TestPetTypeA expected,
        bool ignoreCase)
        => Assert.Equal(expected, TestPetTypeUpperCase.CAT.MapTo(TestPetTypeA.None, ignoreCase));

    [Fact]
    public void MapTo_RespectsCase_ExactNameStillMatches()
        => Assert.Equal(TestPetTypeA.Dog, TestPetTypeB.Dog.MapTo(TestPetTypeA.None, ignoreCase: false));

    [Fact]
    public void MapTo_NamesThatDifferOnlyInCase_ExactNameWins()
    {
        Assert.Equal(TestCaseCollidingType.OK, TestCaseCollidingSourceType.OK.MapTo<TestCaseCollidingType>());
        Assert.Equal(TestCaseCollidingType.OK, TestCaseCollidingSourceType.OK.MapTo(TestCaseCollidingType.None));
    }

    [Fact]
    public void MapTo_NamesThatDifferOnlyInCase_NameMatchingBoth_Throws()
        => Assert.Throws<InvalidOperationException>(() => TestCaseCollidingSourceType.ok.MapTo<TestCaseCollidingType>());

    [Fact]
    public void TryMapTo_NamesThatDifferOnlyInCase_NameMatchingBoth_ReturnsFalse()
    {
        var success = TestCaseCollidingSourceType.ok.TryMapTo<TestCaseCollidingType>(out var result);
        Assert.False(success);
        Assert.Equal(TestCaseCollidingType.None, result);
    }

    [Fact]
    public void MapToOrSkip_NamesThatDifferOnlyInCase_SkipsTheNameMatchingBoth()
        => Assert.Equal(
            [TestCaseCollidingType.None, TestCaseCollidingType.OK],
            new[] { TestCaseCollidingSourceType.None, TestCaseCollidingSourceType.OK, TestCaseCollidingSourceType.ok }
                .MapToOrSkip<TestCaseCollidingType>());

    [Fact]
    public void TryMapTo_IgnoresCaseByDefault()
    {
        var success = TestPetTypeUpperCase.CAT.TryMapTo<TestPetTypeA>(out var result);
        Assert.True(success);
        Assert.Equal(TestPetTypeA.Cat, result);
    }

    [Theory]
    [InlineData(true, TestPetTypeA.Cat, true)]
    [InlineData(false, TestPetTypeA.None, false)]
    public void TryMapTo_IgnoreCase(
        bool expected,
        TestPetTypeA expectedResult,
        bool ignoreCase)
    {
        var success = TestPetTypeUpperCase.CAT.TryMapTo<TestPetTypeA>(ignoreCase, out var result);
        Assert.Equal(expected, success);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void TryMapTo_IgnoreCase_UndefinedSourceValue_ReturnsFalse()
        => Assert.False(((TestPetTypeB)5).TryMapTo<DayOfWeek>(ignoreCase: true, out _));

    [Fact]
    public void MapTo_Collection_IgnoresCaseByDefault()
        => Assert.Equal(
            [TestPetTypeA.Cat, TestPetTypeA.Dog],
            new[] { TestPetTypeUpperCase.CAT, TestPetTypeUpperCase.DOG }.MapTo<TestPetTypeA>());

    [Fact]
    public void MapTo_Collection_IgnoreCase_True_Maps()
        => Assert.Equal(
            [TestPetTypeA.Dog],
            new[] { TestPetTypeUpperCase.CAT, TestPetTypeUpperCase.DOG }.MapTo<TestPetTypeA>(ignoreCase: true, [TestPetTypeA.Cat]));

    [Fact]
    public void MapTo_Collection_IgnoreCase_False_ThrowsOnCaseMismatch()
        => Assert.Throws<InvalidOperationException>(
            () => new[] { TestPetTypeUpperCase.CAT }.MapTo<TestPetTypeA>(ignoreCase: false));

    [Fact]
    public void MapTo_Collection_IgnoreCase_False_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => ((IEnumerable<TestPetTypeB>)null!).MapTo<TestPetTypeA>(ignoreCase: false));

    [Fact]
    public void MapToOrSkip_Collection_IgnoresCaseByDefault()
        => Assert.Equal(
            [TestPetTypeA.Cat],
            new[] { TestPetTypeUpperCase.CAT }.MapToOrSkip<TestPetTypeA>());

    [Fact]
    public void MapToOrSkip_Collection_IgnoreCase_True_Maps()
        => Assert.Equal(
            [TestPetTypeA.Cat],
            new[] { TestPetTypeUpperCase.CAT }.MapToOrSkip<TestPetTypeA>(ignoreCase: true));

    [Fact]
    public void MapToOrSkip_Collection_IgnoreCase_False_SkipsCaseMismatch()
        => Assert.Equal(
            [TestPetTypeA.Dog],
            new object[] { TestPetTypeUpperCase.CAT, TestPetTypeB.Dog, TestPetTypeB.Cat }.MapToOrSkip<TestPetTypeA>(ignoreCase: false, [TestPetTypeA.Cat]));

    [Fact]
    public void MapToOrSkip_Collection_IgnoreCase_False_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => ((IEnumerable<TestPetTypeB>)null!).MapToOrSkip<TestPetTypeA>(ignoreCase: false));

    [Theory]
    [InlineData("Display Red", TestColorType.Red)]
    [InlineData("Display Green", TestColorType.Green)]
    [InlineData("None", TestColorType.None)]
    public void GetName_WithAttributes(
        string expected,
        TestColorType value)
        => Assert.Equal(expected, value.GetName());

    [Theory]
    [InlineData("The color red", TestColorType.Red)]
    [InlineData("The color blue", TestColorType.Blue)]
    [InlineData("The color red", TestColorType.Red, false)]
    [InlineData("None", TestColorType.None)]
    public void GetDescription_WithAttributes(
        string expected,
        TestColorType value,
        bool useLocalizedIfPossible = true)
        => Assert.Equal(expected, value.GetDescription(useLocalizedIfPossible));
}