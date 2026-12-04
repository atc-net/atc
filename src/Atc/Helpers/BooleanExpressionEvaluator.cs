namespace Atc.Helpers;

/// <summary>
/// Evaluates boolean expressions over named true/false values, such as
/// <c>(DoorOpen AND NOT Armed) OR Alarm XOR Test</c>, for rules that users or configuration write.
/// </summary>
/// <remarks>
/// <para>
/// The operators are <c>NOT</c>, <c>AND</c>, <c>XOR</c> and <c>OR</c>, in that order of precedence (so
/// <c>A OR B AND C</c> means <c>A OR (B AND C)</c>), written in any case and grouped with parentheses.
/// Operators of the same precedence are applied left to right.
/// </para>
/// <para>
/// An identifier is a run of letters, digits and the characters <c>_ - . :</c>, so names such as <c>door_1</c>,
/// <c>sensor.temperature</c> and GUIDs work as they are. An identifier cannot be one of the operator words.
/// </para>
/// <para>
/// A malformed expression never throws: it gives <see cref="BooleanExpressionResult.Invalid"/>. So does an
/// identifier the resolver does not know, wherever it is in the expression, so a misspelt name is always caught.
/// </para>
/// </remarks>
public static class BooleanExpressionEvaluator
{
    /// <summary>
    /// The parenthesis nesting depth allowed by default.
    /// </summary>
    public const int DefaultMaxDepth = 32;

    /// <summary>
    /// The largest nesting depth a caller may allow; deeper nesting could exhaust the stack.
    /// </summary>
    public const int MaxAllowedDepth = 256;

    private enum TokenType
    {
        Identifier,
        And,
        Or,
        Xor,
        Not,
        OpenParenthesis,
        CloseParenthesis,
    }

    /// <summary>
    /// Evaluates the expression, asking <paramref name="resolveIdentifier"/> for the value of each identifier.
    /// </summary>
    /// <param name="expression">The expression, such as <c>A AND (B OR NOT C)</c>.</param>
    /// <param name="resolveIdentifier">
    /// Returns the value of an identifier, or <see langword="null"/> when the identifier is unknown.
    /// It is called once for each distinct identifier, in order of first appearance.
    /// </param>
    /// <param name="maxDepth">The deepest nesting of parentheses allowed, from 0 to <see cref="MaxAllowedDepth"/>.</param>
    /// <returns>
    /// <see cref="BooleanExpressionResult.True"/> or <see cref="BooleanExpressionResult.False"/>; or
    /// <see cref="BooleanExpressionResult.Invalid"/> when the expression is malformed or names an unknown identifier.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="resolveIdentifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDepth"/> is negative or above <see cref="MaxAllowedDepth"/>.</exception>
    public static BooleanExpressionResult Evaluate(
        string? expression,
        Func<string, bool?> resolveIdentifier,
        int maxDepth = DefaultMaxDepth)
    {
        ArgumentNullException.ThrowIfNull(resolveIdentifier);

        var root = Parse(expression, maxDepth);
        if (root is null)
        {
            return BooleanExpressionResult.Invalid;
        }

        var values = new Dictionary<string, bool>(StringComparer.Ordinal);

        foreach (var identifier in GetIdentifiers(root))
        {
            var value = resolveIdentifier(identifier);
            if (value is null)
            {
                return BooleanExpressionResult.Invalid;
            }

            values[identifier] = value.Value;
        }

        return root.GetValue(values)
            ? BooleanExpressionResult.True
            : BooleanExpressionResult.False;
    }

    /// <summary>
    /// Evaluates the expression with the identifiers in <paramref name="trueIdentifiers"/> as true and every other
    /// identifier as false; for example the conditions that are currently breached.
    /// </summary>
    /// <param name="expression">The expression, such as <c>A AND (B OR NOT C)</c>.</param>
    /// <param name="trueIdentifiers">The identifiers that are true.</param>
    /// <param name="comparer">How to match identifiers; <see cref="StringComparer.Ordinal"/> by default.</param>
    /// <returns>
    /// <see cref="BooleanExpressionResult.True"/> or <see cref="BooleanExpressionResult.False"/>; or
    /// <see cref="BooleanExpressionResult.Invalid"/> when the expression is malformed.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="trueIdentifiers"/> is <see langword="null"/>.</exception>
    public static BooleanExpressionResult Evaluate(
        string? expression,
        IEnumerable<string> trueIdentifiers,
        IEqualityComparer<string>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(trueIdentifiers);

        var trueSet = new HashSet<string>(trueIdentifiers, comparer ?? StringComparer.Ordinal);
        return Evaluate(expression, x => trueSet.Contains(x));
    }

    /// <summary>
    /// Determines whether the expression is well formed, without evaluating it.
    /// </summary>
    /// <param name="expression">The expression to check.</param>
    /// <param name="maxDepth">The deepest nesting of parentheses allowed, from 0 to <see cref="MaxAllowedDepth"/>.</param>
    /// <returns><see langword="true"/> if the expression can be evaluated; otherwise, <see langword="false"/>, also for <see langword="null"/> or blank text.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDepth"/> is negative or above <see cref="MaxAllowedDepth"/>.</exception>
    public static bool IsValid(
        string? expression,
        int maxDepth = DefaultMaxDepth)
        => Parse(expression, maxDepth) is not null;

    /// <summary>
    /// Gets the distinct identifiers in a well-formed expression, in order of first appearance; for example to
    /// check that every condition a rule names exists.
    /// </summary>
    /// <param name="expression">The expression.</param>
    /// <param name="identifiers">The identifiers; empty when the expression is not well formed.</param>
    /// <param name="maxDepth">The deepest nesting of parentheses allowed, from 0 to <see cref="MaxAllowedDepth"/>.</param>
    /// <returns><see langword="true"/> if the expression is well formed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDepth"/> is negative or above <see cref="MaxAllowedDepth"/>.</exception>
    public static bool TryGetIdentifiers(
        string? expression,
        out IReadOnlyList<string> identifiers,
        int maxDepth = DefaultMaxDepth)
    {
        var root = Parse(expression, maxDepth);
        identifiers = root is null
            ? Array.Empty<string>()
            : GetIdentifiers(root);
        return root is not null;
    }

    private static List<string> GetIdentifiers(INode root)
    {
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<INode>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            switch (pending.Pop())
            {
                case IdentifierNode identifier:
                    if (seen.Add(identifier.Name))
                    {
                        result.Add(identifier.Name);
                    }

                    break;
                case NotNode not:
                    pending.Push(not.Operand);
                    break;
                case OperatorNode operatorNode:
                    for (var i = operatorNode.Operands.Count - 1; i >= 0; i--)
                    {
                        pending.Push(operatorNode.Operands[i]);
                    }

                    break;
            }
        }

        return result;
    }

    private static INode? Parse(
        string? expression,
        int maxDepth)
    {
        if (maxDepth is < 0 or > MaxAllowedDepth)
        {
            throw new ArgumentOutOfRangeException(nameof(maxDepth), maxDepth, $"The depth must be from 0 to {MaxAllowedDepth}.");
        }

        if (string.IsNullOrWhiteSpace(expression) ||
            !TryTokenize(expression!, out var tokens))
        {
            return null;
        }

        var parser = new Parser(tokens, maxDepth);
        var root = parser.ParseOr(depth: 0);
        return root is not null && parser.IsAtEnd
            ? root
            : null;
    }

    private static bool TryTokenize(
        string expression,
        out List<Token> tokens)
    {
        tokens = new List<Token>();
        var i = 0;
        while (i < expression.Length)
        {
            var c = expression[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
            }
            else if (c == '(')
            {
                tokens.Add(new Token(TokenType.OpenParenthesis, "("));
                i++;
            }
            else if (c == ')')
            {
                tokens.Add(new Token(TokenType.CloseParenthesis, ")"));
                i++;
            }
            else if (IsIdentifierChar(c))
            {
                var start = i;

                while (i < expression.Length && IsIdentifierChar(expression[i]))
                {
                    i++;
                }

                var word = expression.Substring(start, i - start);
                tokens.Add(new Token(GetWordType(word), word));
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsIdentifierChar(char c)
        => char.IsLetterOrDigit(c) || c is '_' or '-' or '.' or ':';

    private static TokenType GetWordType(string word)
    {
        if (word.Equals("AND", StringComparison.OrdinalIgnoreCase))
        {
            return TokenType.And;
        }

        if (word.Equals("OR", StringComparison.OrdinalIgnoreCase))
        {
            return TokenType.Or;
        }

        if (word.Equals("XOR", StringComparison.OrdinalIgnoreCase))
        {
            return TokenType.Xor;
        }

        return word.Equals("NOT", StringComparison.OrdinalIgnoreCase)
            ? TokenType.Not
            : TokenType.Identifier;
    }

    private readonly struct Token
    {
        public Token(
            TokenType type,
            string text)
        {
            Type = type;
            Text = text;
        }

        public TokenType Type { get; }

        public string Text { get; }
    }

    private sealed class Parser
    {
        private readonly List<Token> tokens;
        private readonly int maxDepth;
        private int position;

        public Parser(
            List<Token> tokens,
            int maxDepth)
        {
            this.tokens = tokens;
            this.maxDepth = maxDepth;
        }

        public bool IsAtEnd
            => position == tokens.Count;

        // Precedence, lowest first: OR, XOR, AND, NOT.
        public INode? ParseOr(int depth)
            => ParseBinary(TokenType.Or, depth, ParseXor);

        private INode? ParseXor(int depth)
            => ParseBinary(TokenType.Xor, depth, ParseAnd);

        private INode? ParseAnd(int depth)
            => ParseBinary(TokenType.And, depth, ParseUnary);

        private INode? ParseBinary(
            TokenType operatorType,
            int depth,
            Func<int, INode?> parseOperand)
        {
            // A chain of the same operator becomes one node, so a long flat expression does not nest deeply.
            var first = parseOperand(depth);
            if (first is null || !Accept(operatorType))
            {
                return first;
            }

            var operands = new List<INode> { first };

            do
            {
                var operand = parseOperand(depth);
                if (operand is null)
                {
                    return null;
                }

                operands.Add(operand);
            }
            while (Accept(operatorType));

            return new OperatorNode(operatorType, operands);
        }

        private INode? ParseUnary(int depth)
        {
            var notCount = 0;

            while (Accept(TokenType.Not))
            {
                notCount++;
            }

            var operand = ParsePrimary(depth);
            return operand is null || notCount % 2 == 0
                ? operand
                : new NotNode(operand);
        }

        private INode? ParsePrimary(int depth)
        {
            if (IsAtEnd)
            {
                return null;
            }

            var token = tokens[position];
            if (token.Type == TokenType.Identifier)
            {
                position++;
                return new IdentifierNode(token.Text);
            }

            if (token.Type != TokenType.OpenParenthesis ||
                depth >= maxDepth)
            {
                return null;
            }

            position++;
            var inner = ParseOr(depth + 1);
            return inner is not null && Accept(TokenType.CloseParenthesis)
                ? inner
                : null;
        }

        private bool Accept(TokenType type)
        {
            if (IsAtEnd || tokens[position].Type != type)
            {
                return false;
            }

            position++;
            return true;
        }
    }

    private interface INode
    {
        bool GetValue(Dictionary<string, bool> values);
    }

    private sealed class IdentifierNode : INode
    {
        public IdentifierNode(string name)
            => Name = name;

        public string Name { get; }

        public bool GetValue(Dictionary<string, bool> values)
            => values[Name];
    }

    private sealed class NotNode : INode
    {
        public NotNode(INode operand)
            => Operand = operand;

        public INode Operand { get; }

        public bool GetValue(Dictionary<string, bool> values)
            => !Operand.GetValue(values);
    }

    private sealed class OperatorNode : INode
    {
        private readonly TokenType operatorType;

        public OperatorNode(
            TokenType operatorType,
            List<INode> operands)
        {
            this.operatorType = operatorType;
            Operands = operands;
        }

        public List<INode> Operands { get; }

        public bool GetValue(Dictionary<string, bool> values)
        {
            switch (operatorType)
            {
                case TokenType.And:
                    return Operands.TrueForAll(x => x.GetValue(values));
                case TokenType.Or:
                    return Operands.Exists(x => x.GetValue(values));
                default:
                    var result = false;

                    foreach (var operand in Operands)
                    {
                        result ^= operand.GetValue(values);
                    }

                    return result;
            }
        }
    }
}