[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly)]

namespace Atc.Tests;

public class EnumTests
{
    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, "MONDAY")]
    public void GetEnumValue(
        DayOfWeek expected,
        string value)
    {
        Assert.Equal(expected, Enum<DayOfWeek>.GetEnumValue(value));
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday", false)]
    [InlineData(DayOfWeek.Sunday, "MONDAY", false)]
    [InlineData(DayOfWeek.Monday, "Monday", true)]
    [InlineData(DayOfWeek.Monday, "MONDAY", true)]
    public void GetEnumValue_IgnoreCase(
        DayOfWeek expected,
        string value,
        bool ignoreCase)
    {
        Assert.Equal(expected, Enum<DayOfWeek>.GetEnumValue(value, ignoreCase));
    }

    [Theory]
    [InlineData(true, AddressType.AllRegularly, AddressType.Address)]
    [InlineData(false, AddressType.Address, AddressType.AllRegularly)]
    [InlineData(false, AddressType.AllRegularly, AddressType.PreliminaryAddress)]
    [InlineData(true, AddressType.AllPreliminary, AddressType.PreliminaryAddress)]
    [InlineData(true, AddressType.All, AddressType.PreliminaryAddress)]
    public void HasFlag(
        bool expected,
        AddressType value,
        AddressType hasValue)
    {
        var actual = Enum<AddressType>.HasFlag(value, hasValue);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday", true)]
    [InlineData(DayOfWeek.Monday, "MONDAY", true)]
    public void TryGetEnumValue(
        DayOfWeek expected,
        string value,
        bool ignoreCase)
    {
        var isParsed = Enum<DayOfWeek>.TryGetEnumValue(value, ignoreCase, out var dayOfWeek);
        Assert.True(isParsed, "Can parse");
        Assert.True(expected.Equals(dayOfWeek), "Enum-value compare");
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, DayOfWeek.Monday)]
    public void TryGetEnumFromEnumType(
        DayOfWeek expected,
        Enum value)
    {
        var isParsed = Enum<DayOfWeek>.TryGetEnumValue(value, out var dayOfWeek);
        Assert.True(isParsed, "Can parse");
        Assert.True(expected.Equals(dayOfWeek), "Enum-value compare");
    }

    [Fact]
    public void TryGetEnumFromEnumType_NoMatchingName_ReturnsFalse()
    {
        var isParsed = Enum<DayOfWeek>.TryGetEnumValue(TestPetTypeB.Dog, out var dayOfWeek);
        Assert.False(isParsed);
        Assert.Equal(default(DayOfWeek), dayOfWeek);
    }

    [Fact]
    public void TryGetEnumFromEnumType_UndefinedValue_IsNotMatchedByNumber()
    {
        var isParsed = Enum<DayOfWeek>.TryGetEnumValue((TestPetTypeB)5, out var dayOfWeek);
        Assert.False(isParsed);
        Assert.Equal(default(DayOfWeek), dayOfWeek);
    }

    [Fact]
    public void TryGetEnumFromEnumType_NegativeUndefinedValue_IsNotMatchedByNumber()
    {
        var isParsed = Enum<SignedPetType>.TryGetEnumValue((TestPetTypeB)(-1), out var result);
        Assert.False(isParsed);
        Assert.Equal(SignedPetType.None, result);
    }

    [Fact]
    public void TryGetEnumFromEnumType_Null_ReturnsFalse()
        => Assert.False(Enum<DayOfWeek>.TryGetEnumValue((Enum?)null, out _));

    [Fact]
    public void TryGetEnumFromEnumType_IgnoresCaseByDefault()
    {
        var isParsed = Enum<TestPetTypeA>.TryGetEnumValue(TestPetTypeUpperCase.CAT, out var result);
        Assert.True(isParsed);
        Assert.Equal(TestPetTypeA.Cat, result);
    }

    [Theory]
    [InlineData(true, TestPetTypeA.Cat, true)]
    [InlineData(false, TestPetTypeA.None, false)]
    public void TryGetEnumFromEnumType_IgnoreCase(
        bool expected,
        TestPetTypeA expectedResult,
        bool ignoreCase)
    {
        var isParsed = Enum<TestPetTypeA>.TryGetEnumValue(TestPetTypeUpperCase.CAT, ignoreCase, out var result);
        Assert.Equal(expected, isParsed);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void TryGetEnumFromEnumType_IgnoreCase_False_ExactNameStillMatches()
    {
        var isParsed = Enum<TestPetTypeA>.TryGetEnumValue(TestPetTypeB.Dog, ignoreCase: false, out var result);
        Assert.True(isParsed);
        Assert.Equal(TestPetTypeA.Dog, result);
    }

    [Theory]
    [InlineData(true, TestCaseCollidingSourceType.OK, TestCaseCollidingType.OK)]
    [InlineData(false, TestCaseCollidingSourceType.ok, TestCaseCollidingType.None)]
    public void TryGetEnumFromEnumType_NamesThatDifferOnlyInCase(
        bool expected,
        TestCaseCollidingSourceType value,
        TestCaseCollidingType expectedResult)
    {
        var isParsed = Enum<TestCaseCollidingType>.TryGetEnumValue(value, out var result);
        Assert.Equal(expected, isParsed);
        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void TryGetEnumFromEnumType_FlagsCombination_IntoEnumWithoutFlags_IsNoMatch()
    {
        var isParsed = Enum<FileState>.TryGetEnumValue(FileAttributes.ReadOnly | FileAttributes.Hidden, out var result);
        Assert.False(isParsed);
        Assert.Equal(FileState.None, result);
    }

    [Fact]
    public void TryGetEnumFromEnumType_FlagsCombination_IntoFlagsEnum_Matches()
    {
        var isParsed = Enum<FileAttributes>.TryGetEnumValue(FileState.ReadOnly, out var result);
        Assert.True(isParsed);
        Assert.Equal(FileAttributes.ReadOnly, result);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TryGetEnumFromEnumType_IgnoreCase_UndefinedValue_IsNotMatchedByNumber(
        bool ignoreCase)
        => Assert.False(Enum<DayOfWeek>.TryGetEnumValue((TestPetTypeB)5, ignoreCase, out _));

    [Fact]
    public void TryGetEnumFromEnumType_IgnoreCase_Null_ReturnsFalse()
        => Assert.False(Enum<DayOfWeek>.TryGetEnumValue((Enum?)null, ignoreCase: false, out _));

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, "MONDAY")]
    public void ParseWithDefaultIgnoreCase(
        DayOfWeek expected,
        string value)
    {
        Assert.Equal(expected, Enum<DayOfWeek>.Parse(value));
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    public void ParseWithCaseSensitive(
        DayOfWeek expected,
        string value)
    {
        Assert.Equal(expected, Enum<DayOfWeek>.Parse(value, ignoreCase: false));
    }

    [Theory]
    [InlineData("MONDAY")]
    public void ParseWithCaseSensitiveExpectedThrows(string value)
    {
        Assert.Throws<ArgumentException>(() => Enum<DayOfWeek>.Parse(value, ignoreCase: false));
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday")]
    [InlineData(DayOfWeek.Monday, "MONDAY")]
    public void TryParseWithDefaultIgnoreCase(
        DayOfWeek expectedOut,
        string value)
    {
        var isParsed = Enum<DayOfWeek>.TryParse(value, out var dayOfWeek);
        Assert.True(isParsed);
        Assert.Equal(expectedOut, dayOfWeek);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, "Monday", true)]
    [InlineData(DayOfWeek.Monday, "MONDAY", true)]
    public void TryParse(
        DayOfWeek expected,
        string value,
        bool ignoreCase)
    {
        var isParsed = Enum<DayOfWeek>.TryParse(value, ignoreCase, out var dayOfWeek);
        Assert.True(isParsed, "Can parse");
        Assert.True(expected.Equals(dayOfWeek), "Enum-value compare");
    }

    [Theory]
    [SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "OK.")]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    public void ToArray<T>(
        T dummyForT,
        int expectedCount,
        DropDownFirstItemType dropDownFirstItemType,
        bool useDescriptionAttribute,
        bool includeDefault,
        SortDirectionType sortDirectionType,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
        where T : Enum
    {
        _ = dummyForT;

        // Act
        var actual = Enum<T>.ToArray(dropDownFirstItemType, useDescriptionAttribute, includeDefault, sortDirectionType, byFlagIncludeBase, byFlagIncludeCombined);

        // Assert
        actual
            .Cast<string>()
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    [SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "OK.")]
    public void ToDictionary<T>(
        T dummyForT,
        int expectedCount,
        DropDownFirstItemType dropDownFirstItemType,
        bool useDescriptionAttribute,
        bool includeDefault,
        SortDirectionType sortDirectionType,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
        where T : Enum
    {
        _ = dummyForT;

        // Act
        var actual = Enum<T>.ToDictionary(dropDownFirstItemType, useDescriptionAttribute, includeDefault, sortDirectionType, byFlagIncludeBase, byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    [SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "OK.")]
    public void ToDictionaryWithStringKey<T>(
        T dummyForT,
        int expectedCount,
        DropDownFirstItemType dropDownFirstItemType,
        bool useDescriptionAttribute,
        bool includeDefault,
        SortDirectionType sortDirectionType,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
        where T : Enum
    {
        _ = dummyForT;

        // Act
        var actual = Enum<T>.ToDictionaryWithStringKey(dropDownFirstItemType, useDescriptionAttribute, includeDefault, sortDirectionType, byFlagIncludeBase, byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    [SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "OK.")]
    public void ToKeyValuePairs<T>(
        T dummyForT,
        int expectedCount,
        DropDownFirstItemType dropDownFirstItemType,
        bool useDescriptionAttribute,
        bool includeDefault,
        SortDirectionType sortDirectionType,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
        where T : Enum
    {
        _ = dummyForT;

        // Act
        var actual = Enum<T>.ToKeyValuePairs(dropDownFirstItemType, useDescriptionAttribute, includeDefault, sortDirectionType, byFlagIncludeBase, byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    [SuppressMessage("Minor Code Smell", "S1481:Unused local variables should be removed", Justification = "OK.")]
    public void ToKeyValuePairsWithStringKey<T>(
        T dummyForT,
        int expectedCount,
        DropDownFirstItemType dropDownFirstItemType,
        bool useDescriptionAttribute,
        bool includeDefault,
        SortDirectionType sortDirectionType,
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined)
        where T : Enum
    {
        _ = dummyForT;

        // Act
        var actual = Enum<T>.ToKeyValuePairsWithStringKey(dropDownFirstItemType, useDescriptionAttribute, includeDefault, sortDirectionType, byFlagIncludeBase, byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [InlineData(true, 7)]
    [InlineData(false, 6)]
    public void ToReadOnlyDictionary(
        bool includeDefault,
        int expectedCount)
    {
        // Act
        var actual = Enum<DayOfWeek>.ToReadOnlyDictionary(includeDefault);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
        actual[DayOfWeek.Monday].Should().Be(1);
    }

    private enum SignedPetType
    {
        Lost = -1,
        None = 0,
    }

    private enum FileState
    {
        None,
        ReadOnly,
        Hidden,
    }
}