namespace Atc.Tests.Helpers.Enums;

public class EnumHelperTests
{
    [Theory]
    [InlineData("On", OnOffType.On)]
    [InlineData("Off", OnOffType.Off)]
    public void GetName(
        string expected,
        Enum input)
    {
        // Act
        var actual = EnumHelper.GetName(input);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("On", "On")]
    [InlineData("Off", "Off")]
    public void GetEnumValue_OnOffType(
        string expected,
        string input)
    {
        // Act
        var actual = EnumHelper.GetEnumValue<OnOffType>(input);

        // Assert
        Assert.Equal(expected, actual.ToString());
    }

    [Theory]
    [InlineData("On", "On", true)]
    [InlineData("Off", "Off", true)]
    [InlineData("On", "on", true)]
    [InlineData("Off", "off", true)]
    [InlineData("None", "on", false)]
    [InlineData("None", "off", false)]
    public void GetEnumValue_OnOffType_IgnoreCase(
        string expected,
        string input,
        bool ignoreCase)
    {
        // Act
        var actual = EnumHelper.GetEnumValue<OnOffType>(input, ignoreCase);

        // Assert
        Assert.Equal(expected, actual.ToString());
    }

    [Theory]
    [InlineData("Monday", DayOfWeek.Monday)]
    public void GetDescription(
        string expected,
        DayOfWeek value)
    {
        Assert.Equal(expected, EnumHelper.GetDescription(value));
    }

    [Theory]
    [InlineData(GlobalizationLcidConstants.Invariant, ForwardReverseType.Forward, "Forward")]
    [InlineData(GlobalizationLcidConstants.Invariant, ForwardReverseType.Forward, "forward")]
    [InlineData(GlobalizationLcidConstants.UnitedStates, ForwardReverseType.Forward, "Forward")]
    [InlineData(GlobalizationLcidConstants.UnitedStates, ForwardReverseType.Forward, "forward")]
    [InlineData(GlobalizationLcidConstants.Denmark, ForwardReverseType.Forward, "Fremad")]
    [InlineData(GlobalizationLcidConstants.Denmark, ForwardReverseType.Forward, "fremad")]
    public void GetValueFromDescription_ForwardReverseType(
        int arrangeUiLcid,
        ForwardReverseType expected,
        string input)
    {
        // Arrange
        if (arrangeUiLcid > 0)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(arrangeUiLcid);
        }

        // Act
        var actual = EnumHelper.GetValueFromDescription<ForwardReverseType>(input);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(ForwardReverseType.Forward, "Forward", true)]
    [InlineData(ForwardReverseType.Forward, "forward", true)]
    [InlineData(ForwardReverseType.Forward, "Forward", false)]
    [InlineData(ForwardReverseType.None, "forward", false)]
    [InlineData(ForwardReverseType.None, "FORWARD", false)]
    public void GetValueFromDescription_IgnoreCase(
        ForwardReverseType expected,
        string input,
        bool ignoreCase)
    {
        // Arrange
        Thread.CurrentThread.CurrentUICulture = GlobalizationConstants.EnglishCultureInfo;

        // Act
        var actual = EnumHelper.GetValueFromDescription<ForwardReverseType>(input, ignoreCase);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    public void ConvertEnumToArray<T>(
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
        // Arrange
        var enumType = dummyForT.GetType();

        // Act
        var actual = EnumHelper.ConvertEnumToArray(
            enumType,
            dropDownFirstItemType,
            useDescriptionAttribute,
            includeDefault,
            sortDirectionType,
            byFlagIncludeBase,
            byFlagIncludeCombined);

        // Assert
        actual
            .Cast<string>()
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    public void ConvertEnumToDictionary<T>(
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
        // Arrange
        var enumType = dummyForT.GetType();

        // Act
        var actual = EnumHelper.ConvertEnumToDictionary(
            enumType,
            dropDownFirstItemType,
            useDescriptionAttribute,
            includeDefault,
            sortDirectionType,
            byFlagIncludeBase,
            byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [MemberData(nameof(TestMemberDataForEnum.DayOfWeekData), MemberType = typeof(TestMemberDataForEnum), DisableDiscoveryEnumeration = true)]
    public void ConvertEnumToDictionaryWithStringKey<T>(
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
        // Arrange
        var enumType = dummyForT.GetType();

        // Act
        var actual = EnumHelper.ConvertEnumToDictionaryWithStringKey(
            enumType,
            dropDownFirstItemType,
            useDescriptionAttribute,
            includeDefault,
            sortDirectionType,
            byFlagIncludeBase,
            byFlagIncludeCombined);

        // Assert
        actual
            .Should().NotBeNull()
            .And.HaveCount(expectedCount);
    }

    [Theory]
    [InlineData(16, false)]
    [InlineData(17, true)]
    public void GetIndividualValues_CardinalDirectionType(
        int expected,
        bool includeDefault)
    {
        // Act
        var actual = EnumHelper.GetIndividualValues<CardinalDirectionType>(includeDefault);

        // Assert
        Assert.Equal(expected, actual.Count);
    }

    [Theory]
    [InlineData(16, false)]
    [InlineData(17, true)]
    public void GetIndividualValuesFromFlagEnum_CardinalDirectionType(
        int expected,
        bool includeDefault)
    {
        // Act
        var actual = EnumHelper.GetIndividualValuesFromFlagEnum<CardinalDirectionType>(includeDefault);

        // Assert
        Assert.Equal(expected, actual.Count);
    }

    [Theory]
    [InlineData(4, false, CardinalDirectionType.Simple)]
    [InlineData(5, true, CardinalDirectionType.Simple)]
    [InlineData(8, false, CardinalDirectionType.Medium)]
    [InlineData(9, true, CardinalDirectionType.Medium)]
    [InlineData(16, false, CardinalDirectionType.Advanced)]
    [InlineData(17, true, CardinalDirectionType.Advanced)]
    public void GetIndividualValuesByCombinedValueFromFlagEnum_CardinalDirectionType(
        int expected,
        bool includeDefault,
        CardinalDirectionType cardinalDirectionType)
    {
        // Act
        var actual = EnumHelper.GetIndividualValuesByCombinedValueFromFlagEnum(
            cardinalDirectionType,
            includeDefault);

        // Assert
        Assert.Equal(expected, actual.Count);
    }

    [Theory]
    [InlineData(6, false)]
    [InlineData(7, true)]
    public void GetIndividualValuesFromEnum_DayOfWeek(
        int expected,
        bool includeDefault)
    {
        // Act
        var actual = EnumHelper.GetIndividualValuesFromEnum<DayOfWeek>(includeDefault);

        // Assert
        Assert.Equal(expected, actual.Count);
    }

    [Fact]
    public void ConvertEnumToReadOnlyDictionary_ContainsAllDefinedMembers_WithUnderlyingIntValues()
    {
        // Act
        var actual = EnumHelper.ConvertEnumToReadOnlyDictionary<DayOfWeek>();

        // Assert
        actual.Should().HaveCount(7);
        actual[DayOfWeek.Sunday].Should().Be(0);
        actual[DayOfWeek.Monday].Should().Be(1);
        actual[DayOfWeek.Tuesday].Should().Be(2);
        actual[DayOfWeek.Wednesday].Should().Be(3);
        actual[DayOfWeek.Thursday].Should().Be(4);
        actual[DayOfWeek.Friday].Should().Be(5);
        actual[DayOfWeek.Saturday].Should().Be(6);
    }

    [Fact]
    public void ConvertEnumToReadOnlyDictionary_ExcludesZeroValue_WhenIncludeDefaultFalse()
    {
        // Act
        var actual = EnumHelper.ConvertEnumToReadOnlyDictionary<DayOfWeek>(includeDefault: false);

        // Assert
        actual.Should().HaveCount(6);
        actual.ContainsKey(DayOfWeek.Sunday).Should().BeFalse();
        actual[DayOfWeek.Monday].Should().Be(1);
    }

    [Theory]
    [InlineData(true, true, 20)] // 1 default + 16 single-bit + 3 combined
    [InlineData(true, false, 17)] // 1 default + 16 single-bit
    [InlineData(false, true, 4)] // 1 default + 3 combined
    public void ConvertEnumToReadOnlyDictionary_FlagsEnum_RespectsByFlagIncludeBaseAndCombined(
        bool byFlagIncludeBase,
        bool byFlagIncludeCombined,
        int expectedCount)
    {
        // Act
        var actual = EnumHelper.ConvertEnumToReadOnlyDictionary<CardinalDirectionType>(
            includeDefault: true,
            byFlagIncludeBase,
            byFlagIncludeCombined);

        // Assert
        actual.Should().HaveCount(expectedCount);
    }

    [Fact]
    public void ConvertEnumToReadOnlyDictionary_NonIntUnderlyingType_StillReturnsCorrectIntValues()
    {
        // Act
        var actual = EnumHelper.ConvertEnumToReadOnlyDictionary<ByteBackedTest>();

        // Assert
        actual.Should().HaveCount(3);
        actual[ByteBackedTest.Zero].Should().Be(0);
        actual[ByteBackedTest.One].Should().Be(1);
        actual[ByteBackedTest.TwoHundred].Should().Be(200);
    }

    [Fact]
    public void GetNameDifferences_DifferentNames_ListsTheNamesOnEachSide()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<TestPetTypeA, TestPetTypeB>();

        // Assert
        Assert.True(actual.HasDifferences);
        Assert.Equal(["None"], actual.OnlyInSource);
        Assert.Equal(["Unknown"], actual.OnlyInTarget);
        Assert.Equal("Only in TestPetTypeA: None. Only in TestPetTypeB: Unknown.", actual.ToString());
    }

    [Fact]
    public void GetNameDifferences_SameNamesInAnotherOrder_HasNoDifferences()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<TestPetTypeB, PetTypeWithOtherValues>();

        // Assert
        Assert.False(actual.HasDifferences);
        Assert.Empty(actual.OnlyInSource);
        Assert.Empty(actual.OnlyInTarget);
        Assert.Equal("TestPetTypeB and PetTypeWithOtherValues have the same names.", actual.ToString());
    }

    [Fact]
    public void GetNameDifferences_OneSideHasMore_ListsOnlyThatSide()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<TestPetTypeA, PetTypeWithBird>();

        // Assert
        Assert.Empty(actual.OnlyInSource);
        Assert.Equal(["Bird"], actual.OnlyInTarget);
        Assert.Equal("Only in PetTypeWithBird: Bird.", actual.ToString());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void GetNameDifferences_IgnoreCase(
        bool ignoreCase,
        bool expectedHasDifferences)
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<TestPetTypeA, PetTypeUpperCase>(ignoreCase);

        // Assert
        Assert.Equal(expectedHasDifferences, actual.HasDifferences);
    }

    [Fact]
    public void GetNameDifferences_MatchesMapTo()
    {
        // Arrange
        var differences = EnumHelper.GetNameDifferences<TestPetTypeA, TestPetTypeB>();

        // Act & Assert
        foreach (var value in Enum.GetValues<TestPetTypeA>())
        {
            var mapsToTarget = value.TryMapTo<TestPetTypeB>(out _);
            Assert.Equal(!differences.OnlyInSource.Contains(value.ToString(), StringComparer.Ordinal), mapsToTarget);
        }
    }

    [Fact]
    public void GetNameDifferences_Values_SameNames_HasNoDifferences()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(
            [new WirePetType("Dog"), new WirePetType("None"), new WirePetType("Cat")]);

        // Assert
        Assert.False(actual.HasDifferences);
        Assert.Equal("WirePetType and TestPetTypeA have the same names.", actual.ToString());
    }

    [Fact]
    public void GetNameDifferences_Values_DifferentNames_ListsTheNamesOnEachSide()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(
            [new WirePetType("Cat"), new WirePetType("Dog"), new WirePetType("Bird")]);

        // Assert
        Assert.Equal(["Bird"], actual.OnlyInSource);
        Assert.Equal(["None"], actual.OnlyInTarget);
        Assert.Equal("Only in WirePetType: Bird. Only in TestPetTypeA: None.", actual.ToString());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void GetNameDifferences_Values_IgnoreCase(
        bool ignoreCase,
        bool expectedHasDifferences)
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(
            [new WirePetType("none"), new WirePetType("cat"), new WirePetType("dog")],
            ignoreCase);

        // Assert
        Assert.Equal(expectedHasDifferences, actual.HasDifferences);
    }

    [Fact]
    public void GetNameDifferences_Values_IgnoresCaseByDefault()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(
            [new WirePetType("None"), new WirePetType("cat"), new WirePetType("Dog")]);

        // Assert
        Assert.False(actual.HasDifferences);
    }

    [Fact]
    public void GetNameDifferences_Values_DuplicatesCountOnce()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(
            [new WirePetType("Bird"), new WirePetType("Cat"), new WirePetType("Bird")]);

        // Assert
        Assert.Equal(["Bird"], actual.OnlyInSource);
    }

    [Fact]
    public void GetNameDifferences_Values_AcceptsStrings()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<string, TestPetTypeA>(["None", "Cat", "Dog", null!]);

        // Assert
        Assert.False(actual.HasDifferences);
    }

    [Fact]
    public void GetNameDifferences_Values_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(null!));

    [Fact]
    public void GetNameDifferences_Values_MatchesToEnumByNameOrDefault()
    {
        // Arrange
        WirePetType[] values = [new("Cat"), new("Dog"), new("Bird"), new("cat")];
        var differences = EnumHelper.GetNameDifferences<WirePetType, TestPetTypeA>(values, ignoreCase: false);
        const TestPetTypeA noMatch = (TestPetTypeA)(-1);

        // Act & Assert
        foreach (var value in values)
        {
            var maps = value.ToString().ToEnumByNameOrDefault(noMatch, ignoreCase: false) != noMatch;
            Assert.Equal(!differences.OnlyInSource.Contains(value.ToString(), StringComparer.Ordinal), maps);
        }
    }

    [Fact]
    public void GetNameDifferences_NamesThatDifferOnlyInCase_MatchMapTo()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<TestCaseCollidingSourceType, TestCaseCollidingType>();

        // Assert: "ok" matches both Ok and OK, so it has no match, and "Ok" matches both OK and ok the other way
        Assert.Equal(["ok"], actual.OnlyInSource);
        Assert.Equal(["Ok"], actual.OnlyInTarget);
        Assert.False(TestCaseCollidingSourceType.ok.TryMapTo<TestCaseCollidingType>(out _));
        Assert.False(TestCaseCollidingType.Ok.TryMapTo<TestCaseCollidingSourceType>(out _));
    }

    [Fact]
    public void GetNameDifferences_Values_NamesThatDifferOnlyInCase()
    {
        // Act
        var actual = EnumHelper.GetNameDifferences<string, TestCaseCollidingType>(["ok", "OK", "None"]);

        // Assert
        Assert.Equal(["ok"], actual.OnlyInSource);
        Assert.Equal(["Ok"], actual.OnlyInTarget);
    }

    [Fact]
    public void GetWireValueDifferences_SameValues_HasNoDifferences()
    {
        // Act
        var actual = EnumHelper.GetWireValueDifferences<string, TestWireDeviceStatus>(
            ["Unknown", "online", "in-maintenance", "out-of-order", "retired", "3"]);

        // Assert
        Assert.False(actual.HasDifferences, actual.ToString());
    }

    [Fact]
    public void GetWireValueDifferences_DifferentValues_ListsTheValuesOnEachSide()
    {
        // Act
        var actual = EnumHelper.GetWireValueDifferences<WirePetType, TestWireDeviceStatus>(
            [new("online"), new("in-maintenance"), new("decommissioned"), new("retired"), new("3"), new("online")]);

        // Assert
        Assert.Equal(["decommissioned"], actual.OnlyInSource);
        Assert.Equal(["Unknown", "out-of-order"], actual.OnlyInTarget);
        Assert.Equal(
            "Only in WirePetType: decommissioned. Only in TestWireDeviceStatus: Unknown, out-of-order.",
            actual.ToString());
    }

    [Fact]
    public void GetWireValueDifferences_MemberNameCoversTheMember()
    {
        // Act
        var actual = EnumHelper.GetWireValueDifferences<string, TestWireDeviceStatus>(
            ["Unknown", "Online", "InMaintenance", "OutOfOrder", "Retired", "Three"]);

        // Assert
        Assert.False(actual.HasDifferences, actual.ToString());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void GetWireValueDifferences_IgnoreCase(
        bool ignoreCase,
        bool expectedHasDifferences)
    {
        // Act
        var actual = EnumHelper.GetWireValueDifferences<string, TestWireDeviceStatus>(
            ["UNKNOWN", "Online", "IN-MAINTENANCE", "out-of-order", "retired", "3"],
            ignoreCase);

        // Assert
        Assert.Equal(expectedHasDifferences, actual.HasDifferences);
    }

    [Fact]
    public void GetWireValueDifferences_ValuesThatCollide()
    {
        // Act
        var actual = EnumHelper.GetWireValueDifferences<string, TestCaseCollidingWireType>(
            ["None", "ACTIVE", "active", "paused", "Retired", "retired-member"]);

        // Assert
        Assert.Equal(["ACTIVE", "paused"], actual.OnlyInSource);
        Assert.Equal(["Active", "paused"], actual.OnlyInTarget);
    }

    [Fact]
    public void GetWireValueDifferences_Null_Throws()
        => Assert.Throws<ArgumentNullException>(
            () => EnumHelper.GetWireValueDifferences<string, TestWireDeviceStatus>(null!));

    [Fact]
    public void GetWireValueDifferences_MatchesToEnumByWireValueOrDefault()
    {
        // Arrange
        string[] values = ["online", "ONLINE", "InMaintenance", "decommissioned", "ACTIVE", "active", "paused", "3", " retired "];
        var differences = EnumHelper.GetWireValueDifferences<string, TestCaseCollidingWireType>(values);
        var deviceDifferences = EnumHelper.GetWireValueDifferences<string, TestWireDeviceStatus>(values);

        // Act & Assert
        foreach (var value in values)
        {
            var maps = value.TryParseEnumByWireValue<TestCaseCollidingWireType>(out _);
            Assert.Equal(!differences.OnlyInSource.Contains(value, StringComparer.Ordinal), maps);

            var mapsDevice = value.TryParseEnumByWireValue<TestWireDeviceStatus>(out _);
            Assert.Equal(!deviceDifferences.OnlyInSource.Contains(value, StringComparer.Ordinal), mapsDevice);
        }
    }

    /// <summary>
    /// Stands in for an extensible enum generated by Atc.Rest.Api.SourceGenerator: a struct whose
    /// <see cref="ToString"/> is the value on the wire.
    /// </summary>
    private readonly record struct WirePetType(string Value)
    {
        public override string ToString()
            => Value;
    }

    private enum PetTypeWithOtherValues
    {
        Cat = 10,
        Unknown = 20,
        Dog = 30,
    }

    private enum PetTypeWithBird
    {
        None,
        Cat,
        Dog,
        Bird,
    }

    [SuppressMessage("Naming", "CA1712:Do not prefix enum values with type name", Justification = "Test fixture for case-insensitive name matching.")]
    private enum PetTypeUpperCase
    {
        NONE,
        CAT,
        DOG,
    }

    [SuppressMessage("Minor Code Smell", "S4022:Enumerations should have \"Int32\" storage", Justification = "Test fixture verifying non-int underlying-type support.")]
    private enum ByteBackedTest : byte
    {
        Zero = 0,
        One = 1,
        TwoHundred = 200,
    }
}