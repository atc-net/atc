namespace Atc.XUnit.Internal.AbstractSyntaxTree;

[SuppressMessage(
    "Design",
    "CA1034:Nested types should not be visible",
    Justification = "False positive on C# 14 extension blocks; analyzer mistakes the extension parameter scope for a nested type.")]
internal static class AstNodeExtensions
{
    extension(AstNode astNode)
    {
        internal AstNode GetRoot()
        {
            while (true)
            {
                if (astNode.Parent is null)
                {
                    return astNode;
                }

                astNode = astNode.Parent;
            }
        }

        internal bool IsType(Type type)
        {
            ArgumentNullException.ThrowIfNull(astNode);

            if (type is null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return astNode.GetType() == type;
        }

        internal AstNode? GetFirstOrDefaultByExpressionType(Type expressionType)
        {
            ArgumentNullException.ThrowIfNull(astNode);

            if (expressionType is null)
            {
                throw new ArgumentNullException(nameof(expressionType));
            }

            if (expressionType.BaseType is null)
            {
                throw new UnexpectedTypeException(typeof(Nullable), typeof(Expression));
            }

            if (expressionType.BaseType != typeof(Expression))
            {
                throw new UnexpectedTypeException(expressionType.BaseType, typeof(Expression));
            }

            return astNode.HasChildren
                ? astNode.Children.FirstOrDefault(x => x.GetType() == expressionType)
                : null;
        }
    }
}