// ReSharper disable ConvertToConstant.Local
namespace Atc.Tests.Extensions;

public class ObjectExtensionsTests
{
    [Fact]
    public void GetTypeName()
    {
        // Arrange
        var sut = new LogKeyValueItem();

        // Act
        var actual = sut.GetTypeName();

        // Assert
        Assert.Equal("LogKeyValueItem", actual);
    }

    [Fact]
    public void GetTypeFullName()
    {
        // Arrange
        var sut = new LogKeyValueItem();

        // Act
        var actual = sut.GetTypeFullName();

        // Assert
        Assert.Equal("Atc.Data.Models.LogKeyValueItem", actual);
    }

    [Fact]
    public void GetPropertyValue()
    {
        // Arrange
        var sut = new LogKeyValueItem(
            LogCategoryType.Debug,
            "MyKey",
            "MyValue",
            "MyDescription");

        // Act
        var actualLogCategory = sut.GetPropertyValue("LogCategory");
        var actualKey = sut.GetPropertyValue("Key");
        var actualValue = sut.GetPropertyValue("Value");
        var actualDescription = sut.GetPropertyValue("Description");

        // Assert
        Assert.Equal(LogCategoryType.Debug, actualLogCategory);
        Assert.Equal("MyKey", actualKey);
        Assert.Equal("MyValue", actualValue);
        Assert.Equal("MyDescription", actualDescription);
    }

    [Fact]
    public void Clone()
    {
        // Arrange
        var sut = new LogKeyValueItem(
            LogCategoryType.Debug,
            "MyKey",
            "MyValue",
            "MyDescription");

        // Act
        var actual = sut.Clone();

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(JsonSerializer.Serialize(sut), JsonSerializer.Serialize(actual));
    }

    [Fact]
    public void Clone_CloneStrategyType()
    {
        // Arrange
        var cloneStrategy = CloneStrategyType.Json;
        var sut = new LogKeyValueItem(
            LogCategoryType.Debug,
            "MyKey",
            "MyValue",
            "MyDescription");

        // Act
        var actual = sut.Clone(cloneStrategy);

        // Assert
        Assert.NotNull(actual);
        Assert.Equal(JsonSerializer.Serialize(sut), JsonSerializer.Serialize(actual));
    }

    [Fact]
    public void ToStringNormalized_WithValue()
    {
        // Arrange
        object sut = "Hello\r\nWorld";

        // Act
        var actual = sut.ToStringNormalized();

        // Assert
        Assert.Equal($"Hello{Environment.NewLine}World", actual);
    }

    [Fact]
    public void ToStringNormalized_WithNull()
    {
        // Arrange
        object? sut = null;

        // Act
        var actual = sut.ToStringNormalized();

        // Assert
        Assert.Equal(string.Empty, actual);
    }

    [Fact]
    public void ToStringNormalized_WithInteger()
    {
        // Arrange
        object sut = 123;

        // Act
        var actual = sut.ToStringNormalized();

        // Assert
        Assert.Equal("123", actual);
    }

    [Fact]
    public void ToStringTrimmed_WithValue()
    {
        // Arrange
        object sut = "  Hello World  ";

        // Act
        var actual = sut.ToStringTrimmed();

        // Assert
        Assert.Equal("Hello World", actual);
    }

    [Fact]
    public void ToStringTrimmed_WithNull()
    {
        // Arrange
        object? sut = null;

        // Act
        var actual = sut.ToStringTrimmed();

        // Assert
        Assert.Equal(string.Empty, actual);
    }

    [Fact]
    public void ToStringTrimmed_WithNoWhitespace()
    {
        // Arrange
        object sut = "Hello";

        // Act
        var actual = sut.ToStringTrimmed();

        // Assert
        Assert.Equal("Hello", actual);
    }

    [Fact]
    public void IsEquivalentTo_SameValues_IsTrue()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();

        // Act & Assert
        Assert.True(first.IsEquivalentTo(second));
    }

    [Fact]
    public void IsEquivalentTo_Nulls()
    {
        // Arrange
        EquivalenceOrder? none = null;

        // Act & Assert
        Assert.True(none.IsEquivalentTo(null));
        Assert.False(none.IsEquivalentTo(CreateOrder()));
        Assert.False(CreateOrder().IsEquivalentTo(none));
    }

    [Fact]
    public void IsEquivalentTo_IgnoresTheTypesOwnEquals()
    {
        // Arrange: Equals compares only the id
        var first = CreateOrder();
        var second = CreateOrder();
        second.Customer.Name = "Changed";

        // Act & Assert
        Assert.Equal(first.Customer, second.Customer);
        Assert.False(first.IsEquivalentTo(second));
    }

    [Fact]
    public void IsEquivalentTo_WithExcludedName_SkipsItAtEveryDepth()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Modified = second.Modified.AddDays(1);
        second.Customer.Modified = second.Customer.Modified.AddDays(1);

        // Act & Assert
        Assert.False(first.IsEquivalentTo(second));
        Assert.True(first.IsEquivalentTo(second, ["Modified"]));
        Assert.False(first.IsEquivalentTo(second, ["Customer.Modified"]));
    }

    [Fact]
    public void GetChangedPropertyNames_ListsThePathsOfChangedValues()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Status = "Shipped";
        second.Customer.Name = "Changed";
        second.Lines[1].Quantity = 99;
        second.Settings["Theme"] = "Light";
        second.Settings["Language"] = "da";

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Status", "Customer.Name", "Lines[1].Quantity", "Settings[Theme]", "Settings[Language]"], actual);
    }

    [Fact]
    public void GetChangedPropertyNames_ListWithAnotherCount_IsReportedAsAWhole()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Lines.Add(new EquivalenceLine { Product = "Extra", Quantity = 1 });

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Lines"], actual);
    }

    [Fact]
    public void GetChangedPropertyNames_ListOrderMatters_SetOrderDoesNot()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Lines.Reverse();
        second.Tags = new HashSet<string>(["urgent", "export"], StringComparer.Ordinal);

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Lines[0].Product", "Lines[0].Quantity", "Lines[1].Product", "Lines[1].Quantity"], actual);
    }

    [Fact]
    public void GetChangedPropertyNames_SetWithAnotherItem_IsReportedAsAWhole()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Tags = new HashSet<string>(["export", "later"], StringComparer.Ordinal);

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Tags"], actual);
    }

    [Fact]
    public void GetChangedPropertyNames_NullAndTypeChanges()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        second.Note = "A note";
        second.Payload = 42;

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Note", "Payload"], actual);
    }

    [Fact]
    public void GetChangedPropertyNames_Cycles_AreSafe()
    {
        // Arrange
        var first = CreateOrder();
        var second = CreateOrder();
        first.Customer.LastOrder = first;
        second.Customer.LastOrder = second;
        second.Customer.Name = "Changed";

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Customer.Name"], actual);

        var third = CreateOrder();
        third.Customer.LastOrder = third;
        Assert.True(first.IsEquivalentTo(third));
    }

    [Fact]
    public void GetChangedPropertyNames_Records_AreComparedByTheirProperties()
    {
        // Arrange
        var first = new EquivalenceRecord("A", [1, 2]);
        var second = new EquivalenceRecord("A", [1, 2]);
        var third = new EquivalenceRecord("A", [1, 3]);

        // Act & Assert
        Assert.NotEqual(first, second);
        Assert.Empty(first.GetChangedPropertyNames(second));
        Assert.Equal(["Values[1]"], first.GetChangedPropertyNames(third));
    }

    [Fact]
    public void GetChangedPropertyNames_InvalidArguments_Throw()
    {
        // Arrange
        object order = CreateOrder();
        object line = new EquivalenceLine();
        EquivalenceOrder? none = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none.GetChangedPropertyNames(CreateOrder()));
        Assert.Throws<ArgumentNullException>(() => CreateOrder().GetChangedPropertyNames(null!));
        Assert.Throws<ArgumentException>(() => order.GetChangedPropertyNames(line));
    }

    private static EquivalenceOrder CreateOrder()
        => new()
        {
            Id = 1,
            Status = "New",
            Modified = new DateTimeOffset(2025, 1, 1, 10, 0, 0, TimeSpan.Zero),
            Customer = new EquivalenceCustomer
            {
                Id = 7,
                Name = "Contoso",
                Modified = new DateTimeOffset(2025, 1, 1, 10, 0, 0, TimeSpan.Zero),
            },
            Lines =
            [
                new EquivalenceLine { Product = "Cable", Quantity = 2 },
                new EquivalenceLine { Product = "Plug", Quantity = 1 },
            ],
            Tags = new HashSet<string>(["export", "urgent"], StringComparer.Ordinal),
            Settings = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Theme"] = "Dark",
            },
        };

    private sealed class EquivalenceOrder
    {
        public int Id { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTimeOffset Modified { get; set; }

        public EquivalenceCustomer Customer { get; set; } = new();

        public List<EquivalenceLine> Lines { get; set; } = [];

        public ISet<string> Tags { get; set; } = new HashSet<string>(StringComparer.Ordinal);

        public Dictionary<string, string> Settings { get; set; } = new(StringComparer.Ordinal);

        public string? Note { get; set; }

        public object? Payload { get; set; }
    }

    private sealed class EquivalenceCustomer : IEquatable<EquivalenceCustomer>
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public DateTimeOffset Modified { get; set; }

        public EquivalenceOrder? LastOrder { get; set; }

        public bool Equals(EquivalenceCustomer? other)
            => other is not null && Id == other.Id;

        public override bool Equals(object? obj)
            => Equals(obj as EquivalenceCustomer);

        public override int GetHashCode()
            => Id;
    }

    private sealed class EquivalenceLine
    {
        public string Product { get; set; } = string.Empty;

        public int Quantity { get; set; }
    }

    private sealed record EquivalenceRecord(
        string Name,
        IReadOnlyList<int> Values);

    [Fact]
    public void GetChangedPropertyNames_FileSystemInfo_IsComparedByFullPath()
    {
        // Arrange
        var first = new EquivalenceFolder { Folder = new DirectoryInfo(Path.Combine(Path.GetTempPath(), "a")) };
        var same = new EquivalenceFolder { Folder = new DirectoryInfo(Path.Combine(Path.GetTempPath(), "a")) };
        var other = new EquivalenceFolder { Folder = new DirectoryInfo(Path.Combine(Path.GetTempPath(), "b")) };

        // Act & Assert
        Assert.True(first.IsEquivalentTo(same));
        Assert.Equal(["Folder"], first.GetChangedPropertyNames(other));
    }

    [Fact]
    public void IsEquivalentTo_SpanProperties_AreSkipped()
    {
        // Arrange: Encoding.Preamble is a ReadOnlySpan<byte>
        var first = new EquivalenceText { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true) };
        var second = new EquivalenceText { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true) };

        // Act & Assert
        Assert.True(first.IsEquivalentTo(second));
    }

    [Fact]
    public void GetChangedPropertyNames_NestedTooDeeply_Throws()
    {
        // Arrange
        var first = CreateChain(100);
        var second = CreateChain(100);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => first.GetChangedPropertyNames(second));
        Assert.Contains("exclude", exception.Message, StringComparison.Ordinal);
    }

    private static EquivalenceChainLink CreateChain(int length)
    {
        var head = new EquivalenceChainLink();
        var current = head;

        for (var i = 1; i < length; i++)
        {
            current.Next = new EquivalenceChainLink();
            current = current.Next;
        }

        return head;
    }

    private sealed class EquivalenceFolder
    {
        public DirectoryInfo? Folder { get; set; }
    }

    private sealed class EquivalenceText
    {
        public Encoding? Encoding { get; set; }
    }

    private sealed class EquivalenceChainLink
    {
        public EquivalenceChainLink? Next { get; set; }
    }

    [Fact]
    public void MapViaJson_CopiesIntoATypeWithTheSameShape()
    {
        // Arrange
        var source = new MapSource { Id = 7, Name = "Pump", Tags = ["a", "b"], OnlyInSource = "dropped" };

        // Act
        var actual = source.MapViaJson<MapTarget>();

        // Assert
        Assert.Equal(7, actual.Id);
        Assert.Equal("Pump", actual.Name);
        Assert.Equal(["a", "b"], actual.Tags, StringComparer.Ordinal);
        Assert.Equal("default", actual.OnlyInTarget);
    }

    [Fact]
    public void MapViaJson_UsesTheOptions()
    {
        // Arrange
        var source = new MapSource { Id = 1, Name = "x" };
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

        // Act
        var actual = source.MapViaJson<MapTarget>(options);

        // Assert
        Assert.Equal(1, actual.Id);
        Assert.Equal("x", actual.Name);
    }

    [Fact]
    public void MapViaJson_Null_Throws()
    {
        // Arrange
        object? none = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => none!.MapViaJson<MapTarget>());
    }

    private sealed class MapSource
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public IList<string> Tags { get; set; } = [];

        public string OnlyInSource { get; set; } = string.Empty;
    }

    private sealed record MapTarget(
        int Id,
        string Name,
        IList<string>? Tags,
        string OnlyInTarget = "default");

    [Fact]
    public void IsEquivalentTo_TypeWithPublicFields_ComparesTheFields()
    {
        // Arrange
        var first = new FieldPoint { X = 1, Y = 2 };
        var same = new FieldPoint { X = 1, Y = 2 };
        var other = new FieldPoint { X = 1, Y = 3 };

        // Act & Assert
        Assert.True(first.IsEquivalentTo(same));
        Assert.False(first.IsEquivalentTo(other));
        Assert.Equal(["Y"], first.GetChangedPropertyNames(other));
    }

    [Fact]
    public void GetChangedPropertyNames_PropertiesAndFields_PropertiesFirst()
    {
        // Arrange
        var first = new MixedMembers { Name = "a", Count = 1 };
        var second = new MixedMembers { Name = "b", Count = 2 };

        // Act
        var actual = first.GetChangedPropertyNames(second);

        // Assert
        Assert.Equal(["Name", "Count"], actual);
    }

    [Fact]
    public void IsEquivalentTo_GetterThatThrows_DoesNotThrow()
    {
        // Arrange
        using var firstStream = new MemoryStream([1, 2, 3]);
        using var secondStream = new MemoryStream([1, 2, 3]);
        var first = new ThrowingGetter { Name = "a", Fail = true };
        var bothFail = new ThrowingGetter { Name = "a", Fail = true };
        var oneFails = new ThrowingGetter { Name = "a", Fail = false };

        // Act & Assert
        Assert.True(firstStream.IsEquivalentTo(secondStream));
        Assert.True(first.IsEquivalentTo(bothFail));
        Assert.Equal(["Fail", "Value"], first.GetChangedPropertyNames(oneFails));
    }

    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields", Justification = "The test needs public fields.")]
    [SuppressMessage("Major Code Smell", "S1104:Fields should not have public accessibility", Justification = "The test needs public fields.")]
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:Fields should be private", Justification = "The test needs public fields.")]
    private sealed class FieldPoint
    {
        public int X;
        public int Y;
    }

    [SuppressMessage("Design", "CA1051:Do not declare visible instance fields", Justification = "The test needs public fields.")]
    [SuppressMessage("Major Code Smell", "S1104:Fields should not have public accessibility", Justification = "The test needs public fields.")]
    [SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:Fields should be private", Justification = "The test needs public fields.")]
    private sealed class MixedMembers
    {
        public int Count;

        public string Name { get; set; } = string.Empty;
    }

    [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = "Read by the comparison through reflection.")]
    private sealed class ThrowingGetter
    {
        public string Name { get; set; } = string.Empty;

        public bool Fail { get; set; }

        public int Value
            => Fail
                ? throw new InvalidOperationException("Not available.")
                : 1;
    }
}