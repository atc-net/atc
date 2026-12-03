namespace Atc.Tests.Helpers;

public class BooleanExpressionEvaluatorTests
{
    [Theory]
    [InlineData("A", "A", BooleanExpressionResult.True)]
    [InlineData("A", "", BooleanExpressionResult.False)]
    [InlineData("A AND B", "A,B", BooleanExpressionResult.True)]
    [InlineData("A AND B", "A", BooleanExpressionResult.False)]
    [InlineData("A OR B", "B", BooleanExpressionResult.True)]
    [InlineData("A OR B", "", BooleanExpressionResult.False)]
    [InlineData("A XOR B", "A", BooleanExpressionResult.True)]
    [InlineData("A XOR B", "A,B", BooleanExpressionResult.False)]
    [InlineData("NOT A", "", BooleanExpressionResult.True)]
    [InlineData("NOT NOT A", "A", BooleanExpressionResult.True)]
    [InlineData("NOT NOT NOT A", "A", BooleanExpressionResult.False)]
    [InlineData("a and not b", "a", BooleanExpressionResult.True)]
    [InlineData("(A OR B) AND C", "A", BooleanExpressionResult.False)]
    [InlineData("A OR B AND C", "A", BooleanExpressionResult.True)]
    [InlineData("A XOR B OR C", "A,B,C", BooleanExpressionResult.True)]
    [InlineData("A OR B XOR C", "A,B,C", BooleanExpressionResult.True)]
    [InlineData("A AND B XOR C", "C", BooleanExpressionResult.True)]
    [InlineData("A XOR B AND C", "A,B,C", BooleanExpressionResult.False)]
    [InlineData("NOT A AND B", "B", BooleanExpressionResult.True)]
    [InlineData("NOT (A AND B)", "B", BooleanExpressionResult.True)]
    [InlineData("A XOR B XOR C", "A,B,C", BooleanExpressionResult.True)]
    [InlineData("((A))", "A", BooleanExpressionResult.True)]
    [InlineData("NOT(A)AND(B)", "B", BooleanExpressionResult.True)]
    [InlineData("door_1 AND sensor.temperature:high", "door_1,sensor.temperature:high", BooleanExpressionResult.True)]
    [InlineData("5b1eba26-8b25-f111-8341-7c1e52fbbe51 OR 0f8fad5b-d9cb-469f-a165-70867728950e", "0f8fad5b-d9cb-469f-a165-70867728950e", BooleanExpressionResult.True)]
    [InlineData("ANDROID OR ORACLE", "ORACLE", BooleanExpressionResult.True)]
    public void Evaluate_WithTrueIdentifiers(
        string expression,
        string trueIdentifiers,
        BooleanExpressionResult expected)
    {
        // Arrange
        var trueSet = trueIdentifiers.Split(',', StringSplitOptions.RemoveEmptyEntries);

        // Act
        var actual = BooleanExpressionEvaluator.Evaluate(expression, trueSet);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A AND")]
    [InlineData("AND A")]
    [InlineData("A B")]
    [InlineData("A NOT B")]
    [InlineData("NOT")]
    [InlineData("()")]
    [InlineData("(A")]
    [InlineData("A)")]
    [InlineData("(A))")]
    [InlineData("A AND OR B")]
    [InlineData("A && B")]
    [InlineData("{A}")]
    [InlineData("A = B")]
    public void Evaluate_Malformed_IsInvalid(string? expression)
    {
        // Act
        var actual = BooleanExpressionEvaluator.Evaluate(expression, ["A", "B"]);

        // Assert
        Assert.Equal(BooleanExpressionResult.Invalid, actual);
        Assert.False(BooleanExpressionEvaluator.IsValid(expression));
    }

    [Fact]
    public void Evaluate_WithComparer_MatchesIdentifiersThatWay()
    {
        // Act
        var ordinal = BooleanExpressionEvaluator.Evaluate("Door", ["door"]);
        var ignoreCase = BooleanExpressionEvaluator.Evaluate("Door", ["door"], StringComparer.OrdinalIgnoreCase);

        // Assert
        Assert.Equal(BooleanExpressionResult.False, ordinal);
        Assert.Equal(BooleanExpressionResult.True, ignoreCase);
    }

    [Fact]
    public void Evaluate_WithResolver_ResolvesEachIdentifierOnceInOrder()
    {
        // Arrange
        var resolved = new List<string>();

        // Act
        var actual = BooleanExpressionEvaluator.Evaluate(
            "B OR (A AND B) OR C",
            name =>
            {
                resolved.Add(name);
                return name == "B";
            });

        // Assert
        Assert.Equal(BooleanExpressionResult.True, actual);
        Assert.Equal(["B", "A", "C"], resolved);
    }

    [Fact]
    public void Evaluate_WithResolver_UnknownIdentifierIsInvalidEvenWhenItWouldNotMatter()
    {
        // Act
        var actual = BooleanExpressionEvaluator.Evaluate(
            "A OR Typo",
            name => name == "A" ? true : null);

        // Assert
        Assert.Equal(BooleanExpressionResult.Invalid, actual);
    }

    [Fact]
    public void Evaluate_NullArguments_Throw()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => BooleanExpressionEvaluator.Evaluate("A", (Func<string, bool?>)null!));
        Assert.Throws<ArgumentNullException>(() => BooleanExpressionEvaluator.Evaluate("A", (IEnumerable<string>)null!));
    }

    [Fact]
    public void IsValid_MaxDepth_LimitsParentheses()
    {
        // Arrange
        var depth3 = "(((A)))";
        var deep = new string('(', 1000) + "A" + new string(')', 1000);

        // Act & Assert
        Assert.True(BooleanExpressionEvaluator.IsValid(depth3, maxDepth: 3));
        Assert.False(BooleanExpressionEvaluator.IsValid(depth3, maxDepth: 2));
        Assert.True(BooleanExpressionEvaluator.IsValid("A", maxDepth: 0));
        Assert.False(BooleanExpressionEvaluator.IsValid("(A)", maxDepth: 0));
        Assert.False(BooleanExpressionEvaluator.IsValid(deep));
        Assert.Equal(BooleanExpressionResult.Invalid, BooleanExpressionEvaluator.Evaluate(deep, ["A"]));
    }

    [Fact]
    public void IsValid_LongNotChain_DoesNotNestDeeply()
    {
        // Arrange
        var expression = string.Concat(Enumerable.Repeat("NOT ", 10_001)) + "A";

        // Act & Assert
        Assert.True(BooleanExpressionEvaluator.IsValid(expression));
        Assert.Equal(BooleanExpressionResult.False, BooleanExpressionEvaluator.Evaluate(expression, ["A"]));
    }

    [Fact]
    public void TryGetIdentifiers_ReturnsDistinctIdentifiersInOrder()
    {
        // Act
        var actual = BooleanExpressionEvaluator.TryGetIdentifiers("(B OR A) AND NOT B XOR C", out var identifiers);

        // Assert
        Assert.True(actual);
        Assert.Equal(["B", "A", "C"], identifiers);
    }

    [Fact]
    public void TryGetIdentifiers_Malformed_ReturnsFalseAndEmpty()
    {
        // Act
        var actual = BooleanExpressionEvaluator.TryGetIdentifiers("A AND", out var identifiers);

        // Assert
        Assert.False(actual);
        Assert.Empty(identifiers);
    }

    [Theory]
    [InlineData(" AND ", BooleanExpressionResult.True)]
    [InlineData(" OR ", BooleanExpressionResult.True)]
    [InlineData(" XOR ", BooleanExpressionResult.False)]
    public void Evaluate_LongFlatChain_DoesNotNestDeeply(
        string separator,
        BooleanExpressionResult expected)
    {
        // Arrange: 100,000 terms; an even number of true terms makes XOR false
        var expression = string.Join(separator, Enumerable.Repeat("A", 100_000));

        // Act
        var actual = BooleanExpressionEvaluator.Evaluate(expression, ["A"]);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(BooleanExpressionEvaluator.MaxAllowedDepth + 1)]
    public void IsValid_MaxDepthOutOfRange_Throws(int maxDepth)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => BooleanExpressionEvaluator.IsValid("A", maxDepth));
    }
}